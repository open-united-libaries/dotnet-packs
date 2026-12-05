using Silk.NET.Vulkan;
using VkBuffer = Silk.NET.Vulkan.Buffer;
using VkSemaphore = Silk.NET.Vulkan.Semaphore;

namespace OpenUL.Graphics.Vulkan;

internal sealed unsafe class VulkanCommandBuffer : ICommandBuffer
{
  private readonly VulkanDevice Device;
  private readonly CommandBuffer Handle;

  private VulkanTextureView[]? ActiveColorViews;
  private VulkanTextureView? ActiveDepthView;
  private VulkanRenderPipeline? CurrentPipeline;
  private bool InRenderPass;
  private bool DeferredFree;
  private bool Submitted;
  private bool Disposed;

  public VulkanCommandBuffer(VulkanDevice device)
  {
    Device = device;

    var allocInfo = new CommandBufferAllocateInfo
    {
      SType = StructureType.CommandBufferAllocateInfo,
      CommandPool = device.CommandPool,
      Level = CommandBufferLevel.Primary,
      CommandBufferCount = 1,
    };
    VulkanHelpers.Check(device.Vk.AllocateCommandBuffers(device.Device, &allocInfo, out Handle), nameof(Vk.AllocateCommandBuffers));

    var beginInfo = new CommandBufferBeginInfo
    {
      SType = StructureType.CommandBufferBeginInfo,
      Flags = CommandBufferUsageFlags.OneTimeSubmitBit,
    };
    VulkanHelpers.Check(device.Vk.BeginCommandBuffer(Handle, &beginInfo), nameof(Vk.BeginCommandBuffer));
  }

  public void BeginRenderPass(RenderPassDesc desc)
  {
    if (InRenderPass)
    {
      throw new InvalidOperationException("A render pass is already active on this command buffer.");
    }

    RenderPassColorAttachment[]? colorAttachments = desc.ColorAttachments;
    int colorCount = colorAttachments?.Length ?? 0;
    ActiveColorViews = colorCount > 0 ? new VulkanTextureView[colorCount] : null;
    ActiveDepthView = null;
    Span<RenderingAttachmentInfo> colorInfos = stackalloc RenderingAttachmentInfo[colorCount];

    int width = 0;
    int height = 0;

    for (int i = 0; i < colorCount; i++)
    {
      RenderPassColorAttachment att = colorAttachments![i];
      var vkView = (VulkanTextureView)att.View;
      ActiveColorViews![i] = vkView;
      width = vkView.Width;
      height = vkView.Height;

      VulkanHelpers.TransitionImageLayout(
        Device.Vk,
        Handle,
        vkView.ImageHandle,
        ImageAspectFlags.ColorBit,
        ImageLayout.Undefined,
        ImageLayout.ColorAttachmentOptimal);

      var clearValue = new ClearValue
      {
        Color = new ClearColorValue(att.ClearColor.R, att.ClearColor.G, att.ClearColor.B, att.ClearColor.A),
      };

      colorInfos[i] = new RenderingAttachmentInfo
      {
        SType = StructureType.RenderingAttachmentInfo,
        ImageView = vkView.Handle,
        ImageLayout = ImageLayout.ColorAttachmentOptimal,
        LoadOp = VulkanHelpers.ToVkLoadOp(att.LoadOp),
        StoreOp = VulkanHelpers.ToVkStoreOp(att.StoreOp),
        ClearValue = clearValue,
      };
    }

    RenderingAttachmentInfo depthInfo = default;
    bool hasDepth = desc.DepthAttachment.HasValue;
    if (hasDepth)
    {
      RenderPassDepthAttachment d = desc.DepthAttachment!.Value;
      var depthView = (VulkanTextureView)d.View;
      ActiveDepthView = depthView;
      if (width == 0)
      {
        width = depthView.Width;
        height = depthView.Height;
      }

      VulkanHelpers.TransitionImageLayout(
        Device.Vk,
        Handle,
        depthView.ImageHandle,
        ImageAspectFlags.DepthBit,
        ImageLayout.Undefined,
        ImageLayout.DepthStencilAttachmentOptimal);

      depthInfo = new RenderingAttachmentInfo
      {
        SType = StructureType.RenderingAttachmentInfo,
        ImageView = depthView.Handle,
        ImageLayout = ImageLayout.DepthStencilAttachmentOptimal,
        LoadOp = VulkanHelpers.ToVkLoadOp(d.LoadOp),
        StoreOp = VulkanHelpers.ToVkStoreOp(d.StoreOp),
        ClearValue = new ClearValue { DepthStencil = new ClearDepthStencilValue(d.ClearDepth, 0) },
      };
    }

    fixed (RenderingAttachmentInfo* pColors = colorInfos)
    {
      var renderingInfo = new RenderingInfo
      {
        SType = StructureType.RenderingInfo,
        RenderArea = new Rect2D(new Offset2D(0, 0), new Extent2D((uint)width, (uint)height)),
        LayerCount = 1,
        ColorAttachmentCount = (uint)colorCount,
        PColorAttachments = colorCount > 0 ? pColors : null,
        PDepthAttachment = hasDepth ? &depthInfo : null,
      };

      Device.Vk.CmdBeginRendering(Handle, &renderingInfo);
    }

    InRenderPass = true;
    SetViewport(0, 0, width, height);
    SetScissor(0, 0, width, height);
  }

  public void SetPipeline(IRenderPipeline pipeline)
  {
    var vkPipe = (VulkanRenderPipeline)pipeline;
    CurrentPipeline = vkPipe;
    Device.Vk.CmdBindPipeline(Handle, PipelineBindPoint.Graphics, vkPipe.Handle);
  }

  public void SetVertexBuffer(uint slot, IGpuBuffer buffer, ulong offset = 0)
  {
    VkBuffer vkBuf = ((VulkanBuffer)buffer).Handle;
    Device.Vk.CmdBindVertexBuffers(Handle, slot, 1, &vkBuf, &offset);
  }

  public void SetIndexBuffer(IGpuBuffer buffer, IndexFormat format = IndexFormat.UInt32, ulong offset = 0)
  {
    VkBuffer vkBuf = ((VulkanBuffer)buffer).Handle;
    IndexType idxType = format == IndexFormat.UInt16 ? IndexType.Uint16 : IndexType.Uint32;
    Device.Vk.CmdBindIndexBuffer(Handle, vkBuf, offset, idxType);
  }

  public void SetBindGroup(uint groupIndex, IBindGroup bindGroup)
  {
    if (CurrentPipeline is null)
    {
      throw new InvalidOperationException("SetPipeline must be called before SetBindGroup.");
    }
    DescriptorSet set = ((VulkanBindGroup)bindGroup).Handle;
    Device.Vk.CmdBindDescriptorSets(Handle, PipelineBindPoint.Graphics, CurrentPipeline.Layout, groupIndex, 1, &set, 0, null);
  }

  public void SetViewport(float x, float y, float width, float height, float minDepth = 0f, float maxDepth = 1f)
  {
    var vp = new Viewport(x, y + height, width, -height, minDepth, maxDepth);
    Device.Vk.CmdSetViewport(Handle, 0, 1, &vp);
  }

  public void SetScissor(int x, int y, int width, int height)
  {
    var rect = new Rect2D(new Offset2D(x, y), new Extent2D((uint)width, (uint)height));
    Device.Vk.CmdSetScissor(Handle, 0, 1, &rect);
  }

  public void Draw(uint vertexCount, uint instanceCount = 1, uint firstVertex = 0, uint firstInstance = 0)
    => Device.Vk.CmdDraw(Handle, vertexCount, instanceCount, firstVertex, firstInstance);

  public void DrawIndexed(uint indexCount, uint instanceCount = 1, uint firstIndex = 0, int vertexOffset = 0, uint firstInstance = 0)
    => Device.Vk.CmdDrawIndexed(Handle, indexCount, instanceCount, firstIndex, vertexOffset, firstInstance);

  public void EndRenderPass()
  {
    if (!InRenderPass) return;
    InRenderPass = false;

    Device.Vk.CmdEndRendering(Handle);

    if (ActiveColorViews is not null)
    {
      for (int i = 0; i < ActiveColorViews.Length; i++)
      {
        VulkanTextureView view = ActiveColorViews[i];
        if (view.IsSwapchainImage)
        {
          VulkanHelpers.TransitionImageLayout(
            Device.Vk,
            Handle,
            view.ImageHandle,
            ImageAspectFlags.ColorBit,
            ImageLayout.ColorAttachmentOptimal,
            ImageLayout.PresentSrcKhr);
        }
        else if ((view.Texture.Usage & TextureUsage.Sampled) != 0)
        {
          VulkanHelpers.TransitionImageLayout(
            Device.Vk,
            Handle,
            view.ImageHandle,
            ImageAspectFlags.ColorBit,
            ImageLayout.ColorAttachmentOptimal,
            ImageLayout.ShaderReadOnlyOptimal);
        }
      }
      ActiveColorViews = null;
    }

    if (ActiveDepthView is not null)
    {
      if ((ActiveDepthView.Texture.Usage & TextureUsage.Sampled) != 0)
      {
        VulkanHelpers.TransitionImageLayout(
          Device.Vk,
          Handle,
          ActiveDepthView.ImageHandle,
          ImageAspectFlags.DepthBit,
          ImageLayout.DepthStencilAttachmentOptimal,
          ImageLayout.DepthStencilReadOnlyOptimal);
      }
      ActiveDepthView = null;
    }
    CurrentPipeline = null;
  }

  public void Submit()
  {
    if (Submitted)
    {
      throw new InvalidOperationException("CommandBuffer has already been submitted.");
    }
    if (InRenderPass)
    {
      EndRenderPass();
    }

    Submitted = true;
    VulkanHelpers.Check(Device.Vk.EndCommandBuffer(Handle), nameof(Vk.EndCommandBuffer));

    CommandBuffer cmd = Handle;
    VulkanSwapchain? sc = Device.ActiveSwapchain;

    if (sc is not null)
    {
      DeferredFree = true;
      VkSemaphore waitSem = sc.ImageAvailableSemaphore;
      VkSemaphore sigSem = sc.RenderFinishedSemaphore;
      PipelineStageFlags waitStage = PipelineStageFlags.ColorAttachmentOutputBit;

      var submitInfo = new SubmitInfo
      {
        SType = StructureType.SubmitInfo,
        WaitSemaphoreCount = 1,
        PWaitSemaphores = &waitSem,
        PWaitDstStageMask = &waitStage,
        CommandBufferCount = 1,
        PCommandBuffers = &cmd,
        SignalSemaphoreCount = 1,
        PSignalSemaphores = &sigSem,
      };
      VulkanHelpers.Check(Device.Vk.QueueSubmit(Device.GraphicsQueue, 1, &submitInfo, sc.InFlightFence), nameof(Vk.QueueSubmit));
    }
    else
    {
      var submitInfo = new SubmitInfo
      {
        SType = StructureType.SubmitInfo,
        CommandBufferCount = 1,
        PCommandBuffers = &cmd,
      };
      VulkanHelpers.Check(Device.Vk.QueueSubmit(Device.GraphicsQueue, 1, &submitInfo, default), nameof(Vk.QueueSubmit));
      VulkanHelpers.Check(Device.Vk.QueueWaitIdle(Device.GraphicsQueue), nameof(Vk.QueueWaitIdle));
    }
  }

  public void Dispose()
  {
    if (Disposed) return;
    Disposed = true;
    if (DeferredFree)
    {
      Device.DeferFreeCommandBuffer(Handle);
    }
    else
    {
      CommandBuffer cmd = Handle;
      Device.Vk.FreeCommandBuffers(Device.Device, Device.CommandPool, 1, &cmd);
    }
  }
}

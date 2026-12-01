using Silk.NET.Vulkan;
using VkBuffer = Silk.NET.Vulkan.Buffer;

namespace OpenUL.Graphics.Vulkan;

internal sealed unsafe class VulkanRenderPassEncoder : IRenderPassEncoder
{
  private readonly VulkanDevice Device;
  private readonly CommandBuffer Cmd;
  private readonly VulkanTextureView[] ColorViews;
  private VulkanRenderPipeline? CurrentPipeline;
  private bool Ended;

  public VulkanRenderPassEncoder(VulkanDevice device, CommandBuffer cmd, RenderPassDesc desc)
  {
    Device = device;
    Cmd = cmd;

    int colorCount = desc.ColorAttachments.Length;
    ColorViews = new VulkanTextureView[colorCount];
    Span<RenderingAttachmentInfo> colorInfos = stackalloc RenderingAttachmentInfo[colorCount];

    int width = 0;
    int height = 0;

    for (int i = 0; i < colorCount; i++)
    {
      RenderPassColorAttachment att = desc.ColorAttachments[i];
      var vkView = (VulkanTextureView)att.View;
      ColorViews[i] = vkView;
      width = vkView.Width;
      height = vkView.Height;

      VulkanHelpers.TransitionImageLayout(
        device.Vk,
        cmd,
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
      if (width == 0)
      {
        width = depthView.Width;
        height = depthView.Height;
      }

      VulkanHelpers.TransitionImageLayout(
        device.Vk,
        cmd,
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
        PColorAttachments = pColors,
        PDepthAttachment = hasDepth ? &depthInfo : null,
      };

      device.Vk.CmdBeginRendering(cmd, &renderingInfo);
    }

    SetViewport(0, 0, width, height);
    SetScissor(0, 0, width, height);
  }

  public void SetPipeline(IRenderPipeline pipeline)
  {
    var vkPipe = (VulkanRenderPipeline)pipeline;
    CurrentPipeline = vkPipe;
    Device.Vk.CmdBindPipeline(Cmd, PipelineBindPoint.Graphics, vkPipe.Handle);
  }

  public void SetVertexBuffer(uint slot, IGpuBuffer buffer, ulong offset = 0)
  {
    VkBuffer vkBuf = ((VulkanBuffer)buffer).Handle;
    Device.Vk.CmdBindVertexBuffers(Cmd, slot, 1, &vkBuf, &offset);
  }

  public void SetIndexBuffer(IGpuBuffer buffer, IndexFormat format = IndexFormat.UInt32, ulong offset = 0)
  {
    VkBuffer vkBuf = ((VulkanBuffer)buffer).Handle;
    IndexType idxType = format == IndexFormat.UInt16 ? IndexType.Uint16 : IndexType.Uint32;
    Device.Vk.CmdBindIndexBuffer(Cmd, vkBuf, offset, idxType);
  }

  public void SetBindGroup(uint groupIndex, IBindGroup bindGroup)
  {
    if (CurrentPipeline is null)
    {
      throw new InvalidOperationException("SetPipeline must be called before SetBindGroup.");
    }
    DescriptorSet set = ((VulkanBindGroup)bindGroup).Handle;
    Device.Vk.CmdBindDescriptorSets(Cmd, PipelineBindPoint.Graphics, CurrentPipeline.Layout, groupIndex, 1, &set, 0, null);
  }

  public void SetViewport(float x, float y, float width, float height, float minDepth = 0f, float maxDepth = 1f)
  {
    var vp = new Viewport(x, y + height, width, -height, minDepth, maxDepth);
    Device.Vk.CmdSetViewport(Cmd, 0, 1, &vp);
  }

  public void SetScissor(int x, int y, int width, int height)
  {
    var rect = new Rect2D(new Offset2D(x, y), new Extent2D((uint)width, (uint)height));
    Device.Vk.CmdSetScissor(Cmd, 0, 1, &rect);
  }

  public void Draw(uint vertexCount, uint instanceCount = 1, uint firstVertex = 0, uint firstInstance = 0)
    => Device.Vk.CmdDraw(Cmd, vertexCount, instanceCount, firstVertex, firstInstance);

  public void DrawIndexed(uint indexCount, uint instanceCount = 1, uint firstIndex = 0, int vertexOffset = 0, uint firstInstance = 0)
    => Device.Vk.CmdDrawIndexed(Cmd, indexCount, instanceCount, firstIndex, vertexOffset, firstInstance);

  public void End()
  {
    if (Ended) return;
    Ended = true;

    Device.Vk.CmdEndRendering(Cmd);

    for (int i = 0; i < ColorViews.Length; i++)
    {
      if (ColorViews[i].IsSwapchainImage)
      {
        VulkanHelpers.TransitionImageLayout(
          Device.Vk,
          Cmd,
          ColorViews[i].ImageHandle,
          ImageAspectFlags.ColorBit,
          ImageLayout.ColorAttachmentOptimal,
          ImageLayout.PresentSrcKhr);
      }
    }
  }

  public void Dispose() => End();
}

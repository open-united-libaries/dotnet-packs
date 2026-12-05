using Silk.NET.Vulkan;

namespace OpenUL.Graphics.Vulkan;

internal sealed unsafe class VulkanTexture : IGpuTexture
{
  private readonly VulkanDevice Device;
  private readonly bool OwnsImage;
  private bool Disposed;

  internal readonly Image Handle;
  internal readonly DeviceMemory Memory;
  internal readonly VulkanTextureView DefaultVulkanView;

  public VulkanTexture(VulkanDevice device, TextureDesc desc)
  {
    Device = device;
    Width = desc.Width;
    Height = desc.Height;
    MipLevels = desc.MipLevels <= 0
      ? 1 + (int)MathF.Floor(MathF.Log2(Math.Max(desc.Width, desc.Height)))
      : desc.MipLevels;
    Format = desc.Format;
    Usage = desc.Usage;
    OwnsImage = true;

    Format vkFormat = VulkanHelpers.ToVkFormat(desc.Format);
    ImageAspectFlags aspect = VulkanHelpers.IsDepthFormat(desc.Format)
      ? ImageAspectFlags.DepthBit
      : ImageAspectFlags.ColorBit;

    ImageUsageFlags vkUsage = VulkanHelpers.ToVkImageUsage(desc.Usage);
    if (MipLevels > 1)
    {
      vkUsage |= ImageUsageFlags.TransferSrcBit | ImageUsageFlags.TransferDstBit;
    }

    var imageInfo = new ImageCreateInfo
    {
      SType = StructureType.ImageCreateInfo,
      ImageType = ImageType.Type2D,
      Format = vkFormat,
      Extent = new Extent3D((uint)desc.Width, (uint)desc.Height, 1),
      MipLevels = (uint)MipLevels,
      ArrayLayers = 1,
      Samples = SampleCountFlags.Count1Bit,
      Tiling = ImageTiling.Optimal,
      Usage = vkUsage,
      SharingMode = SharingMode.Exclusive,
      InitialLayout = ImageLayout.Undefined,
    };

    VulkanHelpers.Check(device.Vk.CreateImage(device.Device, &imageInfo, null, out Handle), nameof(Vk.CreateImage));
    device.Vk.GetImageMemoryRequirements(device.Device, Handle, out MemoryRequirements memReqs);

    var allocInfo = new MemoryAllocateInfo
    {
      SType = StructureType.MemoryAllocateInfo,
      AllocationSize = memReqs.Size,
      MemoryTypeIndex = VulkanHelpers.FindMemoryType(device.Vk, device.PhysicalDevice, memReqs.MemoryTypeBits, MemoryPropertyFlags.DeviceLocalBit),
    };

    VulkanHelpers.Check(device.Vk.AllocateMemory(device.Device, &allocInfo, null, out Memory), nameof(Vk.AllocateMemory));
    VulkanHelpers.Check(device.Vk.BindImageMemory(device.Device, Handle, Memory, 0), nameof(Vk.BindImageMemory));

    var viewInfo = new ImageViewCreateInfo
    {
      SType = StructureType.ImageViewCreateInfo,
      Image = Handle,
      ViewType = ImageViewType.Type2D,
      Format = vkFormat,
      SubresourceRange = new ImageSubresourceRange
      {
        AspectMask = aspect,
        BaseMipLevel = 0,
        LevelCount = (uint)MipLevels,
        BaseArrayLayer = 0,
        LayerCount = 1,
      },
    };

    VulkanHelpers.Check(device.Vk.CreateImageView(device.Device, &viewInfo, null, out ImageView view), nameof(Vk.CreateImageView));
    DefaultVulkanView = new VulkanTextureView(device, this, Handle, view, desc.Format, desc.Width, desc.Height, isSwapchainImage: false, ownsView: true);
  }

  internal VulkanTexture(VulkanDevice device, Image swapchainImage, ImageView swapchainView, int width, int height, TextureFormat format)
  {
    Device = device;
    Handle = swapchainImage;
    Width = width;
    Height = height;
    MipLevels = 1;
    Format = format;
    Usage = TextureUsage.RenderTarget;
    OwnsImage = false;
    DefaultVulkanView = new VulkanTextureView(device, this, swapchainImage, swapchainView, format, width, height, isSwapchainImage: true, ownsView: false);
  }

  public int Width { get; }
  public int Height { get; }
  public int MipLevels { get; }
  public TextureFormat Format { get; }
  public TextureUsage Usage { get; }
  public IGpuTextureView DefaultView => DefaultVulkanView;

  public void Write(ReadOnlySpan<byte> data, int width, int height, int x = 0, int y = 0)
  {
    using var staging = new VulkanBuffer(Device, new BufferDesc((ulong)data.Length, BufferUsage.CopySrc), hostVisible: true);
    staging.Write(data);

    var allocInfo = new CommandBufferAllocateInfo
    {
      SType = StructureType.CommandBufferAllocateInfo,
      CommandPool = Device.CommandPool,
      Level = CommandBufferLevel.Primary,
      CommandBufferCount = 1,
    };
    VulkanHelpers.Check(Device.Vk.AllocateCommandBuffers(Device.Device, &allocInfo, out CommandBuffer cmd), nameof(Vk.AllocateCommandBuffers));

    var beginInfo = new CommandBufferBeginInfo
    {
      SType = StructureType.CommandBufferBeginInfo,
      Flags = CommandBufferUsageFlags.OneTimeSubmitBit,
    };
    VulkanHelpers.Check(Device.Vk.BeginCommandBuffer(cmd, &beginInfo), nameof(Vk.BeginCommandBuffer));

    VulkanHelpers.TransitionImageLayout(Device.Vk, cmd, Handle, ImageAspectFlags.ColorBit, ImageLayout.Undefined, ImageLayout.TransferDstOptimal, 0, (uint)MipLevels);

    var region = new BufferImageCopy
    {
      BufferOffset = 0,
      ImageSubresource = new ImageSubresourceLayers(ImageAspectFlags.ColorBit, 0, 0, 1),
      ImageOffset = new Offset3D(x, y, 0),
      ImageExtent = new Extent3D((uint)width, (uint)height, 1),
    };
    Device.Vk.CmdCopyBufferToImage(cmd, staging.Handle, Handle, ImageLayout.TransferDstOptimal, 1, &region);

    VulkanHelpers.TransitionImageLayout(Device.Vk, cmd, Handle, ImageAspectFlags.ColorBit, ImageLayout.TransferDstOptimal, ImageLayout.ShaderReadOnlyOptimal, 0, (uint)MipLevels);

    VulkanHelpers.Check(Device.Vk.EndCommandBuffer(cmd), nameof(Vk.EndCommandBuffer));

    var submitInfo = new SubmitInfo
    {
      SType = StructureType.SubmitInfo,
      CommandBufferCount = 1,
      PCommandBuffers = &cmd,
    };
    VulkanHelpers.Check(Device.Vk.QueueSubmit(Device.GraphicsQueue, 1, &submitInfo, default), nameof(Vk.QueueSubmit));
    VulkanHelpers.Check(Device.Vk.QueueWaitIdle(Device.GraphicsQueue), nameof(Vk.QueueWaitIdle));
    Device.Vk.FreeCommandBuffers(Device.Device, Device.CommandPool, 1, &cmd);
  }

  public void GenerateMipmaps()
  {
    if (MipLevels <= 1) return;

    var allocInfo = new CommandBufferAllocateInfo
    {
      SType = StructureType.CommandBufferAllocateInfo,
      CommandPool = Device.CommandPool,
      Level = CommandBufferLevel.Primary,
      CommandBufferCount = 1,
    };
    VulkanHelpers.Check(Device.Vk.AllocateCommandBuffers(Device.Device, &allocInfo, out CommandBuffer cmd), nameof(Vk.AllocateCommandBuffers));

    var beginInfo = new CommandBufferBeginInfo
    {
      SType = StructureType.CommandBufferBeginInfo,
      Flags = CommandBufferUsageFlags.OneTimeSubmitBit,
    };
    VulkanHelpers.Check(Device.Vk.BeginCommandBuffer(cmd, &beginInfo), nameof(Vk.BeginCommandBuffer));

    // Transition mip 0 to TransferSrc and mips 1..N-1 to TransferDst
    VulkanHelpers.TransitionImageLayout(Device.Vk, cmd, Handle, ImageAspectFlags.ColorBit, ImageLayout.ShaderReadOnlyOptimal, ImageLayout.TransferSrcOptimal, 0, 1);
    VulkanHelpers.TransitionImageLayout(Device.Vk, cmd, Handle, ImageAspectFlags.ColorBit, ImageLayout.Undefined, ImageLayout.TransferDstOptimal, 1, (uint)(MipLevels - 1));

    int mipWidth = Width;
    int mipHeight = Height;

    for (uint i = 1; i < (uint)MipLevels; i++)
    {
      int nextWidth = Math.Max(1, mipWidth / 2);
      int nextHeight = Math.Max(1, mipHeight / 2);

      var blit = new ImageBlit
      {
        SrcSubresource = new ImageSubresourceLayers(ImageAspectFlags.ColorBit, i - 1, 0, 1),
        DstSubresource = new ImageSubresourceLayers(ImageAspectFlags.ColorBit, i, 0, 1),
      };
      blit.SrcOffsets[0] = new Offset3D(0, 0, 0);
      blit.SrcOffsets[1] = new Offset3D(mipWidth, mipHeight, 1);
      blit.DstOffsets[0] = new Offset3D(0, 0, 0);
      blit.DstOffsets[1] = new Offset3D(nextWidth, nextHeight, 1);

      Device.Vk.CmdBlitImage(
        cmd,
        Handle, ImageLayout.TransferSrcOptimal,
        Handle, ImageLayout.TransferDstOptimal,
        1, &blit,
        Filter.Linear);

      VulkanHelpers.TransitionImageLayout(Device.Vk, cmd, Handle, ImageAspectFlags.ColorBit, ImageLayout.TransferSrcOptimal, ImageLayout.ShaderReadOnlyOptimal, i - 1, 1);

      if (i < (uint)MipLevels - 1)
      {
        VulkanHelpers.TransitionImageLayout(Device.Vk, cmd, Handle, ImageAspectFlags.ColorBit, ImageLayout.TransferDstOptimal, ImageLayout.TransferSrcOptimal, i, 1);
      }
      else
      {
        VulkanHelpers.TransitionImageLayout(Device.Vk, cmd, Handle, ImageAspectFlags.ColorBit, ImageLayout.TransferDstOptimal, ImageLayout.ShaderReadOnlyOptimal, i, 1);
      }

      mipWidth = nextWidth;
      mipHeight = nextHeight;
    }

    VulkanHelpers.Check(Device.Vk.EndCommandBuffer(cmd), nameof(Vk.EndCommandBuffer));

    var submitInfo = new SubmitInfo
    {
      SType = StructureType.SubmitInfo,
      CommandBufferCount = 1,
      PCommandBuffers = &cmd,
    };
    VulkanHelpers.Check(Device.Vk.QueueSubmit(Device.GraphicsQueue, 1, &submitInfo, default), nameof(Vk.QueueSubmit));
    VulkanHelpers.Check(Device.Vk.QueueWaitIdle(Device.GraphicsQueue), nameof(Vk.QueueWaitIdle));
    Device.Vk.FreeCommandBuffers(Device.Device, Device.CommandPool, 1, &cmd);
  }

  public void Dispose()
  {
    if (Disposed || !OwnsImage) return;
    Disposed = true;
    DefaultVulkanView.Dispose();
    Device.Vk.DestroyImage(Device.Device, Handle, null);
    Device.Vk.FreeMemory(Device.Device, Memory, null);
  }
}

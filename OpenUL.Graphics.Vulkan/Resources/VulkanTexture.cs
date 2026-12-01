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
    Format = desc.Format;
    Usage = desc.Usage;
    OwnsImage = true;

    Format vkFormat = VulkanHelpers.ToVkFormat(desc.Format);
    ImageAspectFlags aspect = VulkanHelpers.IsDepthFormat(desc.Format)
      ? ImageAspectFlags.DepthBit
      : ImageAspectFlags.ColorBit;

    var imageInfo = new ImageCreateInfo
    {
      SType = StructureType.ImageCreateInfo,
      ImageType = ImageType.Type2D,
      Format = vkFormat,
      Extent = new Extent3D((uint)desc.Width, (uint)desc.Height, 1),
      MipLevels = 1,
      ArrayLayers = 1,
      Samples = SampleCountFlags.Count1Bit,
      Tiling = ImageTiling.Optimal,
      Usage = VulkanHelpers.ToVkImageUsage(desc.Usage),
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
        LevelCount = 1,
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
    Format = format;
    Usage = TextureUsage.RenderTarget;
    OwnsImage = false;
    DefaultVulkanView = new VulkanTextureView(device, this, swapchainImage, swapchainView, format, width, height, isSwapchainImage: true, ownsView: false);
  }

  public int Width { get; }
  public int Height { get; }
  public TextureFormat Format { get; }
  public TextureUsage Usage { get; }
  public IGpuTextureView DefaultView => DefaultVulkanView;

  public void Dispose()
  {
    if (Disposed || !OwnsImage) return;
    Disposed = true;
    DefaultVulkanView.Dispose();
    Device.Vk.DestroyImage(Device.Device, Handle, null);
    Device.Vk.FreeMemory(Device.Device, Memory, null);
  }
}

using Silk.NET.Vulkan;

namespace OpenUL.Graphics.Vulkan;

internal sealed unsafe class VulkanTextureView : IGpuTextureView
{
  private readonly VulkanDevice Device;
  private readonly bool OwnsView;
  private bool Disposed;

  internal readonly ImageView Handle;
  internal readonly Image ImageHandle;
  internal readonly bool IsSwapchainImage;
  internal readonly int Width;
  internal readonly int Height;

  public VulkanTextureView(
    VulkanDevice device,
    IGpuTexture texture,
    Image imageHandle,
    ImageView viewHandle,
    TextureFormat format,
    int width,
    int height,
    bool isSwapchainImage,
    bool ownsView
  )
  {
    Device = device;
    Texture = texture;
    ImageHandle = imageHandle;
    Handle = viewHandle;
    Format = format;
    Width = width;
    Height = height;
    IsSwapchainImage = isSwapchainImage;
    OwnsView = ownsView;
  }

  public IGpuTexture Texture { get; }
  public TextureFormat Format { get; }

  public void Dispose()
  {
    if (Disposed || !OwnsView) return;
    Disposed = true;
    Device.Vk.DestroyImageView(Device.Device, Handle, null);
  }
}

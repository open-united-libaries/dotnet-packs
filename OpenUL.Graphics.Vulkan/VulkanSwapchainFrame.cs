namespace OpenUL.Graphics.Vulkan;

internal sealed class VulkanSwapchainFrame : ISwapchainFrame
{
  private readonly VulkanSwapchain Swapchain;
  private bool Presented;

  internal readonly uint ImageIndex;

  public VulkanSwapchainFrame(VulkanSwapchain swapchain, uint imageIndex, IGpuTextureView view)
  {
    Swapchain = swapchain;
    ImageIndex = imageIndex;
    TextureView = view;
  }

  public IGpuTextureView TextureView { get; }

  public void Present()
  {
    if (Presented) return;
    Presented = true;
    Swapchain.PresentFrame(ImageIndex);
  }

  public void Dispose()
  {
    if (!Presented)
    {
      Swapchain.CancelFrame();
    }
  }
}

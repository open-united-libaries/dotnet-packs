namespace OpenUL.Graphics.Vulkan;

public sealed class VulkanProvider : IGraphicsProvider
{
  private VulkanProvider() { }
  public static VulkanBackend Backend => VulkanBackend.Instance;
  static IGraphicsBackend IGraphicsProvider.Backend => VulkanBackend.Instance;
}
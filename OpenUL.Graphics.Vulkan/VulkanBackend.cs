using Silk.NET.Vulkan;

namespace OpenUL.Graphics.Vulkan;

public sealed class VulkanBackend : IGraphicsBackend
{
  internal static VulkanBackend Instance { get; } = new();

  private VulkanBackend() { }

  public string Name => "Vulkan";

  public bool IsSupported
  {
    get
    {
      try
      {
        using var vk = Vk.GetApi();
        return true;
      }
      catch
      {
        return false;
      }
    }
  }

  public IGraphicsDevice CreateDevice(GraphicsDeviceOptions options = default)
    => new VulkanDevice(options);
}

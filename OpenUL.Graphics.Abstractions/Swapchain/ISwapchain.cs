using OpenUL.Drawing;

namespace OpenUL.Graphics;

public interface ISwapchain : IDisposable
{
  PixelSize Size { get; }
  TextureFormat Format { get; }

  void Resize(PixelSize size);
  ISwapchainFrame? AcquireNextFrame();
}

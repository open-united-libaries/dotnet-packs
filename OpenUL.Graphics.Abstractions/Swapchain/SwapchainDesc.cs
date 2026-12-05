using OpenUL.Drawing;
using OpenUL.Windowing;

namespace OpenUL.Graphics;

public readonly record struct SwapchainDesc
{
  public SwapchainDesc(WindowHandle windowHandle, PixelSize size, TextureFormat format = TextureFormat.BGRA_8UnormSrgb, bool vSync = true)
  {
    WindowHandle = windowHandle;
    Size = size;
    Format = format;
    VSync = vSync;
  }

  public WindowHandle WindowHandle { get; init; }
  public PixelSize Size { get; init; }
  public TextureFormat Format { get; init; }
  public bool VSync { get; init; }
}

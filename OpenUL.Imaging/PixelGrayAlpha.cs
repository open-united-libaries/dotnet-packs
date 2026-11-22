using System.Drawing;
using System.Numerics;
using System.Runtime.InteropServices;

namespace OpenUL.Imaging;

[StructLayout(LayoutKind.Sequential)]
public struct PixelGrayAlpha<T> : IPixel
  where T : unmanaged, INumber<T>
{
  public static ImageChannelFormat ChannelFormat => ImageChannelFormat.FromType<T>();
  public static byte Channels => 2;

  public T Gray { get; set; }
  public T Alpha { get; set; }
}
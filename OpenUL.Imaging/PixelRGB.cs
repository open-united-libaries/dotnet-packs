using System.Drawing;
using System.Numerics;
using System.Runtime.InteropServices;

namespace OpenUL.Imaging;

[StructLayout(LayoutKind.Sequential)]
public struct PixelRGB<T> : IPixel
  where T : unmanaged, INumber<T>
{
  public static ImageChannelFormat ChannelFormat => ImageChannelFormat.FromType<T>();
  public static byte Channels => 3;

  public T Red { get; set; }
  public T Green { get; set; }
  public T Blue { get; set; }
}
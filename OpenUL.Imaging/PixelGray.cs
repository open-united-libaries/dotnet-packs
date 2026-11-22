using System.Drawing;
using System.Numerics;
using System.Runtime.InteropServices;

namespace OpenUL.Imaging;

[StructLayout(LayoutKind.Sequential)]
public struct PixeGray<T> : IPixel
  where T : unmanaged, INumber<T>
{
  public static ImageChannelFormat ChannelFormat => ImageChannelFormat.FromType<T>();
  public static byte Channels => 1;

  public T Gray { get; set; }
}
using System.Drawing;
using System.Numerics;
using System.Runtime.InteropServices;

namespace OpenULAN.Assets.Media.Common;

[StructLayout(LayoutKind.Sequential)]
public struct RGBPixel<T> : IPixel
  where T : unmanaged, INumber<T>
{
  public static unsafe byte BytesPerChannel => (byte)sizeof(T);
  public static byte Channels => 3;

  public T Red { get; set; }
  public T Green { get; set; }
  public T Blue { get; set; }
}
using System.Drawing;
using System.Numerics;
using System.Runtime.InteropServices;

namespace OpenULAN.Assets.Media.Common;

[StructLayout(LayoutKind.Sequential)]
public struct GrayPixel<T> : IPixel
  where T : unmanaged, INumber<T>
{
  public static unsafe byte BytesPerChannel => (byte)sizeof(T);
  public static byte Channels => 1;

  public T Alpha { get; set; }
}
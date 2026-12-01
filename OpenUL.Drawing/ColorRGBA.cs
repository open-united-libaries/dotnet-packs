using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OpenUL.Drawing;

[StructLayout(LayoutKind.Sequential)]
public struct ColorRGBA<T> : IColor<T>
where T : INumber<T>
{
  public ColorRGBA(T r, T g, T b, T a)
  {
    R = r;
    G = g;
    B = b;
    A = a;
  }
  private InlineArray4<T> Buffer;

  public T this[int channel]
  {
    get => Buffer[channel];
    set => Buffer[channel] = value;
  }

  public T R
  {
    get => Buffer[0];
    set => Buffer[0] = value;
  }
  public T G
  {
    get => Buffer[1];
    set => Buffer[1] = value;
  }
  public T B
  {
    get => Buffer[2];
    set => Buffer[2] = value;
  }
  public T A
  {
    get => Buffer[3];
    set => Buffer[3] = value;
  }

  public int GetChannelCount() => 4;

  public static implicit operator ColorRGB<T>(ColorRGBA<T> rgb) => new(rgb.R, rgb.G, rgb.B);
}
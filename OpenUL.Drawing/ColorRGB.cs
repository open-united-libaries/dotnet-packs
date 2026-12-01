using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OpenUL.Drawing;

[StructLayout(LayoutKind.Sequential)]
public struct ColorRGB<T> : IColor<T>
where T : INumber<T>
{
  public ColorRGB(T r, T g, T b)
  {
    R = r;
    G = g;
    B = b;
  }

  private InlineArray3<T> Buffer;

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

  public int GetChannelCount() => 3;

}
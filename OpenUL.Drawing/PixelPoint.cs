using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace OpenUL.Drawing;

[StructLayout(LayoutKind.Sequential, Size = 8)]
public struct PixelPoint
{
  public PixelPoint(int x, int y)
  {
    X = x;
    Y = y;
  }

  public int X { get; set; }
  public int Y { get; set; }

  public static implicit operator (int X, int Y)(PixelPoint point)
    => (point.X, point.Y);

  public static implicit operator PixelPoint((int X, int Y) point)
    => new(point.X, point.Y);
}

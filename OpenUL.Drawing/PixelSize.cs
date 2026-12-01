using System.Runtime.InteropServices;

namespace OpenUL.Drawing;

[StructLayout(LayoutKind.Sequential, Size = 8)]
public struct PixelSize
{
  public PixelSize(int x, int y)
  {
    Width = x < 0 ? 0 : x;
    Height = y < 0 ? 0 : y;
  }

  public int Width { get; set; }
  public int Height { get; set; }

  public static implicit operator (int X, int Y)(PixelSize point)
    => (checked((int)point.Width), checked((int)point.Height));

  public static implicit operator PixelSize((int X, int Y) point)
    => new(point.X, point.Y);
}
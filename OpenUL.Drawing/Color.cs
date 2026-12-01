using System.Numerics;

namespace OpenUL.Drawing;

public static class Color
{
  public static uint Pack(ColorRGBA<byte> color)
  {
    return default(uint)
    | ((uint)color.R << 24)
    | ((uint)color.G << 16)
    | ((uint)color.B << 8)
    | color.A;
  }

  public static uint Pack(ColorRGB<byte> color)
  {
    return default(uint)
    | ((uint)color.R << 24)
    | ((uint)color.G << 16)
    | ((uint)color.B << 8)
    | byte.MaxValue;
  }

  public static ColorRGBA<T> RGBA<T>(T red, T green, T blue, T alpha)
  where T : INumber<T>
  {
    return new(red, green, blue, alpha);
  }

  public static ColorRGB<T> RGB<T>(T red, T green, T blue)
  where T : INumber<T>
  {
    return new(red, green, blue);
  }

  public static ColorRGBA<byte> Red => new(255, 0, 0, 255);
  public static ColorRGBA<byte> Green => new(0, 255, 0, 255);
  public static ColorRGBA<byte> Blue => new(0, 0, 255, 255);
  public static ColorRGBA<byte> Magenta => new(255, 0, 255, 255);
  public static ColorRGBA<byte> Cyan => new(0, 255, 255, 255);
  public static ColorRGBA<byte> Yellow => new(255, 255, 0, 255);
  public static ColorRGBA<byte> Black => new(0, 0, 0, 255);
  public static ColorRGBA<byte> Transparent => new(0, 0, 0, 0);
  public static ColorRGBA<byte> White => new(255, 255, 255, 255);


  public static ColorRGBA<float> RedF => new(1f, 0f, 0f, 1f);
  public static ColorRGBA<float> GreenF => new(0f, 1f, 0f, 1f);
  public static ColorRGBA<float> BlueF => new(0f, 0f, 1f, 1f);
  public static ColorRGBA<float> MagentaF => new(1f, 0f, 1f, 1f);
  public static ColorRGBA<float> CyanF => new(0f, 1f, 1f, 1f);
  public static ColorRGBA<float> YellowF => new(1f, 1f, 0f, 1f);
  public static ColorRGBA<float> BlackF => new(0f, 0f, 0f, 1f);
  public static ColorRGBA<float> WhiteF => new(1f, 1f, 1f, 1f);
}

public static class Color<TChannel>
{

}
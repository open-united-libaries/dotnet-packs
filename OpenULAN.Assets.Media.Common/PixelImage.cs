using System.Numerics;
using System.Runtime.InteropServices;

namespace OpenULAN.Assets.Media.Common;

public class PixelImage<TPixel> : Image, IImage<TPixel>
  where TPixel : unmanaged, IPixel
{
  public PixelImage(byte[] data, int width, int height)
  : base(data, width, height, TPixel.Channels, TPixel.BytesPerChannel)
  {
    if (data.Length % (Channels * BytesPerChannel) != 0)
    {
      throw GetLengthNotMatchingException();
    }
  }

  public ref TPixel this[int x, int y]
  {
    get
    {
      if ((uint)x >= (uint)Size.Width || (uint)y >= (uint)Size.Height)
      {
        throw new IndexOutOfRangeException();
      }
      int index = y * Size.Width + x;
      var pixels = MemoryMarshal.Cast<byte, TPixel>(Bytes.AsSpan());
      return ref pixels[index];
    }
  }

  protected static InvalidDataException GetLengthNotMatchingException()
  {
    return new("Image data length must match the pixel format");
  }
}
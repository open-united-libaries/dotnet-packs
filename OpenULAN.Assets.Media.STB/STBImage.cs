using System.Runtime.InteropServices;
using OpenULAN.Assets.Media.Common;
using Stb = StbImageSharp;
using StbWrite = StbImageWriteSharp;

namespace OpenULAN.Assets.Media.STB;

public sealed class STBImage
: IAssetLoader<Image>,
  IAssetSaver<Image>,

  IAssetLoader<PixelImage<GrayPixel<byte>>>,
  IAssetLoader<PixelImage<GrayPixel<short>>>,
  IAssetLoader<PixelImage<GrayPixel<float>>>,

  IAssetSaver<PixelImage<GrayPixel<byte>>>,
  IAssetSaver<PixelImage<GrayPixel<short>>>,
  IAssetSaver<PixelImage<GrayPixel<float>>>,

  IAssetLoader<PixelImage<GrayAlphaPixel<byte>>>,
  IAssetLoader<PixelImage<GrayAlphaPixel<short>>>,
  IAssetLoader<PixelImage<GrayAlphaPixel<float>>>,

  IAssetSaver<PixelImage<GrayAlphaPixel<byte>>>,
  IAssetSaver<PixelImage<GrayAlphaPixel<short>>>,
  IAssetSaver<PixelImage<GrayAlphaPixel<float>>>,

  IAssetLoader<PixelImage<RGBPixel<byte>>>,
  IAssetLoader<PixelImage<RGBPixel<short>>>,
  IAssetLoader<PixelImage<RGBPixel<float>>>,

  IAssetSaver<PixelImage<RGBPixel<byte>>>,
  IAssetSaver<PixelImage<RGBPixel<short>>>,
  IAssetSaver<PixelImage<RGBPixel<float>>>,

  IAssetLoader<PixelImage<RGBAPixel<byte>>>,
  IAssetLoader<PixelImage<RGBAPixel<short>>>,
  IAssetLoader<PixelImage<RGBAPixel<float>>>,

  IAssetSaver<PixelImage<RGBAPixel<byte>>>,
  IAssetSaver<PixelImage<RGBAPixel<short>>>,
  IAssetSaver<PixelImage<RGBAPixel<float>>>
{
  private STBImage() { }

  public static Image Load(Stream stream)
  {
    throw new NotImplementedException();
  }

  public static void Save(Stream stream, Image asset)
  {
    throw new NotImplementedException();
  }



  static PixelImage<GrayPixel<byte>> IAssetLoader<PixelImage<GrayPixel<byte>>>.Load(Stream stream)
  {
    throw new NotImplementedException();
  }

  static PixelImage<GrayPixel<short>> IAssetLoader<PixelImage<GrayPixel<short>>>.Load(Stream stream)
  {
    throw new NotImplementedException();
  }

  static PixelImage<GrayPixel<float>> IAssetLoader<PixelImage<GrayPixel<float>>>.Load(Stream stream)
  {
    throw new NotImplementedException();
  }

  static PixelImage<GrayAlphaPixel<byte>> IAssetLoader<PixelImage<GrayAlphaPixel<byte>>>.Load(Stream stream)
  {
    throw new NotImplementedException();
  }

  static PixelImage<GrayAlphaPixel<short>> IAssetLoader<PixelImage<GrayAlphaPixel<short>>>.Load(Stream stream)
  {
    throw new NotImplementedException();
  }

  static PixelImage<GrayAlphaPixel<float>> IAssetLoader<PixelImage<GrayAlphaPixel<float>>>.Load(Stream stream)
  {
    throw new NotImplementedException();
  }

  static PixelImage<RGBPixel<byte>> IAssetLoader<PixelImage<RGBPixel<byte>>>.Load(Stream stream)
  {
    throw new NotImplementedException();
  }

  static PixelImage<RGBPixel<short>> IAssetLoader<PixelImage<RGBPixel<short>>>.Load(Stream stream)
  {
    throw new NotImplementedException();
  }

  static PixelImage<RGBPixel<float>> IAssetLoader<PixelImage<RGBPixel<float>>>.Load(Stream stream)
  {
    throw new NotImplementedException();
  }

  static PixelImage<RGBAPixel<byte>> IAssetLoader<PixelImage<RGBAPixel<byte>>>.Load(Stream stream)
  {
    throw new NotImplementedException();
  }

  static PixelImage<RGBAPixel<short>> IAssetLoader<PixelImage<RGBAPixel<short>>>.Load(Stream stream)
  {
    throw new NotImplementedException();
  }

  static PixelImage<RGBAPixel<float>> IAssetLoader<PixelImage<RGBAPixel<float>>>.Load(Stream stream)
  {
    throw new NotImplementedException();
  }

  static unsafe (byte[] Pixels, int Width, int Height, int Channels) LoadImageCore_Byte(Stream stream, int channels, byte bytesPerChannel)
  {
    var context = new Stb.StbImage.stbi__context(stream);

    int width = 0;
    int height = 0;
    int fileChannels = 0;

    byte* result = null;
    result = bytesPerChannel switch
    {
      1 => Stb.StbImage.stbi__load_and_postprocess_8bit(context, &width, &height, &fileChannels, channels),
      2 => (byte*)Stb.StbImage.stbi__load_and_postprocess_16bit(context, &width, &height, &fileChannels, channels),
      4 => (byte*)Stb.StbImage.stbi__loadf_main(context, &width, &height, &fileChannels, channels),
      _ => throw new InvalidOperationException("STB image loader only supports byte, short and float channel types"),
    };
    if (channels == Stb.StbImage.STBI_default)
    {
      channels = fileChannels;
    }
    if (result == null)
    {
      throw new InvalidOperationException(Stb.StbImage.stbi__g_failure_reason);
    }

    var pixels = new byte[width * height * channels * bytesPerChannel];
    fixed (byte* dst = pixels) Buffer.MemoryCopy(result, dst, pixels.Length, pixels.Length);
    Marshal.FreeHGlobal((nint)result);

    return (pixels, width, height, channels);
  }
}


using System.Runtime.InteropServices;
using OpenULAN.Assets.Media.Common;
using Stb = StbImageSharp;
using StbWrite = StbImageWriteSharp;

namespace OpenULAN.Assets.Media.STB;

public enum STBImageChannelSize : int
{
  Byte = 1,
  Short = 2,
  Float = 4,
}

public enum STBImageChannels : byte
{
  Default = Stb.StbImage.STBI_default,
  RGBA = Stb.StbImage.STBI_rgb_alpha,
  RGB = Stb.StbImage.STBI_rgb,
  GrayAlpha = Stb.StbImage.STBI_grey_alpha,
  Gray = Stb.StbImage.STBI_grey,
}

public enum STBImageFormat
{
  PNG,
  JPEG,
  BMP,
}

public readonly struct STBImageLoadOptions
{
  public STBImageChannelSize ChannelSize { get; init; }
  public STBImageChannels Channels { get; init; }

  public static readonly STBImageLoadOptions Default = new()
  {
    Channels = STBImageChannels.Default,
    ChannelSize = STBImageChannelSize.Byte,
  };
}

public readonly struct STBImageSaveOptions
{
  public STBImageChannelSize ChannelSize { get; init; }
  public STBImageChannels Channels { get; init; }
  public STBImageFormat Format { get; init; }

  public static readonly STBImageSaveOptions Default = new()
  {
    Channels = STBImageChannels.Default,
    ChannelSize = STBImageChannelSize.Byte,
    Format = STBImageFormat.PNG,
  };
}


public sealed class STBImage
: IAssetLoader<Image>,
  IAssetLoader<Image, STBImageLoadOptions>,
  IAssetSaver<Image>,
  IAssetSaver<Image, STBImageSaveOptions>
{
  private STBImage() { }

  public static Image Load(Stream stream)
  {
    return Load(stream, STBImageLoadOptions.Default);
  }

  public static void Save(Stream stream, Image asset)
  {
    Save(stream, asset, STBImageSaveOptions.Default);
  }

  public static Image Load(Stream stream, STBImageLoadOptions options)
  {
    ValueImage image = new();
    LoadCore(stream, (int)options.Channels, (byte)options.ChannelSize, ref image);
    return new Image(x.Pixels, x.Width, x.Height, (byte)x.Channels, (byte)options.ChannelSize);
  }

  public static void Save(Stream stream, Image asset, STBImageSaveOptions options)
  {
    throw new NotImplementedException();
  }

  public static unsafe void SaveCore(Stream stream, int channels, byte bytesPerChannel, in ValueImage image)
  {
  }

  private static unsafe void LoadCore(Stream stream, int channels, byte bytesPerChannel, ref ValueImage image)
  {
    var context = new Stb.StbImage.stbi__context(stream);

    int width = 0;
    int height = 0;
    int fileChannels = 0;

    byte* result = bytesPerChannel switch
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

    image = new(pixels, width, height, (byte)channels, bytesPerChannel);
  }
}


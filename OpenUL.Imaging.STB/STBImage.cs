using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using OpenUL.Assets;
using Stb = StbImageSharp;
using StbWrite = StbImageWriteSharp;

namespace OpenUL.Imaging.STB;


public sealed class STBImage
: IAssetLoader<Image>,
  IAssetLoader<Image, STBLoadOptions>,
  IAssetSaver<IReadOnlyImage>,
  IAssetSaver<IReadOnlyImage, STBSaveOptions>
{
  private STBImage() { }

  public static Image Load(Stream stream)
  {
    return Load(stream, STBLoadOptions.Default);
  }

  public static Image Load(Stream stream, STBLoadOptions options)
  {
    var imageData = LoadCore(stream, options);
    return imageData.ToImage();
  }



  public static void Save(Stream stream, IReadOnlyImage asset)
  {
    Save(stream, asset, STBSaveOptions.Default);
  }

  public static void Save(Stream stream, IReadOnlyImage asset, STBSaveOptions options)
  {
    var image = new ReadOnlyValueImage(asset.DataAsMemory, asset.Size.Width, asset.Size.Height, asset.Channels, asset.ChannelFormat);
    SaveCore(stream, image, options);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
  internal static unsafe void SaveCore(Stream stream, in ReadOnlyValueImage image, in STBSaveOptions options)
  {
    ValidateFormat(image.ChannelFormat, options);
    var (width, height) = image.Size;
    int stride = checked(width * image.Channels);
    fixed (byte* src = image.Data)
    {
      WriteImage(stream, src, width, height, image.Channels, stride, options);
    }
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
  internal static unsafe void SaveCore(Stream stream, in ReadOnlyImageSlice image, in STBSaveOptions options)
  {
    ValidateFormat(image.ChannelFormat, options);

    var (offX, offY) = image.Offset;
    var (width, height) = image.Size;
    int channels = image.Channels;
    int stride = checked(width * channels);
    int start = checked(offY * image.Stride + offX * channels);
    if (image.Stride == stride || options.Format == STBFileFormat.PNG || height <= 1)
    {
      fixed (byte* src = image.Data.Slice(start))
      {
        WriteImage(stream, src, width, height, channels, image.Stride, options);
      }
      return;
    }

    byte[] pixels = new byte[checked(stride * height)];
    for (int y = 0; y < height; y++)
    {
      int offset = checked((offY + y) * image.Stride + offX * channels);
      image.DataAsMemory.Span.Slice(offset, stride).CopyTo(pixels.AsSpan(y * stride, stride));
    }

    fixed (byte* src = pixels)
    {
      WriteImage(stream, src, width, height, channels, stride, options);
    }
  }

  private static void ValidateFormat(ImageChannelFormat format, in STBSaveOptions options)
  {
    if (format != ImageChannelFormat.Byte && options.Format != STBFileFormat.HDR)
    {
      throw new NotSupportedException("Image must have only 1 byte per channel. STB only supports 1 byte channels");
    }
    if (format != ImageChannelFormat.Float && options.Format == STBFileFormat.HDR)
    {
      throw new NotSupportedException("HDR encoding requires float channels.");
    }
  }

  private static unsafe void WriteImage(Stream stream, byte* src, int width, int height, int channels, int stride, in STBSaveOptions options)
  {
    void callback(void* context, void* data, int size)
    {
      stream.Write(new ReadOnlySpan<byte>(data, size));
    }

    int ok = options.Format switch
    {
      STBFileFormat.PNG => StbWrite.StbImageWrite.stbi_write_png_to_func(callback, null, width, height, channels, src, stride),
      STBFileFormat.BMP => StbWrite.StbImageWrite.stbi_write_bmp_to_func(callback, null, width, height, channels, src),
      STBFileFormat.TGA => StbWrite.StbImageWrite.stbi_write_tga_to_func(callback, null, width, height, channels, src),
      STBFileFormat.JPG => StbWrite.StbImageWrite.stbi_write_jpg_to_func(callback, null, width, height, channels, src, options.Quality.Percentage),
      STBFileFormat.HDR => StbWrite.StbImageWrite.stbi_write_hdr_to_func(callback, null, width, height, channels, (float*)src),
      _ => throw new InvalidOperationException("Unsupported STB write format"),
    };

    if (ok == 0)
    {
      throw new InvalidOperationException("STB image writer failed to encode image");
    }
  }

  internal static unsafe ValueImage LoadCore(Stream stream, in STBLoadOptions options)
  {
    var context = new Stb.StbImage.stbi__context(stream);

    int width = 0;
    int height = 0;
    int fileChannels = 0;
    int channels = (int)options.Channels;

    STBChannelFormat channelFormat = options.ChannelFormat == STBChannelFormat.Default
      ? STBChannelFormat.Byte
      : options.ChannelFormat;

    byte* result = channelFormat switch
    {
      STBChannelFormat.Byte => Stb.StbImage.stbi__load_and_postprocess_8bit(context, &width, &height, &fileChannels, channels),
      STBChannelFormat.Short => (byte*)Stb.StbImage.stbi__load_and_postprocess_16bit(context, &width, &height, &fileChannels, channels),
      STBChannelFormat.Float => (byte*)Stb.StbImage.stbi__loadf_main(context, &width, &height, &fileChannels, channels),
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

    var pixels = new byte[width * height * channels * (int)channelFormat];
    fixed (byte* dst = pixels) Buffer.MemoryCopy(result, dst, pixels.Length, pixels.Length);
    Marshal.FreeHGlobal((nint)result);

    return new(pixels, width, height, (byte)channels, channelFormat.ToImageChannelFormat());
  }
}


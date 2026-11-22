using System.Runtime.CompilerServices;

namespace OpenUL.Imaging;

public class Image : IImage
{
  public Image(byte[] data, int width, int height, byte channels, ImageChannelFormat channelFormat)
  {
    ArgumentNullException.ThrowIfNull(data);
    if (data.Length != GetDataLength(width, height, channels, channelFormat))
    {
      throw GetLengthNotMatchingException();
    }

    Data = data;
    Size = (width, height);
    Channels = channels;
    ChannelFormat = channelFormat;
  }

  public static Image Create(int width, int height, byte channels, ImageChannelFormat channelFormat)
    => new(new byte[GetDataLength(width, height, channels, channelFormat)], width, height, channels, channelFormat);

  public static Image Create(int width, int height, ImageChannels channels, ImageChannelFormat channelFormat)
    => Create(width, height, channels.GetChannelCount(), channelFormat);

  public byte[] Data { get; }

  public byte Channels { get; }
  public ImageChannelFormat ChannelFormat { get; }
  public (int Width, int Height) Size { get; }
  public (int X, int Y) Offset => (0, 0);


  // [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
  // public ImageSlice Slice(int offX, int offY, int width, int height)
  // {
  //   bool offsetOut = (uint)offX > (uint)Size.Width || (uint)offY > (uint)Size.Height;
  //   bool sizeOut = (uint)width > (uint)(Size.Width - offX) || (uint)height > (uint)(Size.Height - offY);
  //   if (offsetOut || sizeOut)
  //   {
  //     throw new IndexOutOfRangeException();
  //   }
  //   return new(Data, offX, offY, width, height, Channels, BytesPerChannel);
  // }

  // public ImageSlice SliceOffset(int offX, int offY)
  //   => Slice(offX, offY, Size.Width - offX, Size.Height - offY);

  // public ImageSlice SliceSize(int width, int height)
  //   => Slice(0, 0, width, height);

  internal static InvalidDataException GetLengthNotMatchingException()
  {
    return new("Image data length must match the pixel format");
  }

  internal static int GetDataLength(int width, int height, byte channels, ImageChannelFormat format)
  {
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
    ArgumentOutOfRangeException.ThrowIfZero(channels);
    if (!Enum.IsDefined(format))
    {
      throw new ArgumentOutOfRangeException(nameof(format));
    }
    int stride = checked(width * channels * format.GetByteSize());
    return checked(stride * height);
  }
}

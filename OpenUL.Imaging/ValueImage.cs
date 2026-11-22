using System.Runtime.CompilerServices;

namespace OpenUL.Imaging;

public readonly struct ValueImage : IImage
{
  public ValueImage(byte[] data, int width, int height, byte channels, ImageChannelFormat channelFormat)
  {
    ArgumentNullException.ThrowIfNull(data);
    if (data.Length != Image.GetDataLength(width, height, channels, channelFormat))
    {
      throw Image.GetLengthNotMatchingException();
    }
    Data = data;
    Size = (width, height);
    Channels = channels;
    ChannelFormat = channelFormat;
  }

  public static ValueImage Create(int width, int height, byte channels, ImageChannelFormat channelFormat)
  => new(new byte[Image.GetDataLength(width, height, channels, channelFormat)], width, height, channels, channelFormat);

  public static ValueImage Create(int width, int height, ImageChannels channels, ImageChannelFormat channelFormat)
    => Create(width, height, channels.GetChannelCount(), channelFormat);


  public byte[] Data { get; }

  public byte Channels { get; }
  public ImageChannelFormat ChannelFormat { get; }
  public (int Width, int Height) Size { get; }
  public (int X, int Y) Offset => (0, 0);

  public static implicit operator ReadOnlyValueImage(in ValueImage image)
    => new(image.Data, image.Size.Width, image.Size.Height, image.Channels, image.ChannelFormat);

}



public readonly struct ReadOnlyValueImage : IReadOnlyImage
{
  public ReadOnlyValueImage(ReadOnlyMemory<byte> data, int width, int height, byte channels, ImageChannelFormat channelFormat)
  {
    if (data.Length != Image.GetDataLength(width, height, channels, channelFormat))
    {
      throw Image.GetLengthNotMatchingException();
    }
    DataAsMemory = data;
    Size = (width, height);
    Channels = channels;
    ChannelFormat = channelFormat;
  }

  public ReadOnlyMemory<byte> DataAsMemory { get; }

  public byte Channels { get; }
  public ImageChannelFormat ChannelFormat { get; }
  public (int Width, int Height) Size { get; }
  public (int X, int Y) Offset => (0, 0);
}

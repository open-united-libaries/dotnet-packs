namespace OpenUL.Imaging;

public readonly struct ImageSlice
{
  public ImageSlice(byte[] data, int offX, int offY, int width, int height, byte channels, ImageChannelFormat channelFormat, int stride = 0)
  {
    int pixelSize = channels * channelFormat.GetByteSize();
    stride = stride == 0 ? width * pixelSize : stride;
    if (offX < 0 || offY < 0 || width < 0 || height < 0 || stride < 0 || (long)(offX + (long)width) * pixelSize > stride || (height > 0 && ((long)offY + height - 1) * stride + ((long)offX + width) * pixelSize > data.Length))
    {
      throw Image.GetLengthNotMatchingException();
    }

    Data = data;
    Size = (width, height);
    Offset = (offX, offY);
    Stride = stride;
    Channels = channels;
    ChannelFormat = channelFormat;
  }


  public byte[] Data { get; }

  public byte Channels { get; }
  public ImageChannelFormat ChannelFormat { get; }
  public (int Width, int Height) Size { get; }
  public (int X, int Y) Offset { get; }
  public int Stride { get; }

  public static implicit operator ReadOnlyImageSlice(in ImageSlice slice)
  {
    return new(slice.Data, slice.Offset.X, slice.Offset.Y, slice.Size.Width, slice.Size.Height, slice.Channels, slice.ChannelFormat, slice.Stride);
  }
}

public readonly struct ReadOnlyImageSlice
{
  public ReadOnlyImageSlice(ReadOnlyMemory<byte> data, int offX, int offY, int width, int height, byte channels, ImageChannelFormat channelFormat, int stride = 0)
  {
    int pixelSize = channels * channelFormat.GetByteSize();
    stride = stride == 0 ? width * pixelSize : stride;
    if (offX < 0 || offY < 0 || width < 0 || height < 0 || stride < 0 || (long)(offX + (long)width) * pixelSize > stride || (height > 0 && ((long)offY + height - 1) * stride + ((long)offX + width) * pixelSize > data.Length))
    {
      throw Image.GetLengthNotMatchingException();
    }

    DataAsMemory = data;
    Size = (width, height);
    Offset = (offX, offY);
    Stride = stride;
    Channels = channels;
    ChannelFormat = channelFormat;
  }

  public ReadOnlyMemory<byte> DataAsMemory { get; }
  public ReadOnlySpan<byte> Data => DataAsMemory.Span;

  public byte Channels { get; }
  public ImageChannelFormat ChannelFormat { get; }
  public (int Width, int Height) Size { get; }
  public (int X, int Y) Offset { get; }
  public int Stride { get; }
}

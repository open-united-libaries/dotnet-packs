namespace OpenULAN.Assets.Media.Common;

public readonly struct ImageSlice : IImage
{
  public ImageSlice(Memory<byte> data, int offX, int offY, int width, int height, byte channels, byte bytesPerChannel)
  {
    Data = data;
    Size = (width, height);
    Offset = (offX, offY);
    Channels = channels;
    BytesPerChannel = bytesPerChannel;
  }


  public Memory<byte> Data { get; }

  public byte Channels { get; }
  public byte BytesPerChannel { get; }
  public (int Width, int Height) Size { get; }
  public (int X, int Y) Offset { get; }

  public static implicit operator ReadOnlyImageSlice(in ImageSlice slice)
  {
    return new(slice.Data, slice.Offset.X, slice.Offset.Y, slice.Size.Width, slice.Size.Height, slice.Channels, slice.BytesPerChannel);
  }
}

public readonly struct ReadOnlyImageSlice : IReadOnlyImage
{
  public ReadOnlyImageSlice(ReadOnlyMemory<byte> data, int offX, int offY, int width, int height, byte channels, byte bytesPerChannel)
  {
    Data = data;
    Size = (width, height);
    Offset = (offX, offY);
    Channels = channels;
    BytesPerChannel = bytesPerChannel;
  }

  public ReadOnlyMemory<byte> Data { get; }


  public byte Channels { get; }
  public byte BytesPerChannel { get; }
  public (int Width, int Height) Size { get; }
  public (int X, int Y) Offset { get; }
}
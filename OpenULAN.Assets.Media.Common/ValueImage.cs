using System.Runtime.CompilerServices;

namespace OpenULAN.Assets.Media.Common;

public readonly struct ValueImage : IImage
{
  public ValueImage(byte[] data, int width, int height, byte channels, byte bytesPerChannel)
  {
    Bytes = data;
    Size = (width, height);
    Channels = channels;
    BytesPerChannel = bytesPerChannel;
  }

  public byte[] Bytes { get; }
  public Memory<byte> Data => Bytes;

  public byte Channels { get; }
  public byte BytesPerChannel { get; }
  public (int Width, int Height) Size { get; }
  public (int X, int Y) Offset => (0, 0);


  [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
  public ImageSlice Slice(int offX, int offY, int width, int height)
  {
    bool offsetOut = (uint)offX > (uint)Size.Width || (uint)offY > (uint)Size.Height;
    bool sizeOut = (uint)width > (uint)(Size.Width - offX) || (uint)height > (uint)(Size.Height - offY);
    if (offsetOut || sizeOut)
    {
      throw new IndexOutOfRangeException();
    }
    return new(Bytes, offX, offY, width, height, Channels, BytesPerChannel);
  }

  public ImageSlice SliceOffset(int offX, int offY)
    => Slice(offX, offY, Size.Width - offX, Size.Height - offY);

  public ImageSlice SliceSize(int width, int height)
    => Slice(0, 0, width, height);

  public Image ToImage()
  {
    return new(Bytes, Size.Width, Size.Height, Channels, BytesPerChannel);
  }
}
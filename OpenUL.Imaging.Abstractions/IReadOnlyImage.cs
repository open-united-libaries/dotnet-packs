using OpenUL.Imaging;

namespace OpenUL.Imaging;

public interface IReadOnlyImage
{
  byte Channels { get; }
  ImageChannelFormat ChannelFormat { get; }

  (int Width, int Height) Size { get; }
  ReadOnlyMemory<byte> DataAsMemory { get; }

}

public interface IReadOnlyImage<TPixel> : IReadOnlyImage
where TPixel : IPixel
{
  byte IReadOnlyImage.Channels => TPixel.Channels;
  ImageChannelFormat IReadOnlyImage.ChannelFormat => TPixel.ChannelFormat;

  TPixel this[int x, int y] { get; }
}

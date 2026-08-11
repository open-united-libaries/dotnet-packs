namespace OpenULAN.Assets.Media;

public interface IReadOnlyImage
{
  byte Channels { get; }
  byte BytesPerChannel { get; }
  (int Width, int Height) Size { get; }
  (int X, int Y) Offset { get; }
  ReadOnlyMemory<byte> Data { get; }
}

public interface IReadOnlyImage<TPixel> : IReadOnlyImage
  where TPixel : IPixel
{
  byte IReadOnlyImage.Channels => TPixel.Channels;
  byte IReadOnlyImage.BytesPerChannel => TPixel.BytesPerChannel;

  TPixel this[int x, int y] { get; }
}
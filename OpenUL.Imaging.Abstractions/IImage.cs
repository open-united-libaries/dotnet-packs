using System.Collections.Immutable;

namespace OpenUL.Imaging;

public interface IImage : IReadOnlyImage
{
  byte[] Data { get; }
  ReadOnlyMemory<byte> IReadOnlyImage.DataAsMemory { get => Data; }
}

public interface IImage<TPixel> : IReadOnlyImage<TPixel>, IImage
where TPixel : IPixel
{
  new ref TPixel this[int x, int y] { get; }
  TPixel IReadOnlyImage<TPixel>.this[int x, int y] { get => this[x, y]; }
}
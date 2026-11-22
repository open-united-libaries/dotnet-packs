namespace OpenUL.Imaging;

public static class ReadOnlyImageExtensions
{
  extension<TImage>(TImage image) where TImage : IReadOnlyImage
  {
    public ReadOnlySpan<byte> Data => image.DataAsMemory.Span;
  }
}
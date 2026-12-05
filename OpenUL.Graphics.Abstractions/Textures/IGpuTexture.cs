namespace OpenUL.Graphics;

public interface IGpuTexture : IDisposable
{
  int Width { get; }
  int Height { get; }
  int MipLevels { get; }
  TextureFormat Format { get; }
  TextureUsage Usage { get; }
  IGpuTextureView DefaultView { get; }

  void Write(ReadOnlySpan<byte> data, int width, int height, int x = 0, int y = 0);
  void GenerateMipmaps();
}

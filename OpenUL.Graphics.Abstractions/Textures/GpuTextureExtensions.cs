namespace OpenUL.Graphics;

public static class GpuTextureExtensions
{
  public static void Write(this IGpuTexture texture, ReadOnlySpan<byte> data)
    => texture.Write(data, texture.Width, texture.Height);
}

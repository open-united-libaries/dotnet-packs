namespace OpenUL.Graphics;

public interface IGpuTextureView : IDisposable
{
  IGpuTexture Texture { get; }
  TextureFormat Format { get; }
}

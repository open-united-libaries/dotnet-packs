namespace OpenUL.Graphics;

public interface ISwapchainFrame : IDisposable
{
  IGpuTextureView TextureView { get; }
  void Present();
}

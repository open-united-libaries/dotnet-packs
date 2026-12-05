namespace OpenUL.Graphics;

[Flags]
public enum TextureUsage
{
  None = 0,
  Sampled = 1 << 0,
  RenderTarget = 1 << 1,
  DepthStencil = 1 << 2,
  CopySrc = 1 << 3,
  CopyDst = 1 << 4,
}

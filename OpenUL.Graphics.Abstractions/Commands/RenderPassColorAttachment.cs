using OpenUL.Drawing;

namespace OpenUL.Graphics;

public readonly record struct RenderPassColorAttachment
(
  IGpuTextureView View,
  LoadOp LoadOp = LoadOp.Clear,
  StoreOp StoreOp = StoreOp.Store,
  ColorRGBA<float> ClearColor = default
)
{
  public RenderPassColorAttachment(
    IGpuTexture texture,
    LoadOp loadOp = LoadOp.Clear,
    StoreOp storeOp = StoreOp.Store,
    ColorRGBA<float> clearColor = default)
    : this(texture.DefaultView, loadOp, storeOp, clearColor)
  { }
}

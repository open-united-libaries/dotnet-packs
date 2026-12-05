namespace OpenUL.Graphics;

public readonly record struct RenderPassDepthAttachment
(
  IGpuTextureView View,
  LoadOp LoadOp = LoadOp.Clear,
  StoreOp StoreOp = StoreOp.Store,
  float ClearDepth = 1.0f
)
{
  public RenderPassDepthAttachment(
    IGpuTexture texture,
    LoadOp loadOp = LoadOp.Clear,
    StoreOp storeOp = StoreOp.Store,
    float clearDepth = 1.0f)
    : this(texture.DefaultView, loadOp, storeOp, clearDepth)
  { }
}

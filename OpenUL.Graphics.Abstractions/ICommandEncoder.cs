using OpenUL.Drawing;

namespace OpenUL.Graphics;

public enum LoadOp
{
  Load,
  Clear,
  DontCare,
}

public enum StoreOp
{
  Store,
  DontCare,
}

public readonly record struct RenderPassColorAttachment
(
  IGpuTextureView View,
  LoadOp LoadOp = LoadOp.Clear,
  StoreOp StoreOp = StoreOp.Store,
  ColorRGBA<float> ClearColor = default
);

public readonly record struct RenderPassDepthAttachment
(
  IGpuTextureView View,
  LoadOp LoadOp = LoadOp.Clear,
  StoreOp StoreOp = StoreOp.Store,
  float ClearDepth = 1.0f
);

public readonly record struct RenderPassDesc
{
  public RenderPassDesc(RenderPassColorAttachment colorAttachment, RenderPassDepthAttachment? depthAttachment = null)
  {
    ColorAttachments = [colorAttachment];
    DepthAttachment = depthAttachment;
  }

  public RenderPassDesc(RenderPassColorAttachment[] colorAttachments, RenderPassDepthAttachment? depthAttachment = null)
  {
    ColorAttachments = colorAttachments;
    DepthAttachment = depthAttachment;
  }

  public RenderPassColorAttachment[] ColorAttachments { get; init; }
  public RenderPassDepthAttachment? DepthAttachment { get; init; }
}

public interface ICommandBuffer : IDisposable;

public interface IRenderPassEncoder : IDisposable
{
  void SetPipeline(IRenderPipeline pipeline);
  void SetVertexBuffer(uint slot, IGpuBuffer buffer, ulong offset = 0);
  void SetIndexBuffer(IGpuBuffer buffer, IndexFormat format = IndexFormat.UInt32, ulong offset = 0);
  void SetBindGroup(uint groupIndex, IBindGroup bindGroup);
  void SetViewport(float x, float y, float width, float height, float minDepth = 0f, float maxDepth = 1f);
  void SetScissor(int x, int y, int width, int height);
  void Draw(uint vertexCount, uint instanceCount = 1, uint firstVertex = 0, uint firstInstance = 0);
  void DrawIndexed(uint indexCount, uint instanceCount = 1, uint firstIndex = 0, int vertexOffset = 0, uint firstInstance = 0);
  void End();
}

public interface ICommandEncoder : IDisposable
{
  IRenderPassEncoder BeginRenderPass(RenderPassDesc desc);
  ICommandBuffer Finish();
}

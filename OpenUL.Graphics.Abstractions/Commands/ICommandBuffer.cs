namespace OpenUL.Graphics;

public interface ICommandBuffer : IDisposable
{
  void BeginRenderPass(RenderPassDesc desc);
  void SetPipeline(IRenderPipeline pipeline);
  void SetVertexBuffer(uint slot, IGpuBuffer buffer, ulong offset = 0);
  void SetIndexBuffer(IGpuBuffer buffer, IndexFormat format = IndexFormat.UInt32, ulong offset = 0);
  void SetBindGroup(uint groupIndex, IBindGroup bindGroup);
  void SetViewport(float x, float y, float width, float height, float minDepth = 0f, float maxDepth = 1f);
  void SetScissor(int x, int y, int width, int height);
  void Draw(uint vertexCount, uint instanceCount = 1, uint firstVertex = 0, uint firstInstance = 0);
  void DrawIndexed(uint indexCount, uint instanceCount = 1, uint firstIndex = 0, int vertexOffset = 0, uint firstInstance = 0);
  void EndRenderPass();
  void Submit();
}

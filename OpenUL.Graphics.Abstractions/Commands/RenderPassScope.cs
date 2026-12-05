namespace OpenUL.Graphics;

public readonly struct RenderPassScope(ICommandBuffer commandBuffer) : IDisposable
{
  public void Dispose() => commandBuffer.EndRenderPass();
}

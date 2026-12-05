namespace OpenUL.Graphics;

public static class CommandBufferExtensions
{
  public static RenderPassScope RecordPass(this ICommandBuffer cmd, RenderPassDesc desc)
  {
    cmd.BeginRenderPass(desc);
    return new RenderPassScope(cmd);
  }

  public static RenderPassScope RecordPass(this ICommandBuffer cmd, RenderPassColorAttachment colorAttachment, RenderPassDepthAttachment? depthAttachment = null)
    => cmd.RecordPass(new RenderPassDesc(colorAttachment, depthAttachment));

  public static RenderPassScope RecordPass(this ICommandBuffer cmd, RenderPassDepthAttachment depthAttachment)
    => cmd.RecordPass(new RenderPassDesc(depthAttachment));
}

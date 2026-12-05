namespace OpenUL.Graphics;

public readonly record struct RenderPassDesc
{
  public RenderPassDesc(RenderPassColorAttachment colorAttachment, RenderPassDepthAttachment? depthAttachment = null)
  {
    ColorAttachments = [colorAttachment];
    DepthAttachment = depthAttachment;
  }

  public RenderPassDesc(RenderPassColorAttachment[]? colorAttachments, RenderPassDepthAttachment? depthAttachment = null)
  {
    ColorAttachments = colorAttachments;
    DepthAttachment = depthAttachment;
  }

  public RenderPassDesc(RenderPassDepthAttachment depthAttachment)
  {
    ColorAttachments = null;
    DepthAttachment = depthAttachment;
  }

  public RenderPassColorAttachment[]? ColorAttachments { get; init; }
  public RenderPassDepthAttachment? DepthAttachment { get; init; }
}

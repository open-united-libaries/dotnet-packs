namespace OpenUL.Graphics;

public readonly record struct RenderPipelineDesc
{
  public RenderPipelineDesc() { }
  public required IShaderModule VertexShader { get; init; }
  public required IShaderModule FragmentShader { get; init; }
  public VertexBufferLayout[]? VertexBuffers { get; init; }
  public IBindGroupLayout[]? BindGroupLayouts { get; init; }
  public TextureFormat[]? ColorFormats { get; init; }
  public TextureFormat? DepthFormat { get; init; }
  public PrimitiveTopology Topology { get; init; } = PrimitiveTopology.TriangleList;
  public CullMode CullMode { get; init; } = CullMode.None;
  public bool DepthTest { get; init; }
  public bool DepthWrite { get; init; }
  public CompareOp DepthCompare { get; init; } = CompareOp.Less;
  public bool AlphaBlend { get; init; }
}

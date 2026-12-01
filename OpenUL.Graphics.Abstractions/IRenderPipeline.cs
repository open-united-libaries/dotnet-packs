namespace OpenUL.Graphics;

public enum VertexFormat
{
  Float,
  Float2,
  Float3,
  Float4,
  Int,
  Int2,
  Int3,
  Int4,
  UInt,
  UByte4Norm,
}

public enum IndexFormat
{
  UInt16,
  UInt32,
}

public enum PrimitiveTopology
{
  TriangleList,
  TriangleStrip,
  LineList,
  PointList,
}

public enum CullMode
{
  None,
  Front,
  Back,
}

public readonly record struct VertexAttribute(uint Location, VertexFormat Format, uint Offset);

public readonly record struct VertexBufferLayout(uint Stride, VertexAttribute[] Attributes);

public readonly record struct RenderPipelineDesc
{
  public RenderPipelineDesc() { }
  public required IShaderModule VertexShader { get; init; }
  public required IShaderModule FragmentShader { get; init; }
  public VertexBufferLayout[] VertexBuffers { get; init; } = [];
  public IBindGroupLayout[] BindGroupLayouts { get; init; } = [];
  public required TextureFormat[] ColorFormats { get; init; }
  public TextureFormat? DepthFormat { get; init; }
  public PrimitiveTopology Topology { get; init; } = PrimitiveTopology.TriangleList;
  public CullMode CullMode { get; init; } = CullMode.None;
  public bool DepthTest { get; init; }
  public bool DepthWrite { get; init; }
  public bool AlphaBlend { get; init; }
}

public interface IRenderPipeline : IDisposable;

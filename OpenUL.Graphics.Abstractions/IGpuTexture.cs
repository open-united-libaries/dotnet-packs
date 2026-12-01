namespace OpenUL.Graphics;

public enum TextureFormat
{
  RGBA_8Unorm,
  RGBA_8UnormSrgb,
  BGRA_8Unorm,
  BGRA_8UnormSrgb,
  Depth24PlusStencil8,
  Depth32Float,
}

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

public readonly record struct TextureDesc(int Width, int Height, TextureFormat Format, TextureUsage Usage);

public interface IGpuTextureView : IDisposable
{
  IGpuTexture Texture { get; }
  TextureFormat Format { get; }
}

public interface IGpuTexture : IDisposable
{
  int Width { get; }
  int Height { get; }
  TextureFormat Format { get; }
  TextureUsage Usage { get; }
  IGpuTextureView DefaultView { get; }
}

public enum FilterMode
{
  Nearest,
  Linear,
}

public enum AddressMode
{
  Repeat,
  MirroredRepeat,
  ClampToEdge,
}

public readonly record struct SamplerDesc
{
  public SamplerDesc() { }
  public FilterMode MinFilter { get; init; } = FilterMode.Linear;
  public FilterMode MagFilter { get; init; } = FilterMode.Linear;
  public AddressMode AddressU { get; init; } = AddressMode.Repeat;
  public AddressMode AddressV { get; init; } = AddressMode.Repeat;
}

public interface IGpuSampler : IDisposable;

namespace OpenUL.Graphics;

public enum BindingType
{
  UniformBuffer,
  StorageBuffer,
  SampledTexture,
  Sampler,
}

public readonly record struct BindGroupLayoutEntry(uint Binding, ShaderStage Visibility, BindingType Type);

public readonly record struct BindGroupLayoutDesc(BindGroupLayoutEntry[] Entries);

public interface IBindGroupLayout : IDisposable;

public readonly record struct BindGroupEntry
{
  public uint Binding { get; init; }
  public IGpuBuffer? Buffer { get; init; }
  public ulong Offset { get; init; }
  public ulong Size { get; init; }
  public IGpuTextureView? TextureView { get; init; }
  public IGpuSampler? Sampler { get; init; }

  public static BindGroupEntry UniformBuffer(uint binding, IGpuBuffer buffer, ulong offset = 0, ulong size = 0)
    => new() { Binding = binding, Buffer = buffer, Offset = offset, Size = size == 0 ? buffer.Size - offset : size };

  public static BindGroupEntry StorageBuffer(uint binding, IGpuBuffer buffer, ulong offset = 0, ulong size = 0)
    => new() { Binding = binding, Buffer = buffer, Offset = offset, Size = size == 0 ? buffer.Size - offset : size };

  public static BindGroupEntry Texture(uint binding, IGpuTextureView view)
    => new() { Binding = binding, TextureView = view };

  public static BindGroupEntry TextureSampler(uint binding, IGpuSampler sampler)
    => new() { Binding = binding, Sampler = sampler };
}

public readonly record struct BindGroupDesc(IBindGroupLayout Layout, BindGroupEntry[] Entries);

public interface IBindGroup : IDisposable;

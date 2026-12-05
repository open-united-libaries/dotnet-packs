namespace OpenUL.Graphics;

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

  public static BindGroupEntry Texture(uint binding, IGpuTexture texture)
    => Texture(binding, texture.DefaultView);

  public static BindGroupEntry TextureSampler(uint binding, IGpuSampler sampler)
    => new() { Binding = binding, Sampler = sampler };
}

namespace OpenUL.Graphics;

[Flags]
public enum BufferUsage
{
  None = 0,
  Vertex = 1 << 0,
  Index = 1 << 1,
  Uniform = 1 << 2,
  Storage = 1 << 3,
  CopySrc = 1 << 4,
  CopyDst = 1 << 5,
}

public readonly record struct BufferDesc(ulong Size, BufferUsage Usage);

public interface IGpuBuffer : IDisposable
{
  ulong Size { get; }
  BufferUsage Usage { get; }
}

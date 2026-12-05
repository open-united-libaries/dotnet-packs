namespace OpenUL.Graphics;

public interface IGpuBuffer : IDisposable
{
  ulong Size { get; }
  BufferUsage Usage { get; }
  void Write(ReadOnlySpan<byte> data, ulong offset = 0);
}

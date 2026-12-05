using System.Runtime.InteropServices;

namespace OpenUL.Graphics;

public static class GpuBufferExtensions
{
  public static void Write<T>(this IGpuBuffer buffer, ReadOnlySpan<T> data, ulong offset = 0)
    where T : unmanaged
    => buffer.Write(MemoryMarshal.AsBytes(data), offset);

  public static void Write<T>(this IGpuBuffer buffer, in T value, ulong offset = 0)
    where T : unmanaged
    => buffer.Write(MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(in value, 1)), offset);
}

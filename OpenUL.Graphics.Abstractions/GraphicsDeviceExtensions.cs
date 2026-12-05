using System.Runtime.InteropServices;
using OpenUL.Windowing;

namespace OpenUL.Graphics;

public static class GraphicsDeviceExtensions
{
  public static ISwapchain CreateSwapchain(
    this IGraphicsDevice device,
    IWindow window,
    TextureFormat format = TextureFormat.BGRA_8UnormSrgb,
    bool vSync = true
  )
    => device.CreateSwapchain(new(window.Handle, window.Size, format, vSync));

  public static IGpuBuffer CreateBuffer<T>(this IGraphicsDevice device, BufferUsage usage, ReadOnlySpan<T> initialData)
  where T : unmanaged
  {
    ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes(initialData);
    IGpuBuffer buffer = device.CreateBuffer(new((ulong)bytes.Length, usage | BufferUsage.CopyDst));
    buffer.Write(bytes);
    return buffer;
  }
}

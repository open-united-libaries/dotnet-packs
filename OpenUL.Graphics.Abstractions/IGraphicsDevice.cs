using System.Runtime.InteropServices;

namespace OpenUL.Graphics;

public interface IGraphicsDevice : IDisposable
{
  string AdapterName { get; }

  ISwapchain CreateSwapchain(SwapchainDesc desc);
  IGpuBuffer CreateBuffer(BufferDesc desc);
  IGpuTexture CreateTexture(TextureDesc desc);
  IGpuSampler CreateSampler(SamplerDesc desc);
  IShaderModule CreateShader(ShaderCode code);
  IBindGroupLayout CreateBindGroupLayout(BindGroupLayoutDesc desc);
  IBindGroup CreateBindGroup(BindGroupDesc desc);
  IRenderPipeline CreateRenderPipeline(RenderPipelineDesc desc);
  ICommandEncoder CreateCommandEncoder();

  void WriteBuffer(IGpuBuffer buffer, ReadOnlySpan<byte> data, ulong offset = 0);
  void WriteTexture(IGpuTexture texture, ReadOnlySpan<byte> data, int width, int height, int x = 0, int y = 0);
  void Submit(ICommandBuffer commandBuffer);
  void WaitIdle();
}

public static class GraphicsDeviceExtensions
{
  public static void WriteBuffer<T>(this IGraphicsDevice device, IGpuBuffer buffer, ReadOnlySpan<T> data, ulong offset = 0)
    where T : unmanaged
    => device.WriteBuffer(buffer, MemoryMarshal.AsBytes(data), offset);

  public static IGpuBuffer CreateBuffer<T>(this IGraphicsDevice device, BufferUsage usage, ReadOnlySpan<T> initialData)
    where T : unmanaged
  {
    ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes(initialData);
    IGpuBuffer buffer = device.CreateBuffer(new((ulong)bytes.Length, usage | BufferUsage.CopyDst));
    device.WriteBuffer(buffer, bytes);
    return buffer;
  }
}

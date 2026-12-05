namespace OpenUL.Graphics;

public interface IGraphicsDevice : IDisposable
{
  string AdapterName { get; }

  ISwapchain CreateSwapchain(SwapchainDesc desc);
  IGpuBuffer CreateBuffer(BufferDesc desc);
  IGpuTexture CreateTexture(TextureDesc desc);
  IGpuSampler CreateSampler(SamplerDesc desc);
  IShaderModule CreateShader(ShaderCode code);
  IBindGroupLayout CreateBindGroupLayout(BindGroupLayoutEntry[] entries);
  IRenderPipeline CreateRenderPipeline(RenderPipelineDesc desc);
  ICommandBuffer CreateCommandBuffer();

  void WaitIdle();
}

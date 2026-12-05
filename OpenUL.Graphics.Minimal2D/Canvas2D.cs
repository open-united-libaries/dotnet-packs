using System.Numerics;
using System.Runtime.CompilerServices;
using OpenUL.Drawing;
using OpenUL.Imaging;
using OpenUL.Windowing;

namespace OpenUL.Graphics.Minimal2D;

public sealed class Canvas2D : IDisposable
{
  private const uint ShapeFillRect = 0;
  private const uint ShapeDrawRect = 1;
  private const uint ShapeFillCircle = 2;
  private const uint ShapeDrawCircle = 3;
  private const uint ShapeDrawLine = 4;
  private const uint ShapeFillTriangle = 5;
  private const uint ShapeDrawTexture = 6;

  private readonly record struct Batch(IGpuTextureView TextureView, uint FirstInstance, uint InstanceCount);

  private readonly IGraphicsDevice Device;
  private readonly ISwapchain? OwnedSwapchain;
  private readonly bool OwnsDevice;
  private readonly IGpuTexture WhiteTexture;
  private readonly IGpuSampler Sampler;
  private readonly IGpuBuffer UniformBuffer;
  private readonly IBindGroupLayout FrameBindGroupLayout;
  private readonly IBindGroupLayout TextureBindGroupLayout;
  private readonly IRenderPipeline Pipeline;

  private readonly Dictionary<IGpuTextureView, IBindGroup> TextureBindGroupCache = [];
  private readonly List<Batch> Batches = [];

  private IGpuBuffer OffsetBuffer;
  private IGpuBuffer DataBuffer;
  private IBindGroup FrameBindGroup;

  private uint[] Offsets;
  private uint[] Data;
  private int ShapeCount;
  private int DataCount;

  private IGpuTextureView? CurrentTexture;
  private uint CurrentBatchStart;

  private bool ShouldClear;
  private ColorRGBA<float> ClearColor;
  private bool Disposed;

  public static Canvas2D Create<TProvider>(IWindow window, bool vSync = true)
    where TProvider : IGraphicsProvider
    => Create(TProvider.Backend, window.Handle, window.Size, vSync);

  public static Canvas2D Create(IGraphicsBackend backend, IWindow window, bool vSync = true)
    => Create(backend, window.Handle, window.Size, vSync);

  public static Canvas2D Create(IGraphicsBackend backend, WindowHandle windowHandle, PixelSize size, bool vSync = true)
  {
    IGraphicsDevice device = backend.CreateDevice();
    try
    {
      ISwapchain swapchain = device.CreateSwapchain(new(windowHandle, size, vSync: vSync));
      try
      {
        return new Canvas2D(device, swapchain, ownsDevice: true);
      }
      catch
      {
        swapchain.Dispose();
        throw;
      }
    }
    catch
    {
      device.Dispose();
      throw;
    }
  }

  public Canvas2D(IGraphicsDevice device, TextureFormat targetFormat, int initialShapeCapacity = 1024)
    : this(device, ownedSwapchain: null, targetFormat, ownsDevice: false, initialShapeCapacity)
  { }

  private Canvas2D(IGraphicsDevice device, ISwapchain swapchain, bool ownsDevice, int initialShapeCapacity = 1024)
    : this(device, swapchain, swapchain.Format, ownsDevice, initialShapeCapacity)
  { }

  private Canvas2D(IGraphicsDevice device, ISwapchain? ownedSwapchain, TextureFormat targetFormat, bool ownsDevice, int initialShapeCapacity)
  {
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(initialShapeCapacity);

    Device = device;
    OwnedSwapchain = ownedSwapchain;
    OwnsDevice = ownsDevice;

    Offsets = new uint[initialShapeCapacity];
    Data = new uint[initialShapeCapacity * 6];

    WhiteTexture = device.CreateTexture(new(1, 1, TextureFormat.RGBA_8Unorm, TextureUsage.Sampled | TextureUsage.CopyDst));
    WhiteTexture.Write([255, 255, 255, 255]);

    Sampler = device.CreateSampler(new()
    {
      MinFilter = FilterMode.Linear,
      MagFilter = FilterMode.Linear,
      AddressU = AddressMode.ClampToEdge,
      AddressV = AddressMode.ClampToEdge,
    });

    UniformBuffer = device.CreateBuffer(new(16, BufferUsage.Uniform | BufferUsage.CopyDst));
    OffsetBuffer = device.CreateBuffer(new((ulong)(Offsets.Length * sizeof(uint)), BufferUsage.Storage | BufferUsage.CopyDst));
    DataBuffer = device.CreateBuffer(new((ulong)(Data.Length * sizeof(uint)), BufferUsage.Storage | BufferUsage.CopyDst));

    FrameBindGroupLayout = device.CreateBindGroupLayout([
      new BindGroupLayoutEntry(0, ShaderStage.Vertex, BindingType.UniformBuffer),
      new BindGroupLayoutEntry(1, ShaderStage.Vertex, BindingType.StorageBuffer),
      new BindGroupLayoutEntry(2, ShaderStage.Vertex | ShaderStage.Fragment, BindingType.StorageBuffer),
    ]);

    TextureBindGroupLayout = device.CreateBindGroupLayout([
      new BindGroupLayoutEntry(0, ShaderStage.Fragment, BindingType.SampledTexture),
      new BindGroupLayoutEntry(1, ShaderStage.Fragment, BindingType.Sampler),
    ]);

    FrameBindGroup = CreateFrameBindGroup();

    using var vs = device.CreateShader(new(ShaderStage.Vertex, ShaderFormat.SpirV, Minimal2DShaders.VertexSpirV));
    using var fs = device.CreateShader(new(ShaderStage.Fragment, ShaderFormat.SpirV, Minimal2DShaders.FragmentSpirV));

    Pipeline = device.CreateRenderPipeline(new()
    {
      VertexShader = vs,
      FragmentShader = fs,
      VertexBuffers = [],
      BindGroupLayouts = [FrameBindGroupLayout, TextureBindGroupLayout],
      ColorFormats = [targetFormat],
      CullMode = CullMode.None,
      DepthTest = false,
      DepthWrite = false,
      AlphaBlend = true,
    });
  }

  public IGraphicsDevice GraphicsDevice => Device;
  public ISwapchain? Swapchain => OwnedSwapchain;
  public PixelSize Size => OwnedSwapchain?.Size ?? default;
  public int Width => Size.Width;
  public int Height => Size.Height;

  public void Resize(PixelSize size)
  {
    OwnedSwapchain?.Resize(size);
  }

  public IGpuTexture CreateTexture(ReadOnlySpan<byte> rgbaBytes, int width, int height, bool sRgb = true)
  {
    TextureFormat format = sRgb ? TextureFormat.RGBA_8UnormSrgb : TextureFormat.RGBA_8Unorm;
    IGpuTexture texture = Device.CreateTexture(new(width, height, format, TextureUsage.Sampled | TextureUsage.CopyDst));
    texture.Write(rgbaBytes);
    return texture;
  }

  public IGpuTexture CreateTexture(in ReadOnlyValueImage image, bool sRgb = true)
    => CreateTextureCore(image.DataAsMemory.Span, image.Size.Width, image.Size.Height, image.Channels, image.ChannelFormat, sRgb);

  public IGpuTexture CreateTexture(IReadOnlyImage image, bool sRgb = true)
    => CreateTextureCore(image.DataAsMemory.Span, image.Size.Width, image.Size.Height, image.Channels, image.ChannelFormat, sRgb);

  public void ReleaseTexture(IGpuTexture texture) => ReleaseTexture(texture.DefaultView);

  public void ReleaseTexture(IGpuTextureView textureView)
  {
    if (TextureBindGroupCache.Remove(textureView, out IBindGroup? group))
    {
      Device.WaitIdle();
      group.Dispose();
    }
  }

  public void Clear(ColorRGBA<float> color)
  {
    ShouldClear = true;
    ClearColor = color;
  }

  public void FillRect(float x, float y, float width, float height, ColorRGBA<float> color)
  {
    if (width <= 0f || height <= 0f) return;

    SetTexture(WhiteTexture.DefaultView);
    uint o = BeginCommand(ShapeFillRect, 5);
    Data[o + 0] = FloatBits(x);
    Data[o + 1] = FloatBits(y);
    Data[o + 2] = FloatBits(width);
    Data[o + 3] = FloatBits(height);
    Data[o + 4] = PackColor(color);
  }

  public void DrawRect(float x, float y, float width, float height, ColorRGBA<float> color, float thickness = 1f)
  {
    if (width <= 0f || height <= 0f || thickness <= 0f) return;

    SetTexture(WhiteTexture.DefaultView);
    uint o = BeginCommand(ShapeDrawRect, 6);
    Data[o + 0] = FloatBits(x);
    Data[o + 1] = FloatBits(y);
    Data[o + 2] = FloatBits(width);
    Data[o + 3] = FloatBits(height);
    Data[o + 4] = FloatBits(thickness);
    Data[o + 5] = PackColor(color);
  }

  public void FillCircle(float cx, float cy, float radius, ColorRGBA<float> color)
  {
    if (radius <= 0f) return;

    SetTexture(WhiteTexture.DefaultView);
    uint o = BeginCommand(ShapeFillCircle, 4);
    Data[o + 0] = FloatBits(cx);
    Data[o + 1] = FloatBits(cy);
    Data[o + 2] = FloatBits(radius);
    Data[o + 3] = PackColor(color);
  }

  public void DrawCircle(float cx, float cy, float radius, ColorRGBA<float> color, float thickness = 1f)
  {
    if (radius <= 0f || thickness <= 0f) return;

    SetTexture(WhiteTexture.DefaultView);
    uint o = BeginCommand(ShapeDrawCircle, 5);
    Data[o + 0] = FloatBits(cx);
    Data[o + 1] = FloatBits(cy);
    Data[o + 2] = FloatBits(radius);
    Data[o + 3] = FloatBits(thickness);
    Data[o + 4] = PackColor(color);
  }

  public void DrawLine(float x0, float y0, float x1, float y1, ColorRGBA<float> color, float thickness = 1f)
  {
    if (thickness <= 0f) return;

    SetTexture(WhiteTexture.DefaultView);
    uint o = BeginCommand(ShapeDrawLine, 6);
    Data[o + 0] = FloatBits(x0);
    Data[o + 1] = FloatBits(y0);
    Data[o + 2] = FloatBits(x1);
    Data[o + 3] = FloatBits(y1);
    Data[o + 4] = FloatBits(thickness);
    Data[o + 5] = PackColor(color);
  }

  public void FillTriangle(float x0, float y0, float x1, float y1, float x2, float y2, ColorRGBA<float> color)
  {
    SetTexture(WhiteTexture.DefaultView);
    uint o = BeginCommand(ShapeFillTriangle, 7);
    Data[o + 0] = FloatBits(x0);
    Data[o + 1] = FloatBits(y0);
    Data[o + 2] = FloatBits(x1);
    Data[o + 3] = FloatBits(y1);
    Data[o + 4] = FloatBits(x2);
    Data[o + 5] = FloatBits(y2);
    Data[o + 6] = PackColor(color);
  }

  public void DrawTexture(IGpuTexture texture, float x, float y, ColorRGBA<float>? tint = null)
    => DrawTexture(texture.DefaultView, x, y, texture.Width, texture.Height, 0f, 0f, 1f, 1f, tint);

  public void DrawTexture(IGpuTexture texture, float x, float y, float width, float height, ColorRGBA<float>? tint = null)
    => DrawTexture(texture.DefaultView, x, y, width, height, 0f, 0f, 1f, 1f, tint);

  public void DrawTexture(
    IGpuTexture texture,
    float x,
    float y,
    float width,
    float height,
    float srcX,
    float srcY,
    float srcWidth,
    float srcHeight,
    ColorRGBA<float>? tint = null)
  {
    float invW = 1f / texture.Width;
    float invH = 1f / texture.Height;
    DrawTexture(
      texture.DefaultView,
      x, y, width, height,
      srcX * invW, srcY * invH,
      (srcX + srcWidth) * invW, (srcY + srcHeight) * invH,
      tint);
  }

  public void DrawTexture(IGpuTextureView textureView, float x, float y, float width, float height, ColorRGBA<float>? tint = null)
    => DrawTexture(textureView, x, y, width, height, 0f, 0f, 1f, 1f, tint);

  public void DrawTexture(
    IGpuTextureView textureView,
    float x,
    float y,
    float width,
    float height,
    float u0,
    float v0,
    float u1,
    float v1,
    ColorRGBA<float>? tint = null)
  {
    if (width <= 0f || height <= 0f) return;

    SetTexture(textureView);
    uint o = BeginCommand(ShapeDrawTexture, 9);
    Data[o + 0] = FloatBits(x);
    Data[o + 1] = FloatBits(y);
    Data[o + 2] = FloatBits(width);
    Data[o + 3] = FloatBits(height);
    Data[o + 4] = FloatBits(u0);
    Data[o + 5] = FloatBits(v0);
    Data[o + 6] = FloatBits(u1);
    Data[o + 7] = FloatBits(v1);
    Data[o + 8] = PackColor(tint ?? new ColorRGBA<float>(1f, 1f, 1f, 1f));
  }

  public void Render()
  {
    if (OwnedSwapchain is null)
    {
      throw new InvalidOperationException("Canvas2D was not created with a swapchain. Pass a swapchain or texture view to Render(...).");
    }
    Render(OwnedSwapchain);
  }

  public void Render(ISwapchain swapchain)
  {
    using var frame = swapchain.AcquireNextFrame();
    if (frame is null)
    {
      ResetQueue();
      return;
    }

    Render(frame.TextureView);
    frame.Present();
  }

  public void Render(IGpuTextureView target)
  {
    ObjectDisposedException.ThrowIf(Disposed, this);

    FlushCurrentBatch();

    if (Batches.Count == 0 && !ShouldClear)
    {
      return;
    }

    if (ShapeCount > 0)
    {
      EnsureGpuBufferCapacities();
      OffsetBuffer.Write<uint>(Offsets.AsSpan(0, ShapeCount));
      DataBuffer.Write<uint>(Data.AsSpan(0, DataCount));
    }

    var screenSize = new Vector4(target.Texture.Width, target.Texture.Height, 0f, 0f);
    UniformBuffer.Write(screenSize);

    using var cmd = Device.CreateCommandBuffer();
    var colorAtt = new RenderPassColorAttachment(
      target,
      LoadOp: ShouldClear ? LoadOp.Clear : LoadOp.Load,
      StoreOp: StoreOp.Store,
      ClearColor: ClearColor
    );

    using (cmd.RecordPass(colorAtt))
    {
      if (Batches.Count > 0)
      {
        cmd.SetPipeline(Pipeline);
        cmd.SetBindGroup(0, FrameBindGroup);

        for (int i = 0; i < Batches.Count; i++)
        {
          Batch b = Batches[i];
          cmd.SetBindGroup(1, GetOrCreateTextureBindGroup(b.TextureView));
          cmd.Draw(vertexCount: 6, instanceCount: b.InstanceCount, firstVertex: 0, firstInstance: b.FirstInstance);
        }
      }
    }

    cmd.Submit();

    ResetQueue();
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private uint BeginCommand(uint kind, int wordCount)
  {
    if (ShapeCount >= Offsets.Length)
    {
      Array.Resize(ref Offsets, Offsets.Length * 2);
    }

    if (DataCount + wordCount > Data.Length)
    {
      int newSize = Math.Max(Data.Length * 2, DataCount + wordCount);
      Array.Resize(ref Data, newSize);
    }

    uint dataOffset = (uint)DataCount;
    Offsets[ShapeCount++] = (kind << 28) | dataOffset;
    DataCount += wordCount;
    return dataOffset;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static uint FloatBits(float value) => BitConverter.SingleToUInt32Bits(value);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static uint PackColor(ColorRGBA<float> c)
  {
    uint r = (uint)Math.Clamp((int)(c.R * 255f + 0.5f), 0, 255);
    uint g = (uint)Math.Clamp((int)(c.G * 255f + 0.5f), 0, 255);
    uint b = (uint)Math.Clamp((int)(c.B * 255f + 0.5f), 0, 255);
    uint a = (uint)Math.Clamp((int)(c.A * 255f + 0.5f), 0, 255);
    return r | (g << 8) | (b << 16) | (a << 24);
  }

  private void SetTexture(IGpuTextureView view)
  {
    if (CurrentTexture is null)
    {
      CurrentTexture = view;
      CurrentBatchStart = (uint)ShapeCount;
      return;
    }

    if (!ReferenceEquals(CurrentTexture, view))
    {
      FlushCurrentBatch();
      CurrentTexture = view;
      CurrentBatchStart = (uint)ShapeCount;
    }
  }

  private void FlushCurrentBatch()
  {
    if (CurrentTexture is null) return;
    uint count = (uint)ShapeCount - CurrentBatchStart;
    if (count > 0)
    {
      Batches.Add(new(CurrentTexture, CurrentBatchStart, count));
    }
    CurrentTexture = null;
  }

  private IBindGroup CreateFrameBindGroup()
    => FrameBindGroupLayout.CreateBindGroup([
      BindGroupEntry.UniformBuffer(0, UniformBuffer),
      BindGroupEntry.StorageBuffer(1, OffsetBuffer),
      BindGroupEntry.StorageBuffer(2, DataBuffer),
    ]);

  private IBindGroup GetOrCreateTextureBindGroup(IGpuTextureView view)
  {
    if (!TextureBindGroupCache.TryGetValue(view, out IBindGroup? group))
    {
      group = TextureBindGroupLayout.CreateBindGroup([
        BindGroupEntry.Texture(0, view),
        BindGroupEntry.TextureSampler(1, Sampler),
      ]);
      TextureBindGroupCache[view] = group;
    }
    return group;
  }

  private void EnsureGpuBufferCapacities()
  {
    bool resized = false;

    ulong requiredOffsetBytes = (ulong)(ShapeCount * sizeof(uint));
    if (requiredOffsetBytes > OffsetBuffer.Size)
    {
      Device.WaitIdle();
      OffsetBuffer.Dispose();
      OffsetBuffer = Device.CreateBuffer(new(Math.Max(requiredOffsetBytes, OffsetBuffer.Size * 2), BufferUsage.Storage | BufferUsage.CopyDst));
      resized = true;
    }

    ulong requiredDataBytes = (ulong)(DataCount * sizeof(uint));
    if (requiredDataBytes > DataBuffer.Size)
    {
      if (!resized) Device.WaitIdle();
      DataBuffer.Dispose();
      DataBuffer = Device.CreateBuffer(new(Math.Max(requiredDataBytes, DataBuffer.Size * 2), BufferUsage.Storage | BufferUsage.CopyDst));
      resized = true;
    }

    if (resized)
    {
      FrameBindGroup.Dispose();
      FrameBindGroup = CreateFrameBindGroup();
    }
  }

  private IGpuTexture CreateTextureCore(ReadOnlySpan<byte> data, int width, int height, byte channels, ImageChannelFormat channelFormat, bool sRgb)
  {
    if (channelFormat != ImageChannelFormat.Byte)
    {
      throw new NotSupportedException($"Canvas2D.CreateTexture only supports 8-bit Byte images (got {channelFormat}).");
    }

    if (channels == 4)
    {
      return CreateTexture(data, width, height, sRgb);
    }

    int pixelCount = width * height;
    byte[] rgba = new byte[pixelCount * 4];
    switch (channels)
    {
      case 3:
        for (int i = 0; i < pixelCount; i++)
        {
          int s = i * 3;
          int d = i * 4;
          rgba[d + 0] = data[s + 0];
          rgba[d + 1] = data[s + 1];
          rgba[d + 2] = data[s + 2];
          rgba[d + 3] = 255;
        }
        break;
      case 2:
        for (int i = 0; i < pixelCount; i++)
        {
          byte g = data[i * 2];
          int d = i * 4;
          rgba[d + 0] = g;
          rgba[d + 1] = g;
          rgba[d + 2] = g;
          rgba[d + 3] = data[i * 2 + 1];
        }
        break;
      case 1:
        for (int i = 0; i < pixelCount; i++)
        {
          byte g = data[i];
          int d = i * 4;
          rgba[d + 0] = g;
          rgba[d + 1] = g;
          rgba[d + 2] = g;
          rgba[d + 3] = 255;
        }
        break;
      default:
        throw new NotSupportedException($"Unsupported channel count: {channels}.");
    }

    return CreateTexture(rgba, width, height, sRgb);
  }

  private void ResetQueue()
  {
    ShapeCount = 0;
    DataCount = 0;
    Batches.Clear();
    CurrentTexture = null;
    CurrentBatchStart = 0;
    ShouldClear = false;
  }

  public void Dispose()
  {
    if (Disposed) return;
    Disposed = true;

    Device.WaitIdle();
    foreach (var group in TextureBindGroupCache.Values)
    {
      group.Dispose();
    }
    TextureBindGroupCache.Clear();

    FrameBindGroup.Dispose();
    Pipeline.Dispose();
    TextureBindGroupLayout.Dispose();
    FrameBindGroupLayout.Dispose();
    UniformBuffer.Dispose();
    Sampler.Dispose();
    WhiteTexture.Dispose();
    DataBuffer.Dispose();
    OffsetBuffer.Dispose();

    if (OwnedSwapchain is not null)
    {
      OwnedSwapchain.Dispose();
    }
    if (OwnsDevice)
    {
      Device.Dispose();
    }
  }
}

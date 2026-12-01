using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;
using OpenUL.Assets;
using OpenUL.Audio;
using OpenUL.Audio.FFmpeg;
using OpenUL.Devices;
using OpenUL.Drawing;
using OpenUL.Graphics;
using OpenUL.Graphics.Vulkan;
using OpenUL.Imaging;
using OpenUL.Imaging.STB;
using OpenUL.Windowing;
using OpenUL.Windowing.Desktop;
using OpenUL.Windowing.GLFW;

namespace RenderTest;

public sealed class CubeGame : IDisposable
{
  [StructLayout(LayoutKind.Sequential)]
  private struct Uniforms
  {
    public Matrix4x4 Mvp;
    public Matrix4x4 Model;
  }

  // Subsystems
  private readonly IWindowingBackend<GLFWWindow, DesktopWindowProps> Windowing;
  private readonly GLFWWindow Window;
  private readonly IGraphicsDevice Gpu;
  private readonly ISwapchain Swapchain;
  private readonly IAudioPlayer Audio;
  private readonly AudioMixer Mixer;
  private readonly AssetManager<string> Assets;

  // GPU resources
  private IGpuTexture DepthTexture;
  private readonly IGpuBuffer VertexBuffer;
  private readonly IGpuBuffer IndexBuffer;
  private readonly IGpuBuffer UniformBuffer;
  private readonly IGpuTexture CubeTexture;
  private readonly IGpuSampler Sampler;
  private readonly IBindGroupLayout BindGroupLayout;
  private readonly IBindGroup BindGroup;
  private readonly IRenderPipeline Pipeline;

  // Audio resources
  private readonly Stream JumpSfxStream;
  private readonly Stream MusicStream;
  private readonly AudioMixerController JumpSfx;

  // Input
  private readonly IKeyboard? Keyboard;

  // Game state
  private float Yaw;
  private float Pitch;
  private float SpinSpeed = 1.2f;
  private float CubeY;
  private float VelocityY;
  private const float Gravity = -14.0f;
  private const float JumpVelocity = 6.5f;

  public CubeGame()
  {
    // 1. Windowing
    Windowing = WindowingBackend.SelectDesktop<GLFWWindow>(GLFWProvider.Backend);
    Window = Windowing.OpenWindow(new("OpenUL 3D Cube — Space: Jump, A/D: Spin, Esc: Quit", 960, 640)
    {
      Resizable = true,
    });

    // 2. Graphics
    IGraphicsBackend graphicsBackend = GraphicsBackend.Select(VulkanProvider.Backend);
    Gpu = graphicsBackend.CreateDevice(new() { ApplicationName = "OpenUL RenderTest" });
    Swapchain = Gpu.CreateSwapchain(new(Window.Handle, Window.Size));
    DepthTexture = CreateDepthTexture(Swapchain.Size);

    // 3. Assets (generate a procedural PNG texture into assets/ if missing, then load it through AssetManager)
    string assetsDir = Path.Combine(AppContext.BaseDirectory, "assets");
    Directory.CreateDirectory(assetsDir);
    Assets = new AssetManagerBuilder()
      .Map<Image, STBImage>()
      .MapLoader<FFmpegDecoder, FFmpegAudio>()
      .Create(new FileProvider(assetsDir));

    string textureFile = "cube.png";
    if (!File.Exists(Path.Combine(assetsDir, textureFile)))
    {
      Image generated = GenerateCubeTexture(256, 256);
      Assets.Save(textureFile, generated);
    }


    // 4. Audio (procedural jump "boing" SFX through AudioMixer)
    Audio = AudioPlayer.Create(AudioFormat.Stereo16Bit);
    Mixer = new AudioMixer(Audio.Format);
    JumpSfxStream = GenerateJumpSfx(Audio.Format);
    JumpSfx = Mixer.Add(JumpSfxStream, Audio.Format, volume: 0.4f, initialState: AudioPlaybackState.Paused);
    Audio.TryLoad(Mixer);
    Audio.Play();

    // 5. Upload mesh, texture, shaders, bind group, pipeline
    VertexBuffer = Gpu.CreateBuffer<Vertex>(BufferUsage.Vertex, CubeMesh.Vertices);
    IndexBuffer = Gpu.CreateBuffer<ushort>(BufferUsage.Index, CubeMesh.Indices);
    UniformBuffer = Gpu.CreateBuffer(
      new BufferDesc(
        Size: (ulong)Marshal.SizeOf<Uniforms>(),
        Usage: BufferUsage.Uniform | BufferUsage.CopyDst
      )
    );

    var loadedImg = Assets.Load<Image>(textureFile);
    CubeTexture = Gpu.CreateTexture(new(loadedImg.Size.Width, loadedImg.Size.Height, TextureFormat.RGBA_8UnormSrgb, TextureUsage.Sampled | TextureUsage.CopyDst));
    Gpu.WriteTexture(CubeTexture, loadedImg.Data, loadedImg.Size.Width, loadedImg.Size.Height);

    Sampler = Gpu.CreateSampler(new()
    {
      MinFilter = FilterMode.Linear,
      MagFilter = FilterMode.Linear,
      AddressU = AddressMode.Repeat,
      AddressV = AddressMode.Repeat,
    });

    BindGroupLayout = Gpu.CreateBindGroupLayout(new(
      [
        new BindGroupLayoutEntry(0, ShaderStage.Vertex, BindingType.UniformBuffer),
        new BindGroupLayoutEntry(1, ShaderStage.Fragment, BindingType.SampledTexture),
        new BindGroupLayoutEntry(2, ShaderStage.Fragment, BindingType.Sampler)
      ]
    ));

    BindGroup = Gpu.CreateBindGroup(new BindGroupDesc(
      Layout: BindGroupLayout,
      Entries: [
        BindGroupEntry.UniformBuffer(0, UniformBuffer),
        BindGroupEntry.Texture(1, CubeTexture.DefaultView),
        BindGroupEntry.TextureSampler(2, Sampler)
      ]
    ));

    string shaderDir = Path.Combine(AppContext.BaseDirectory, "Shaders");
    using var vs = Gpu.CreateShader(new(ShaderStage.Vertex, ShaderFormat.SpirV, File.ReadAllBytes(Path.Combine(shaderDir, "cube.vert.spv"))));
    using var fs = Gpu.CreateShader(new(ShaderStage.Fragment, ShaderFormat.SpirV, File.ReadAllBytes(Path.Combine(shaderDir, "cube.frag.spv"))));

    Pipeline = Gpu.CreateRenderPipeline(new()
    {
      VertexShader = vs,
      FragmentShader = fs,
      VertexBuffers =
      [
        new VertexBufferLayout(
          Stride: (uint)Marshal.SizeOf<Vertex>(),
          Attributes: [
            new VertexAttribute(0, VertexFormat.Float3, 0),
            new VertexAttribute(1, VertexFormat.Float3, 12),
            new VertexAttribute(2, VertexFormat.Float2, 24)
          ]
        )
      ],
      BindGroupLayouts = [BindGroupLayout],
      ColorFormats = [Swapchain.Format],
      DepthFormat = DepthTexture.Format,
      CullMode = CullMode.Back,
      DepthTest = true,
      DepthWrite = true,
    });

    // 6. Wire events & input
    Window.Resized += args => OnResized(args.Size);
    Keyboard = Window.GetFirstDevice<IKeyboard>();
    if (Keyboard is not null)
    {
      Keyboard.KeyDown += args =>
      {
        if (args.Key == Key.Space && CubeY <= 0.001f)
        {
          VelocityY = JumpVelocity;
          JumpSfx.Reset();
          JumpSfx.Play();
        }
        else if (args.Key == Key.Escape)
        {
          Window.Close();
        }
      };
    }

    Window.Show();
  }

  public void Run()
  {
    var clock = Stopwatch.StartNew();
    double lastTime = clock.Elapsed.TotalSeconds;

    while (Windowing.OpenCount > 0)
    {
      Windowing.PollEvents();
      Windowing.UpdateAllClients();
      if (!Window.IsOpen)
      {
        break;
      }

      double now = clock.Elapsed.TotalSeconds;
      float dt = (float)Math.Clamp(now - lastTime, 0.0, 0.05);
      lastTime = now;

      Update(dt);
      Render();
    }
  }

  private void Update(float dt)
  {
    if (Keyboard is not null)
    {
      if (Keyboard.IsKeyDown(Key.Left) || Keyboard.IsKeyDown(Key.A)) SpinSpeed -= 3.0f * dt;
      if (Keyboard.IsKeyDown(Key.Right) || Keyboard.IsKeyDown(Key.D)) SpinSpeed += 3.0f * dt;
    }

    Yaw += SpinSpeed * dt;
    Pitch = MathF.Sin(Yaw * 0.5f) * 0.35f;

    // Simple jump + gravity physics
    VelocityY += Gravity * dt;
    CubeY += VelocityY * dt;
    if (CubeY < 0f)
    {
      CubeY = 0f;
      VelocityY = 0f;
    }
  }

  private void Render()
  {
    using var frame = Swapchain.AcquireNextFrame();
    if (frame is null)
    {
      return;
    }

    float aspect = (float)Swapchain.Size.Width / Math.Max(1, Swapchain.Size.Height);
    Matrix4x4 model = Matrix4x4.CreateFromYawPitchRoll(Yaw, Pitch, 0f) * Matrix4x4.CreateTranslation(0f, CubeY - 0.3f, 0f);
    Matrix4x4 view = Matrix4x4.CreateLookAt(new Vector3(0f, 1.2f, 3.8f), new Vector3(0f, 0.4f, 0f), Vector3.UnitY);
    Matrix4x4 proj = Matrix4x4.CreatePerspectiveFieldOfView(MathF.PI / 3.0f, aspect, 0.1f, 100f);

    var uniforms = new Uniforms
    {
      Mvp = model * view * proj,
      Model = model,
    };
    Gpu.WriteBuffer(UniformBuffer, MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref uniforms, 1)));

    using var encoder = Gpu.CreateCommandEncoder();
    var colorAtt = new RenderPassColorAttachment(frame.TextureView, ClearColor: new ColorRGBA<float>(0.08f, 0.09f, 0.14f, 1.0f));
    var depthAtt = new RenderPassDepthAttachment(DepthTexture.DefaultView);

    using (var pass = encoder.BeginRenderPass(new(colorAtt, depthAtt)))
    {
      pass.SetPipeline(Pipeline);
      pass.SetBindGroup(0, BindGroup);
      pass.SetVertexBuffer(0, VertexBuffer);
      pass.SetIndexBuffer(IndexBuffer, IndexFormat.UInt16);
      pass.DrawIndexed((uint)CubeMesh.Indices.Length);
    }

    using var cmd = encoder.Finish();
    Gpu.Submit(cmd);
    frame.Present();
  }

  private void OnResized(PixelSize size)
  {
    if (size.Width <= 0 || size.Height <= 0)
    {
      return;
    }
    Swapchain.Resize(size);
    DepthTexture.Dispose();
    DepthTexture = CreateDepthTexture(Swapchain.Size);
  }

  private IGpuTexture CreateDepthTexture(PixelSize size)
    => Gpu.CreateTexture(new(size.Width, size.Height, TextureFormat.Depth32Float, TextureUsage.DepthStencil));

  private static Image GenerateCubeTexture(int width, int height)
  {
    var img = Image.Create(width, height, ImageChannels.RGBA, ImageChannelFormat.Byte);
    Span<byte> data = img.Data;
    int tile = width / 8;

    for (int y = 0; y < height; y++)
    {
      for (int x = 0; x < width; x++)
      {
        int i = (y * width + x) * 4;
        bool border = x < 8 || y < 8 || x >= width - 8 || y >= height - 8;
        bool check = ((x / tile) + (y / tile)) % 2 == 0;

        if (border)
        {
          data[i] = 240; data[i + 1] = 200; data[i + 2] = 60; data[i + 3] = 255;
        }
        else if (check)
        {
          data[i] = 65; data[i + 1] = 175; data[i + 2] = 245; data[i + 3] = 255;
        }
        else
        {
          data[i] = 30; data[i + 1] = 45; data[i + 2] = 85; data[i + 3] = 255;
        }
      }
    }
    return img;
  }

  private static MemoryStream GenerateJumpSfx(AudioFormat format)
  {
    int frames = format.FrameRate / 5; // 0.2s chirp
    var samples = new short[frames * format.Channels];
    double phase = 0.0;

    for (int f = 0; f < frames; f++)
    {
      double t = (double)f / frames;
      double freq = 260.0 + 520.0 * t; // rising pitch chirp
      double env = (1.0 - t) * (1.0 - t);
      phase += 2.0 * Math.PI * freq / format.FrameRate;
      short s = (short)(Math.Sin(phase) * env * 24000.0);

      for (int c = 0; c < format.Channels; c++)
      {
        samples[f * format.Channels + c] = s;
      }
    }

    return new MemoryStream(MemoryMarshal.AsBytes(samples.AsSpan()).ToArray());
  }

  public void Dispose()
  {
    Gpu.WaitIdle();
    Pipeline.Dispose();
    BindGroup.Dispose();
    BindGroupLayout.Dispose();
    Sampler.Dispose();
    CubeTexture.Dispose();
    UniformBuffer.Dispose();
    IndexBuffer.Dispose();
    VertexBuffer.Dispose();
    DepthTexture.Dispose();
    Swapchain.Dispose();
    Gpu.Dispose();

    Audio.Dispose();
    Mixer.Dispose();
    JumpSfxStream.Dispose();
    MusicStream.Dispose();
    Assets.Dispose();
    Window.Dispose();
    Windowing.Dispose();
  }
}

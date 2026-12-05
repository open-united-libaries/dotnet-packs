using System.Runtime.InteropServices;
using Silk.NET.Core;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;

namespace OpenUL.Graphics.Vulkan;

internal sealed unsafe class VulkanDevice : IGraphicsDevice
{
  internal readonly Vk Vk;
  internal readonly Instance Instance;
  internal readonly PhysicalDevice PhysicalDevice;
  internal readonly Device Device;
  internal readonly uint GraphicsQueueFamily;
  internal readonly Queue GraphicsQueue;
  internal readonly CommandPool CommandPool;
  internal readonly DescriptorPool DescriptorPool;
  internal readonly bool SupportsAnisotropy;
  internal readonly float MaxSamplerAnisotropy;

  internal VulkanSwapchain? ActiveSwapchain;
  private readonly List<CommandBuffer> PendingFreeCmds = [];
  private bool Disposed;

  public VulkanDevice(GraphicsDeviceOptions options)
  {
    Vk = Vk.GetApi();

    // 1. Instance with platform surface extensions
    var extensions = new List<string> { KhrSurface.ExtensionName };
    if (OperatingSystem.IsLinux())
    {
      extensions.Add(KhrXlibSurface.ExtensionName);
      extensions.Add(KhrWaylandSurface.ExtensionName);
    }
    else if (OperatingSystem.IsWindows())
    {
      extensions.Add(KhrWin32Surface.ExtensionName);
    }

    // Filter to extensions actually supported by the installed Vulkan loader
    uint availExtCount = 0;
    Vk.EnumerateInstanceExtensionProperties((byte*)null, &availExtCount, null);
    var availExts = new ExtensionProperties[availExtCount];
    fixed (ExtensionProperties* pAvail = availExts)
    {
      Vk.EnumerateInstanceExtensionProperties((byte*)null, &availExtCount, pAvail);
    }
    var availSet = new HashSet<string>(StringComparer.Ordinal);
    for (int i = 0; i < availExts.Length; i++)
    {
      fixed (byte* pName = availExts[i].ExtensionName)
      {
        availSet.Add(Marshal.PtrToStringUTF8((nint)pName) ?? string.Empty);
      }
    }
    extensions.RemoveAll(e => !availSet.Contains(e));

    var layers = new List<string>();
    if (options.EnableValidation)
    {
      uint layerCount = 0;
      Vk.EnumerateInstanceLayerProperties(&layerCount, null);
      var availLayers = new LayerProperties[layerCount];
      fixed (LayerProperties* pLayers = availLayers)
      {
        Vk.EnumerateInstanceLayerProperties(&layerCount, pLayers);
      }
      for (int i = 0; i < availLayers.Length; i++)
      {
        fixed (byte* pName = availLayers[i].LayerName)
        {
          if (Marshal.PtrToStringUTF8((nint)pName) == "VK_LAYER_KHRONOS_validation")
          {
            layers.Add("VK_LAYER_KHRONOS_validation");
            break;
          }
        }
      }
    }

    byte* appName = (byte*)Marshal.StringToCoTaskMemUTF8(options.ApplicationName);
    byte* engineName = (byte*)Marshal.StringToCoTaskMemUTF8("OpenUL");
    byte** extPtrs = (byte**)Marshal.AllocCoTaskMem(extensions.Count * sizeof(nint));
    byte** layerPtrs = (byte**)Marshal.AllocCoTaskMem(layers.Count * sizeof(nint));

    try
    {
      for (int i = 0; i < extensions.Count; i++) extPtrs[i] = (byte*)Marshal.StringToCoTaskMemUTF8(extensions[i]);
      for (int i = 0; i < layers.Count; i++) layerPtrs[i] = (byte*)Marshal.StringToCoTaskMemUTF8(layers[i]);

      var appInfo = new ApplicationInfo
      {
        SType = StructureType.ApplicationInfo,
        PApplicationName = appName,
        ApplicationVersion = new Version32(1, 0, 0),
        PEngineName = engineName,
        EngineVersion = new Version32(1, 0, 0),
        ApiVersion = Vk.Version13,
      };

      var instanceInfo = new InstanceCreateInfo
      {
        SType = StructureType.InstanceCreateInfo,
        PApplicationInfo = &appInfo,
        EnabledExtensionCount = (uint)extensions.Count,
        PpEnabledExtensionNames = extPtrs,
        EnabledLayerCount = (uint)layers.Count,
        PpEnabledLayerNames = layerPtrs,
      };

      VulkanHelpers.Check(Vk.CreateInstance(&instanceInfo, null, out Instance), nameof(Vk.CreateInstance));
    }
    finally
    {
      for (int i = 0; i < extensions.Count; i++) Marshal.FreeCoTaskMem((nint)extPtrs[i]);
      for (int i = 0; i < layers.Count; i++) Marshal.FreeCoTaskMem((nint)layerPtrs[i]);
      Marshal.FreeCoTaskMem((nint)extPtrs);
      Marshal.FreeCoTaskMem((nint)layerPtrs);
      Marshal.FreeCoTaskMem((nint)appName);
      Marshal.FreeCoTaskMem((nint)engineName);
    }

    // 2. Pick physical device (prefer discrete GPU, fall back to integrated/software)
    uint gpuCount = 0;
    VulkanHelpers.Check(Vk.EnumeratePhysicalDevices(Instance, &gpuCount, null), nameof(Vk.EnumeratePhysicalDevices));
    if (gpuCount == 0)
    {
      throw new NotSupportedException("No Vulkan-compatible GPU found.");
    }

    var gpus = new PhysicalDevice[gpuCount];
    fixed (PhysicalDevice* pGpus = gpus)
    {
      VulkanHelpers.Check(Vk.EnumeratePhysicalDevices(Instance, &gpuCount, pGpus), nameof(Vk.EnumeratePhysicalDevices));
    }

    PhysicalDevice bestGpu = gpus[0];
    int bestScore = -1;
    uint bestQueueFamily = 0;
    string bestName = "Vulkan GPU";

    for (int i = 0; i < gpus.Length; i++)
    {
      Vk.GetPhysicalDeviceProperties(gpus[i], out PhysicalDeviceProperties props);
      uint qCount = 0;
      Vk.GetPhysicalDeviceQueueFamilyProperties(gpus[i], &qCount, null);
      var qProps = new QueueFamilyProperties[qCount];
      fixed (QueueFamilyProperties* pQ = qProps)
      {
        Vk.GetPhysicalDeviceQueueFamilyProperties(gpus[i], &qCount, pQ);
      }

      int gfxFamily = -1;
      for (int q = 0; q < qProps.Length; q++)
      {
        if ((qProps[q].QueueFlags & QueueFlags.GraphicsBit) != 0)
        {
          gfxFamily = q;
          break;
        }
      }
      if (gfxFamily < 0) continue;

      int score = props.DeviceType switch
      {
        PhysicalDeviceType.DiscreteGpu => 1000,
        PhysicalDeviceType.IntegratedGpu => 500,
        PhysicalDeviceType.VirtualGpu => 200,
        PhysicalDeviceType.Cpu => 100,
        _ => 50,
      };

      if (score > bestScore)
      {
        bestScore = score;
        bestGpu = gpus[i];
        bestQueueFamily = (uint)gfxFamily;
        bestName = Marshal.PtrToStringUTF8((nint)props.DeviceName) ?? "Vulkan GPU";
      }
    }

    PhysicalDevice = bestGpu;
    GraphicsQueueFamily = bestQueueFamily;
    AdapterName = bestName;

    Vk.GetPhysicalDeviceFeatures(PhysicalDevice, out PhysicalDeviceFeatures supportedFeatures);
    Vk.GetPhysicalDeviceProperties(PhysicalDevice, out PhysicalDeviceProperties chosenProps);
    SupportsAnisotropy = supportedFeatures.SamplerAnisotropy;
    MaxSamplerAnisotropy = chosenProps.Limits.MaxSamplerAnisotropy;

    var enabledFeatures = new PhysicalDeviceFeatures
    {
      SamplerAnisotropy = SupportsAnisotropy,
    };

    // 3. Logical device with Vulkan 1.3 Dynamic Rendering + Swapchain
    float queuePriority = 1.0f;
    var queueInfo = new DeviceQueueCreateInfo
    {
      SType = StructureType.DeviceQueueCreateInfo,
      QueueFamilyIndex = GraphicsQueueFamily,
      QueueCount = 1,
      PQueuePriorities = &queuePriority,
    };

    var vk13Features = new PhysicalDeviceVulkan13Features
    {
      SType = StructureType.PhysicalDeviceVulkan13Features,
      DynamicRendering = true,
    };

    byte* swapchainExt = (byte*)Marshal.StringToCoTaskMemUTF8(KhrSwapchain.ExtensionName);
    try
    {
      var devInfo = new DeviceCreateInfo
      {
        SType = StructureType.DeviceCreateInfo,
        PNext = &vk13Features,
        QueueCreateInfoCount = 1,
        PQueueCreateInfos = &queueInfo,
        PEnabledFeatures = &enabledFeatures,
        EnabledExtensionCount = 1,
        PpEnabledExtensionNames = &swapchainExt,
      };

      VulkanHelpers.Check(Vk.CreateDevice(PhysicalDevice, &devInfo, null, out Device), nameof(Vk.CreateDevice));
    }
    finally
    {
      Marshal.FreeCoTaskMem((nint)swapchainExt);
    }

    Vk.GetDeviceQueue(Device, GraphicsQueueFamily, 0, out GraphicsQueue);

    // 4. Command pool
    var poolInfo = new CommandPoolCreateInfo
    {
      SType = StructureType.CommandPoolCreateInfo,
      Flags = CommandPoolCreateFlags.ResetCommandBufferBit,
      QueueFamilyIndex = GraphicsQueueFamily,
    };
    VulkanHelpers.Check(Vk.CreateCommandPool(Device, &poolInfo, null, out CommandPool), nameof(Vk.CreateCommandPool));

    // 5. Shared descriptor pool
    DescriptorPoolSize* poolSizes = stackalloc DescriptorPoolSize[4];
    poolSizes[0] = new DescriptorPoolSize(DescriptorType.UniformBuffer, 256);
    poolSizes[1] = new DescriptorPoolSize(DescriptorType.StorageBuffer, 256);
    poolSizes[2] = new DescriptorPoolSize(DescriptorType.SampledImage, 256);
    poolSizes[3] = new DescriptorPoolSize(DescriptorType.Sampler, 256);

    var descPoolInfo = new DescriptorPoolCreateInfo
    {
      SType = StructureType.DescriptorPoolCreateInfo,
      Flags = DescriptorPoolCreateFlags.FreeDescriptorSetBit,
      MaxSets = 512,
      PoolSizeCount = 4,
      PPoolSizes = poolSizes,
    };
    VulkanHelpers.Check(Vk.CreateDescriptorPool(Device, &descPoolInfo, null, out DescriptorPool), nameof(Vk.CreateDescriptorPool));
  }

  public string AdapterName { get; }

  public ISwapchain CreateSwapchain(SwapchainDesc desc) => new VulkanSwapchain(this, desc);
  public IGpuBuffer CreateBuffer(BufferDesc desc) => new VulkanBuffer(this, desc);
  public IGpuTexture CreateTexture(TextureDesc desc) => new VulkanTexture(this, desc);
  public IGpuSampler CreateSampler(SamplerDesc desc) => new VulkanSampler(this, desc);
  public IShaderModule CreateShader(ShaderCode code) => new VulkanShaderModule(this, code);
  public IBindGroupLayout CreateBindGroupLayout(BindGroupLayoutEntry[] entries) => new VulkanBindGroupLayout(this, entries);
  public IRenderPipeline CreateRenderPipeline(RenderPipelineDesc desc) => new VulkanRenderPipeline(this, desc);
  public ICommandBuffer CreateCommandBuffer() => new VulkanCommandBuffer(this);

  internal void DeferFreeCommandBuffer(CommandBuffer cmd)
  {
    PendingFreeCmds.Add(cmd);
  }

  internal void FlushPendingCommandBuffers()
  {
    if (PendingFreeCmds.Count == 0) return;
    for (int i = 0; i < PendingFreeCmds.Count; i++)
    {
      CommandBuffer cmd = PendingFreeCmds[i];
      Vk.FreeCommandBuffers(Device, CommandPool, 1, &cmd);
    }
    PendingFreeCmds.Clear();
  }

  public void WaitIdle()
  {
    if (!Disposed)
    {
      Vk.DeviceWaitIdle(Device);
      FlushPendingCommandBuffers();
    }
  }

  public void Dispose()
  {
    if (Disposed) return;
    Disposed = true;

    Vk.DeviceWaitIdle(Device);
    FlushPendingCommandBuffers();
    Vk.DestroyDescriptorPool(Device, DescriptorPool, null);
    Vk.DestroyCommandPool(Device, CommandPool, null);
    Vk.DestroyDevice(Device, null);
    Vk.DestroyInstance(Instance, null);
    Vk.Dispose();
  }
}

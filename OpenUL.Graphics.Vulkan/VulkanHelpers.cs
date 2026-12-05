using Silk.NET.Vulkan;

namespace OpenUL.Graphics.Vulkan;

internal static unsafe class VulkanHelpers
{
  public static void Check(Result result, string operation)
  {
    if (result != Result.Success)
    {
      throw new Exception($"Vulkan {operation} failed with {result}");
    }
  }

  public static Format ToVkFormat(TextureFormat format) => format switch
  {
    TextureFormat.RGBA_8Unorm => Format.R8G8B8A8Unorm,
    TextureFormat.RGBA_8UnormSrgb => Format.R8G8B8A8Srgb,
    TextureFormat.BGRA_8Unorm => Format.B8G8R8A8Unorm,
    TextureFormat.BGRA_8UnormSrgb => Format.B8G8R8A8Srgb,
    TextureFormat.Depth24PlusStencil8 => Format.D24UnormS8Uint,
    TextureFormat.Depth32Float => Format.D32Sfloat,
    _ => throw new NotSupportedException($"Unsupported TextureFormat: {format}"),
  };

  public static TextureFormat FromVkFormat(Format format) => format switch
  {
    Format.R8G8B8A8Unorm => TextureFormat.RGBA_8Unorm,
    Format.R8G8B8A8Srgb => TextureFormat.RGBA_8UnormSrgb,
    Format.B8G8R8A8Unorm => TextureFormat.BGRA_8Unorm,
    Format.B8G8R8A8Srgb => TextureFormat.BGRA_8UnormSrgb,
    Format.D24UnormS8Uint => TextureFormat.Depth24PlusStencil8,
    Format.D32Sfloat => TextureFormat.Depth32Float,
    _ => TextureFormat.BGRA_8UnormSrgb,
  };

  public static bool IsDepthFormat(TextureFormat format)
    => format is TextureFormat.Depth24PlusStencil8 or TextureFormat.Depth32Float;

  public static Format ToVkFormat(VertexFormat format) => format switch
  {
    VertexFormat.Float => Format.R32Sfloat,
    VertexFormat.Float2 => Format.R32G32Sfloat,
    VertexFormat.Float3 => Format.R32G32B32Sfloat,
    VertexFormat.Float4 => Format.R32G32B32A32Sfloat,
    VertexFormat.Int => Format.R32Sint,
    VertexFormat.Int2 => Format.R32G32Sint,
    VertexFormat.Int3 => Format.R32G32B32Sint,
    VertexFormat.Int4 => Format.R32G32B32A32Sint,
    VertexFormat.UInt => Format.R32Uint,
    VertexFormat.UByte4Norm => Format.R8G8B8A8Unorm,
    _ => throw new NotSupportedException($"Unsupported VertexFormat: {format}"),
  };

  public static BufferUsageFlags ToVkBufferUsage(BufferUsage usage)
  {
    BufferUsageFlags flags = 0;
    if ((usage & BufferUsage.Vertex) != 0) flags |= BufferUsageFlags.VertexBufferBit;
    if ((usage & BufferUsage.Index) != 0) flags |= BufferUsageFlags.IndexBufferBit;
    if ((usage & BufferUsage.Uniform) != 0) flags |= BufferUsageFlags.UniformBufferBit;
    if ((usage & BufferUsage.Storage) != 0) flags |= BufferUsageFlags.StorageBufferBit;
    if ((usage & BufferUsage.CopySrc) != 0) flags |= BufferUsageFlags.TransferSrcBit;
    if ((usage & BufferUsage.CopyDst) != 0) flags |= BufferUsageFlags.TransferDstBit;
    return flags;
  }

  public static ImageUsageFlags ToVkImageUsage(TextureUsage usage)
  {
    ImageUsageFlags flags = 0;
    if ((usage & TextureUsage.Sampled) != 0) flags |= ImageUsageFlags.SampledBit;
    if ((usage & TextureUsage.RenderTarget) != 0) flags |= ImageUsageFlags.ColorAttachmentBit;
    if ((usage & TextureUsage.DepthStencil) != 0) flags |= ImageUsageFlags.DepthStencilAttachmentBit;
    if ((usage & TextureUsage.CopySrc) != 0) flags |= ImageUsageFlags.TransferSrcBit;
    if ((usage & TextureUsage.CopyDst) != 0) flags |= ImageUsageFlags.TransferDstBit;
    return flags;
  }

  public static ShaderStageFlags ToVkShaderStage(ShaderStage stage)
  {
    ShaderStageFlags flags = 0;
    if ((stage & ShaderStage.Vertex) != 0) flags |= ShaderStageFlags.VertexBit;
    if ((stage & ShaderStage.Fragment) != 0) flags |= ShaderStageFlags.FragmentBit;
    if ((stage & ShaderStage.Compute) != 0) flags |= ShaderStageFlags.ComputeBit;
    return flags;
  }

  public static DescriptorType ToVkDescriptorType(BindingType type) => type switch
  {
    BindingType.UniformBuffer => DescriptorType.UniformBuffer,
    BindingType.StorageBuffer => DescriptorType.StorageBuffer,
    BindingType.SampledTexture => DescriptorType.SampledImage,
    BindingType.Sampler => DescriptorType.Sampler,
    _ => throw new NotSupportedException($"Unsupported BindingType: {type}"),
  };

  public static Silk.NET.Vulkan.PrimitiveTopology ToVkTopology(PrimitiveTopology topology) => topology switch
  {
    PrimitiveTopology.TriangleList => Silk.NET.Vulkan.PrimitiveTopology.TriangleList,
    PrimitiveTopology.TriangleStrip => Silk.NET.Vulkan.PrimitiveTopology.TriangleStrip,
    PrimitiveTopology.LineList => Silk.NET.Vulkan.PrimitiveTopology.LineList,
    PrimitiveTopology.PointList => Silk.NET.Vulkan.PrimitiveTopology.PointList,
    _ => throw new NotSupportedException($"Unsupported PrimitiveTopology: {topology}"),
  };

  public static CullModeFlags ToVkCullMode(CullMode cullMode) => cullMode switch
  {
    CullMode.None => CullModeFlags.None,
    CullMode.Front => CullModeFlags.FrontBit,
    CullMode.Back => CullModeFlags.BackBit,
    _ => throw new NotSupportedException($"Unsupported CullMode: {cullMode}"),
  };

  public static Filter ToVkFilter(FilterMode filter) => filter switch
  {
    FilterMode.Nearest => Filter.Nearest,
    FilterMode.Linear => Filter.Linear,
    _ => Filter.Linear,
  };

  public static SamplerMipmapMode ToVkMipmapMode(FilterMode filter) => filter switch
  {
    FilterMode.Nearest => SamplerMipmapMode.Nearest,
    FilterMode.Linear => SamplerMipmapMode.Linear,
    _ => SamplerMipmapMode.Linear,
  };

  public static Silk.NET.Vulkan.CompareOp ToVkCompareOp(CompareOp op) => op switch
  {
    CompareOp.Never => Silk.NET.Vulkan.CompareOp.Never,
    CompareOp.Less => Silk.NET.Vulkan.CompareOp.Less,
    CompareOp.Equal => Silk.NET.Vulkan.CompareOp.Equal,
    CompareOp.LessOrEqual => Silk.NET.Vulkan.CompareOp.LessOrEqual,
    CompareOp.Greater => Silk.NET.Vulkan.CompareOp.Greater,
    CompareOp.NotEqual => Silk.NET.Vulkan.CompareOp.NotEqual,
    CompareOp.GreaterOrEqual => Silk.NET.Vulkan.CompareOp.GreaterOrEqual,
    CompareOp.Always => Silk.NET.Vulkan.CompareOp.Always,
    _ => Silk.NET.Vulkan.CompareOp.Less,
  };

  public static SamplerAddressMode ToVkAddressMode(AddressMode mode) => mode switch
  {
    AddressMode.Repeat => SamplerAddressMode.Repeat,
    AddressMode.MirroredRepeat => SamplerAddressMode.MirroredRepeat,
    AddressMode.ClampToEdge => SamplerAddressMode.ClampToEdge,
    _ => SamplerAddressMode.Repeat,
  };

  public static AttachmentLoadOp ToVkLoadOp(LoadOp op) => op switch
  {
    LoadOp.Load => AttachmentLoadOp.Load,
    LoadOp.Clear => AttachmentLoadOp.Clear,
    LoadOp.DontCare => AttachmentLoadOp.DontCare,
    _ => AttachmentLoadOp.Clear,
  };

  public static AttachmentStoreOp ToVkStoreOp(StoreOp op) => op switch
  {
    StoreOp.Store => AttachmentStoreOp.Store,
    StoreOp.DontCare => AttachmentStoreOp.DontCare,
    _ => AttachmentStoreOp.Store,
  };

  public static uint FindMemoryType(Vk vk, PhysicalDevice physicalDevice, uint typeFilter, MemoryPropertyFlags properties)
  {
    vk.GetPhysicalDeviceMemoryProperties(physicalDevice, out PhysicalDeviceMemoryProperties memProps);
    for (uint i = 0; i < memProps.MemoryTypeCount; i++)
    {
      if ((typeFilter & (1u << (int)i)) != 0 && (memProps.MemoryTypes[(int)i].PropertyFlags & properties) == properties)
      {
        return i;
      }
    }
    throw new Exception($"Failed to find suitable Vulkan memory type for {properties}.");
  }

  public static void TransitionImageLayout(
    Vk vk,
    CommandBuffer cmd,
    Image image,
    ImageAspectFlags aspect,
    ImageLayout oldLayout,
    ImageLayout newLayout,
    uint baseMipLevel = 0,
    uint levelCount = 1)
  {
    AccessFlags srcAccess;
    AccessFlags dstAccess;
    PipelineStageFlags srcStage;
    PipelineStageFlags dstStage;

    if (oldLayout == ImageLayout.Undefined && newLayout == ImageLayout.ColorAttachmentOptimal)
    {
      srcAccess = 0;
      dstAccess = AccessFlags.ColorAttachmentWriteBit;
      srcStage = PipelineStageFlags.TopOfPipeBit;
      dstStage = PipelineStageFlags.ColorAttachmentOutputBit;
    }
    else if (oldLayout == ImageLayout.ColorAttachmentOptimal && newLayout == ImageLayout.PresentSrcKhr)
    {
      srcAccess = AccessFlags.ColorAttachmentWriteBit;
      dstAccess = 0;
      srcStage = PipelineStageFlags.ColorAttachmentOutputBit;
      dstStage = PipelineStageFlags.BottomOfPipeBit;
    }
    else if (oldLayout == ImageLayout.ColorAttachmentOptimal && newLayout == ImageLayout.ShaderReadOnlyOptimal)
    {
      srcAccess = AccessFlags.ColorAttachmentWriteBit;
      dstAccess = AccessFlags.ShaderReadBit;
      srcStage = PipelineStageFlags.ColorAttachmentOutputBit;
      dstStage = PipelineStageFlags.FragmentShaderBit;
    }
    else if (oldLayout == ImageLayout.Undefined && newLayout == ImageLayout.TransferDstOptimal)
    {
      srcAccess = 0;
      dstAccess = AccessFlags.TransferWriteBit;
      srcStage = PipelineStageFlags.TopOfPipeBit;
      dstStage = PipelineStageFlags.TransferBit;
    }
    else if (oldLayout == ImageLayout.TransferDstOptimal && newLayout == ImageLayout.ShaderReadOnlyOptimal)
    {
      srcAccess = AccessFlags.TransferWriteBit;
      dstAccess = AccessFlags.ShaderReadBit;
      srcStage = PipelineStageFlags.TransferBit;
      dstStage = PipelineStageFlags.FragmentShaderBit;
    }
    else if (oldLayout == ImageLayout.TransferDstOptimal && newLayout == ImageLayout.TransferSrcOptimal)
    {
      srcAccess = AccessFlags.TransferWriteBit;
      dstAccess = AccessFlags.TransferReadBit;
      srcStage = PipelineStageFlags.TransferBit;
      dstStage = PipelineStageFlags.TransferBit;
    }
    else if (oldLayout == ImageLayout.TransferSrcOptimal && newLayout == ImageLayout.ShaderReadOnlyOptimal)
    {
      srcAccess = AccessFlags.TransferReadBit;
      dstAccess = AccessFlags.ShaderReadBit;
      srcStage = PipelineStageFlags.TransferBit;
      dstStage = PipelineStageFlags.FragmentShaderBit;
    }
    else if (oldLayout == ImageLayout.Undefined && newLayout == ImageLayout.DepthStencilAttachmentOptimal)
    {
      srcAccess = 0;
      dstAccess = AccessFlags.DepthStencilAttachmentReadBit | AccessFlags.DepthStencilAttachmentWriteBit;
      srcStage = PipelineStageFlags.TopOfPipeBit;
      dstStage = PipelineStageFlags.EarlyFragmentTestsBit;
    }
    else if (oldLayout == ImageLayout.DepthStencilAttachmentOptimal && newLayout == ImageLayout.DepthStencilReadOnlyOptimal)
    {
      srcAccess = AccessFlags.DepthStencilAttachmentWriteBit;
      dstAccess = AccessFlags.ShaderReadBit;
      srcStage = PipelineStageFlags.LateFragmentTestsBit;
      dstStage = PipelineStageFlags.FragmentShaderBit;
    }
    else
    {
      srcAccess = AccessFlags.MemoryWriteBit;
      dstAccess = AccessFlags.MemoryReadBit | AccessFlags.MemoryWriteBit;
      srcStage = PipelineStageFlags.AllCommandsBit;
      dstStage = PipelineStageFlags.AllCommandsBit;
    }

    var barrier = new ImageMemoryBarrier
    {
      SType = StructureType.ImageMemoryBarrier,
      OldLayout = oldLayout,
      NewLayout = newLayout,
      SrcQueueFamilyIndex = Vk.QueueFamilyIgnored,
      DstQueueFamilyIndex = Vk.QueueFamilyIgnored,
      Image = image,
      SubresourceRange = new ImageSubresourceRange
      {
        AspectMask = aspect,
        BaseMipLevel = baseMipLevel,
        LevelCount = levelCount,
        BaseArrayLayer = 0,
        LayerCount = 1,
      },
      SrcAccessMask = srcAccess,
      DstAccessMask = dstAccess,
    };

    vk.CmdPipelineBarrier(cmd, srcStage, dstStage, 0, 0, null, 0, null, 1, &barrier);
  }
}

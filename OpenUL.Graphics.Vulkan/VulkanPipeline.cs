using System.Runtime.InteropServices;
using Silk.NET.Vulkan;

namespace OpenUL.Graphics.Vulkan;

internal sealed unsafe class VulkanRenderPipeline : IRenderPipeline
{
  private readonly VulkanDevice Device;
  private bool Disposed;

  internal readonly PipelineLayout Layout;
  internal readonly Pipeline Handle;

  public VulkanRenderPipeline(VulkanDevice device, RenderPipelineDesc desc)
  {
    Device = device;

    var vertShader = (VulkanShaderModule)desc.VertexShader;
    var fragShader = (VulkanShaderModule)desc.FragmentShader;

    byte* vertEntry = (byte*)Marshal.StringToCoTaskMemUTF8(vertShader.EntryPoint);
    byte* fragEntry = (byte*)Marshal.StringToCoTaskMemUTF8(fragShader.EntryPoint);

    try
    {
      // Pipeline layout (from BindGroupLayouts)
      IBindGroupLayout[]? descLayouts = desc.BindGroupLayouts;
      int layoutCount = descLayouts?.Length ?? 0;
      Span<DescriptorSetLayout> setLayouts = stackalloc DescriptorSetLayout[layoutCount];
      for (int i = 0; i < layoutCount; i++)
      {
        setLayouts[i] = ((VulkanBindGroupLayout)descLayouts![i]).Handle;
      }

      fixed (DescriptorSetLayout* pSetLayouts = setLayouts)
      {
        var layoutInfo = new PipelineLayoutCreateInfo
        {
          SType = StructureType.PipelineLayoutCreateInfo,
          SetLayoutCount = (uint)layoutCount,
          PSetLayouts = layoutCount > 0 ? pSetLayouts : null,
        };
        VulkanHelpers.Check(device.Vk.CreatePipelineLayout(device.Device, &layoutInfo, null, out Layout), nameof(Vk.CreatePipelineLayout));
      }

      // Shader stages
      PipelineShaderStageCreateInfo* stages = stackalloc PipelineShaderStageCreateInfo[2];
      stages[0] = new PipelineShaderStageCreateInfo
      {
        SType = StructureType.PipelineShaderStageCreateInfo,
        Stage = ShaderStageFlags.VertexBit,
        Module = vertShader.Handle,
        PName = vertEntry,
      };
      stages[1] = new PipelineShaderStageCreateInfo
      {
        SType = StructureType.PipelineShaderStageCreateInfo,
        Stage = ShaderStageFlags.FragmentBit,
        Module = fragShader.Handle,
        PName = fragEntry,
      };

      // Vertex input
      VertexBufferLayout[]? descVertexBuffers = desc.VertexBuffers;
      int vbCount = descVertexBuffers?.Length ?? 0;
      int totalAttributes = 0;
      for (int i = 0; i < vbCount; i++)
      {
        totalAttributes += descVertexBuffers![i].Attributes.Length;
      }

      Span<VertexInputBindingDescription> bindings = stackalloc VertexInputBindingDescription[vbCount];
      Span<VertexInputAttributeDescription> attributes = stackalloc VertexInputAttributeDescription[totalAttributes];
      int attrIdx = 0;
      for (int i = 0; i < vbCount; i++)
      {
        VertexBufferLayout vb = descVertexBuffers![i];
        bindings[i] = new VertexInputBindingDescription
        {
          Binding = (uint)i,
          Stride = vb.Stride,
          InputRate = VertexInputRate.Vertex,
        };
        for (int j = 0; j < vb.Attributes.Length; j++)
        {
          VertexAttribute attr = vb.Attributes[j];
          attributes[attrIdx++] = new VertexInputAttributeDescription
          {
            Binding = (uint)i,
            Location = attr.Location,
            Format = VulkanHelpers.ToVkFormat(attr.Format),
            Offset = attr.Offset,
          };
        }
      }

      // Color formats for Vulkan 1.3 dynamic rendering
      TextureFormat[]? descColorFormats = desc.ColorFormats;
      int colorCount = descColorFormats?.Length ?? 0;
      Span<Format> colorFormats = stackalloc Format[colorCount];
      Span<PipelineColorBlendAttachmentState> blendAttachments = stackalloc PipelineColorBlendAttachmentState[colorCount];
      for (int i = 0; i < colorCount; i++)
      {
        colorFormats[i] = VulkanHelpers.ToVkFormat(descColorFormats![i]);
        blendAttachments[i] = new PipelineColorBlendAttachmentState
        {
          ColorWriteMask = ColorComponentFlags.RBit | ColorComponentFlags.GBit | ColorComponentFlags.BBit | ColorComponentFlags.ABit,
          BlendEnable = desc.AlphaBlend,
          SrcColorBlendFactor = BlendFactor.SrcAlpha,
          DstColorBlendFactor = BlendFactor.OneMinusSrcAlpha,
          ColorBlendOp = BlendOp.Add,
          SrcAlphaBlendFactor = BlendFactor.One,
          DstAlphaBlendFactor = BlendFactor.OneMinusSrcAlpha,
          AlphaBlendOp = BlendOp.Add,
        };
      }

      DynamicState* dynamicStates = stackalloc DynamicState[2];
      dynamicStates[0] = DynamicState.Viewport;
      dynamicStates[1] = DynamicState.Scissor;

      fixed (VertexInputBindingDescription* pBindings = bindings)
      fixed (VertexInputAttributeDescription* pAttributes = attributes)
      fixed (Format* pColorFormats = colorFormats)
      fixed (PipelineColorBlendAttachmentState* pBlendAttachments = blendAttachments)
      {
        var vertexInput = new PipelineVertexInputStateCreateInfo
        {
          SType = StructureType.PipelineVertexInputStateCreateInfo,
          VertexBindingDescriptionCount = (uint)vbCount,
          PVertexBindingDescriptions = vbCount > 0 ? pBindings : null,
          VertexAttributeDescriptionCount = (uint)totalAttributes,
          PVertexAttributeDescriptions = totalAttributes > 0 ? pAttributes : null,
        };

        var inputAssembly = new PipelineInputAssemblyStateCreateInfo
        {
          SType = StructureType.PipelineInputAssemblyStateCreateInfo,
          Topology = VulkanHelpers.ToVkTopology(desc.Topology),
          PrimitiveRestartEnable = false,
        };

        var viewportState = new PipelineViewportStateCreateInfo
        {
          SType = StructureType.PipelineViewportStateCreateInfo,
          ViewportCount = 1,
          ScissorCount = 1,
        };

        var rasterizer = new PipelineRasterizationStateCreateInfo
        {
          SType = StructureType.PipelineRasterizationStateCreateInfo,
          PolygonMode = PolygonMode.Fill,
          LineWidth = 1.0f,
          CullMode = VulkanHelpers.ToVkCullMode(desc.CullMode),
          FrontFace = FrontFace.CounterClockwise,
        };

        var multisampling = new PipelineMultisampleStateCreateInfo
        {
          SType = StructureType.PipelineMultisampleStateCreateInfo,
          RasterizationSamples = SampleCountFlags.Count1Bit,
        };

        var depthStencil = new PipelineDepthStencilStateCreateInfo
        {
          SType = StructureType.PipelineDepthStencilStateCreateInfo,
          DepthTestEnable = desc.DepthTest,
          DepthWriteEnable = desc.DepthWrite,
          DepthCompareOp = VulkanHelpers.ToVkCompareOp(desc.DepthCompare),
        };

        var colorBlending = new PipelineColorBlendStateCreateInfo
        {
          SType = StructureType.PipelineColorBlendStateCreateInfo,
          AttachmentCount = (uint)colorCount,
          PAttachments = colorCount > 0 ? pBlendAttachments : null,
        };

        var dynamicState = new PipelineDynamicStateCreateInfo
        {
          SType = StructureType.PipelineDynamicStateCreateInfo,
          DynamicStateCount = 2,
          PDynamicStates = dynamicStates,
        };

        var renderingInfo = new PipelineRenderingCreateInfo
        {
          SType = StructureType.PipelineRenderingCreateInfo,
          ColorAttachmentCount = (uint)colorCount,
          PColorAttachmentFormats = colorCount > 0 ? pColorFormats : null,
          DepthAttachmentFormat = desc.DepthFormat.HasValue
            ? VulkanHelpers.ToVkFormat(desc.DepthFormat.Value)
            : Format.Undefined,
        };

        var pipelineInfo = new GraphicsPipelineCreateInfo
        {
          SType = StructureType.GraphicsPipelineCreateInfo,
          PNext = &renderingInfo,
          StageCount = 2,
          PStages = stages,
          PVertexInputState = &vertexInput,
          PInputAssemblyState = &inputAssembly,
          PViewportState = &viewportState,
          PRasterizationState = &rasterizer,
          PMultisampleState = &multisampling,
          PDepthStencilState = &depthStencil,
          PColorBlendState = &colorBlending,
          PDynamicState = &dynamicState,
          Layout = Layout,
        };

        VulkanHelpers.Check(
          device.Vk.CreateGraphicsPipelines(device.Device, default, 1, &pipelineInfo, null, out Handle),
          nameof(Vk.CreateGraphicsPipelines));
      }
    }
    finally
    {
      Marshal.FreeCoTaskMem((nint)vertEntry);
      Marshal.FreeCoTaskMem((nint)fragEntry);
    }
  }

  public void Dispose()
  {
    if (Disposed) return;
    Disposed = true;
    Device.Vk.DestroyPipeline(Device.Device, Handle, null);
    Device.Vk.DestroyPipelineLayout(Device.Device, Layout, null);
  }
}

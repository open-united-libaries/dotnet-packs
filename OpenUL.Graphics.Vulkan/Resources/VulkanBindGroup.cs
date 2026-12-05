using Silk.NET.Vulkan;

namespace OpenUL.Graphics.Vulkan;

internal sealed unsafe class VulkanBindGroup : IBindGroup
{
  private readonly VulkanDevice Device;
  private bool Disposed;

  internal readonly DescriptorSet Handle;

  public VulkanBindGroup(VulkanDevice device, VulkanBindGroupLayout layout, BindGroupEntry[] entries)
  {
    Device = device;
    DescriptorSetLayout setLayout = layout.Handle;

    var allocInfo = new DescriptorSetAllocateInfo
    {
      SType = StructureType.DescriptorSetAllocateInfo,
      DescriptorPool = device.DescriptorPool,
      DescriptorSetCount = 1,
      PSetLayouts = &setLayout,
    };

    VulkanHelpers.Check(device.Vk.AllocateDescriptorSets(device.Device, &allocInfo, out Handle), nameof(Vk.AllocateDescriptorSets));

    int count = entries.Length;
    Span<WriteDescriptorSet> writes = stackalloc WriteDescriptorSet[count];
    Span<DescriptorBufferInfo> bufferInfos = stackalloc DescriptorBufferInfo[count];
    Span<DescriptorImageInfo> imageInfos = stackalloc DescriptorImageInfo[count];

    fixed (DescriptorBufferInfo* pBufInfos = bufferInfos)
    fixed (DescriptorImageInfo* pImgInfos = imageInfos)
    {
      for (int i = 0; i < count; i++)
      {
        BindGroupEntry entry = entries[i];
        BindingType bindingType = BindingType.UniformBuffer;
        for (int j = 0; j < layout.Entries.Length; j++)
        {
          if (layout.Entries[j].Binding == entry.Binding)
          {
            bindingType = layout.Entries[j].Type;
            break;
          }
        }

        DescriptorType vkType = VulkanHelpers.ToVkDescriptorType(bindingType);
        if (entry.Buffer is VulkanBuffer vkBuf)
        {
          pBufInfos[i] = new DescriptorBufferInfo
          {
            Buffer = vkBuf.Handle,
            Offset = entry.Offset,
            Range = entry.Size == 0 ? vkBuf.Size - entry.Offset : entry.Size,
          };
          writes[i] = new WriteDescriptorSet
          {
            SType = StructureType.WriteDescriptorSet,
            DstSet = Handle,
            DstBinding = entry.Binding,
            DescriptorCount = 1,
            DescriptorType = vkType,
            PBufferInfo = &pBufInfos[i],
          };
        }
        else if (entry.TextureView is VulkanTextureView vkView)
        {
          pImgInfos[i] = new DescriptorImageInfo
          {
            ImageView = vkView.Handle,
            ImageLayout = VulkanHelpers.IsDepthFormat(vkView.Format)
              ? ImageLayout.DepthStencilReadOnlyOptimal
              : ImageLayout.ShaderReadOnlyOptimal,
          };
          writes[i] = new WriteDescriptorSet
          {
            SType = StructureType.WriteDescriptorSet,
            DstSet = Handle,
            DstBinding = entry.Binding,
            DescriptorCount = 1,
            DescriptorType = vkType,
            PImageInfo = &pImgInfos[i],
          };
        }
        else if (entry.Sampler is VulkanSampler vkSampler)
        {
          pImgInfos[i] = new DescriptorImageInfo
          {
            Sampler = vkSampler.Handle,
          };
          writes[i] = new WriteDescriptorSet
          {
            SType = StructureType.WriteDescriptorSet,
            DstSet = Handle,
            DstBinding = entry.Binding,
            DescriptorCount = 1,
            DescriptorType = vkType,
            PImageInfo = &pImgInfos[i],
          };
        }
      }

      fixed (WriteDescriptorSet* pWrites = writes)
      {
        device.Vk.UpdateDescriptorSets(device.Device, (uint)count, pWrites, 0, null);
      }
    }
  }

  public void Dispose()
  {
    if (Disposed) return;
    Disposed = true;
    DescriptorSet set = Handle;
    Device.Vk.FreeDescriptorSets(Device.Device, Device.DescriptorPool, 1, &set);
  }
}

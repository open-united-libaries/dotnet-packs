using Silk.NET.Vulkan;

namespace OpenUL.Graphics.Vulkan;

internal sealed unsafe class VulkanBindGroupLayout : IBindGroupLayout
{
  private readonly VulkanDevice Device;
  private bool Disposed;

  internal readonly DescriptorSetLayout Handle;
  internal readonly BindGroupLayoutEntry[] Entries;

  public VulkanBindGroupLayout(VulkanDevice device, BindGroupLayoutDesc desc)
  {
    Device = device;
    Entries = desc.Entries;

    Span<DescriptorSetLayoutBinding> bindings = stackalloc DescriptorSetLayoutBinding[desc.Entries.Length];
    for (int i = 0; i < desc.Entries.Length; i++)
    {
      var e = desc.Entries[i];
      bindings[i] = new DescriptorSetLayoutBinding
      {
        Binding = e.Binding,
        DescriptorType = VulkanHelpers.ToVkDescriptorType(e.Type),
        DescriptorCount = 1,
        StageFlags = VulkanHelpers.ToVkShaderStage(e.Visibility),
      };
    }

    fixed (DescriptorSetLayoutBinding* pBindings = bindings)
    {
      var info = new DescriptorSetLayoutCreateInfo
      {
        SType = StructureType.DescriptorSetLayoutCreateInfo,
        BindingCount = (uint)bindings.Length,
        PBindings = pBindings,
      };
      VulkanHelpers.Check(device.Vk.CreateDescriptorSetLayout(device.Device, &info, null, out Handle), nameof(Vk.CreateDescriptorSetLayout));
    }
  }

  public void Dispose()
  {
    if (Disposed) return;
    Disposed = true;
    Device.Vk.DestroyDescriptorSetLayout(Device.Device, Handle, null);
  }
}

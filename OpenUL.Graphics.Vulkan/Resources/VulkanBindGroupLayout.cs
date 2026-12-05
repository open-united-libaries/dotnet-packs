using Silk.NET.Vulkan;

namespace OpenUL.Graphics.Vulkan;

internal sealed unsafe class VulkanBindGroupLayout : IBindGroupLayout
{
  private readonly VulkanDevice Device;
  private bool Disposed;

  internal readonly DescriptorSetLayout Handle;
  internal readonly BindGroupLayoutEntry[] Entries;

  public VulkanBindGroupLayout(VulkanDevice device, BindGroupLayoutEntry[] entries)
  {
    Device = device;
    Entries = entries;

    Span<DescriptorSetLayoutBinding> bindings = stackalloc DescriptorSetLayoutBinding[entries.Length];
    for (int i = 0; i < entries.Length; i++)
    {
      var e = entries[i];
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

  public IBindGroup CreateBindGroup(BindGroupEntry[] entries)
    => new VulkanBindGroup(Device, this, entries);

  public void Dispose()
  {
    if (Disposed) return;
    Disposed = true;
    Device.Vk.DestroyDescriptorSetLayout(Device.Device, Handle, null);
  }
}

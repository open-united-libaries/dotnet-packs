using Silk.NET.Vulkan;

namespace OpenUL.Graphics.Vulkan;

internal sealed unsafe class VulkanSampler : IGpuSampler
{
  private readonly VulkanDevice Device;
  private bool Disposed;

  internal readonly Sampler Handle;

  public VulkanSampler(VulkanDevice device, SamplerDesc desc)
  {
    Device = device;

    bool useAniso = device.SupportsAnisotropy && desc.MaxAnisotropy > 1.0f;
    var info = new SamplerCreateInfo
    {
      SType = StructureType.SamplerCreateInfo,
      MinFilter = VulkanHelpers.ToVkFilter(desc.MinFilter),
      MagFilter = VulkanHelpers.ToVkFilter(desc.MagFilter),
      MipmapMode = VulkanHelpers.ToVkMipmapMode(desc.MipFilter),
      AddressModeU = VulkanHelpers.ToVkAddressMode(desc.AddressU),
      AddressModeV = VulkanHelpers.ToVkAddressMode(desc.AddressV),
      AddressModeW = VulkanHelpers.ToVkAddressMode(desc.AddressW),
      AnisotropyEnable = useAniso,
      MaxAnisotropy = useAniso ? Math.Min(desc.MaxAnisotropy, device.MaxSamplerAnisotropy) : 1.0f,
      CompareEnable = desc.Compare.HasValue,
      CompareOp = desc.Compare.HasValue ? VulkanHelpers.ToVkCompareOp(desc.Compare.Value) : Silk.NET.Vulkan.CompareOp.Always,
      MinLod = 0.0f,
      MaxLod = Vk.LodClampNone,
    };

    VulkanHelpers.Check(device.Vk.CreateSampler(device.Device, &info, null, out Handle), nameof(Vk.CreateSampler));
  }

  public void Dispose()
  {
    if (Disposed) return;
    Disposed = true;
    Device.Vk.DestroySampler(Device.Device, Handle, null);
  }
}

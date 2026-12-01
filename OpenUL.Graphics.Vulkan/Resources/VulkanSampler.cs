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

    var info = new SamplerCreateInfo
    {
      SType = StructureType.SamplerCreateInfo,
      MinFilter = VulkanHelpers.ToVkFilter(desc.MinFilter),
      MagFilter = VulkanHelpers.ToVkFilter(desc.MagFilter),
      AddressModeU = VulkanHelpers.ToVkAddressMode(desc.AddressU),
      AddressModeV = VulkanHelpers.ToVkAddressMode(desc.AddressV),
      AddressModeW = SamplerAddressMode.Repeat,
      MipmapMode = SamplerMipmapMode.Linear,
      MaxLod = 1.0f,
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

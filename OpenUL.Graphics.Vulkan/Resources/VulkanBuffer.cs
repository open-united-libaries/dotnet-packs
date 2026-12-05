using Silk.NET.Vulkan;
using VkBuffer = Silk.NET.Vulkan.Buffer;

namespace OpenUL.Graphics.Vulkan;

internal sealed unsafe class VulkanBuffer : IGpuBuffer
{
  private readonly VulkanDevice Device;
  private bool Disposed;

  internal readonly VkBuffer Handle;
  internal readonly DeviceMemory Memory;
  internal readonly bool HostVisible;

  public VulkanBuffer(VulkanDevice device, BufferDesc desc, bool hostVisible = true)
  {
    Device = device;
    Size = desc.Size;
    Usage = desc.Usage;
    HostVisible = hostVisible;

    var createInfo = new BufferCreateInfo
    {
      SType = StructureType.BufferCreateInfo,
      Size = desc.Size,
      Usage = VulkanHelpers.ToVkBufferUsage(desc.Usage),
      SharingMode = SharingMode.Exclusive,
    };

    VulkanHelpers.Check(device.Vk.CreateBuffer(device.Device, &createInfo, null, out Handle), nameof(Vk.CreateBuffer));

    device.Vk.GetBufferMemoryRequirements(device.Device, Handle, out MemoryRequirements memReqs);
    MemoryPropertyFlags memFlags = hostVisible
      ? MemoryPropertyFlags.HostVisibleBit | MemoryPropertyFlags.HostCoherentBit
      : MemoryPropertyFlags.DeviceLocalBit;

    var allocInfo = new MemoryAllocateInfo
    {
      SType = StructureType.MemoryAllocateInfo,
      AllocationSize = memReqs.Size,
      MemoryTypeIndex = VulkanHelpers.FindMemoryType(device.Vk, device.PhysicalDevice, memReqs.MemoryTypeBits, memFlags),
    };

    VulkanHelpers.Check(device.Vk.AllocateMemory(device.Device, &allocInfo, null, out Memory), nameof(Vk.AllocateMemory));
    VulkanHelpers.Check(device.Vk.BindBufferMemory(device.Device, Handle, Memory, 0), nameof(Vk.BindBufferMemory));
  }

  public ulong Size { get; }
  public BufferUsage Usage { get; }

  public void Write(ReadOnlySpan<byte> data, ulong offset = 0)
  {
    if (data.IsEmpty) return;

    void* mapped = null;
    VulkanHelpers.Check(Device.Vk.MapMemory(Device.Device, Memory, offset, (ulong)data.Length, 0, &mapped), nameof(Vk.MapMemory));
    try
    {
      data.CopyTo(new Span<byte>(mapped, data.Length));
    }
    finally
    {
      Device.Vk.UnmapMemory(Device.Device, Memory);
    }
  }

  public void Dispose()
  {
    if (Disposed) return;
    Disposed = true;
    Device.Vk.DestroyBuffer(Device.Device, Handle, null);
    Device.Vk.FreeMemory(Device.Device, Memory, null);
  }
}

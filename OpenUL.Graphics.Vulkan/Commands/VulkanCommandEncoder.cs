using Silk.NET.Vulkan;

namespace OpenUL.Graphics.Vulkan;

internal sealed unsafe class VulkanCommandEncoder : ICommandEncoder
{
  private readonly VulkanDevice Device;
  private CommandBuffer Cmd;
  private bool Finished;
  private bool Disposed;

  public VulkanCommandEncoder(VulkanDevice device)
  {
    Device = device;

    var allocInfo = new CommandBufferAllocateInfo
    {
      SType = StructureType.CommandBufferAllocateInfo,
      CommandPool = device.CommandPool,
      Level = CommandBufferLevel.Primary,
      CommandBufferCount = 1,
    };

    VulkanHelpers.Check(device.Vk.AllocateCommandBuffers(device.Device, &allocInfo, out Cmd), nameof(Vk.AllocateCommandBuffers));

    var beginInfo = new CommandBufferBeginInfo
    {
      SType = StructureType.CommandBufferBeginInfo,
      Flags = CommandBufferUsageFlags.OneTimeSubmitBit,
    };

    VulkanHelpers.Check(device.Vk.BeginCommandBuffer(Cmd, &beginInfo), nameof(Vk.BeginCommandBuffer));
  }

  public IRenderPassEncoder BeginRenderPass(RenderPassDesc desc)
    => new VulkanRenderPassEncoder(Device, Cmd, desc);

  public ICommandBuffer Finish()
  {
    if (Finished)
    {
      throw new InvalidOperationException("CommandEncoder has already been finished.");
    }
    Finished = true;
    VulkanHelpers.Check(Device.Vk.EndCommandBuffer(Cmd), nameof(Vk.EndCommandBuffer));
    return new VulkanCommandBuffer(Device, Cmd);
  }

  public void Dispose()
  {
    if (Disposed) return;
    Disposed = true;
    if (!Finished)
    {
      CommandBuffer cmd = Cmd;
      Device.Vk.FreeCommandBuffers(Device.Device, Device.CommandPool, 1, &cmd);
    }
  }
}

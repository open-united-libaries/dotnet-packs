using Silk.NET.Vulkan;

namespace OpenUL.Graphics.Vulkan;

internal sealed unsafe class VulkanCommandBuffer : ICommandBuffer
{
  private readonly VulkanDevice Device;
  private bool Disposed;

  internal readonly CommandBuffer Handle;
  internal bool Submitted;

  public VulkanCommandBuffer(VulkanDevice device, CommandBuffer handle)
  {
    Device = device;
    Handle = handle;
  }

  public void Dispose()
  {
    if (Disposed) return;
    Disposed = true;
    if (Submitted)
    {
      Device.DeferFreeCommandBuffer(Handle);
    }
    else
    {
      CommandBuffer cmd = Handle;
      Device.Vk.FreeCommandBuffers(Device.Device, Device.CommandPool, 1, &cmd);
    }
  }
}

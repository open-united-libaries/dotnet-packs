using Silk.NET.Vulkan;

namespace OpenUL.Graphics.Vulkan;

internal sealed unsafe class VulkanShaderModule : IShaderModule
{
  private readonly VulkanDevice Device;
  private bool Disposed;

  internal readonly ShaderModule Handle;

  public VulkanShaderModule(VulkanDevice device, ShaderCode code)
  {
    if (code.Format != ShaderFormat.SpirV)
    {
      throw new NotSupportedException($"Vulkan only supports SpirV shaders, got {code.Format}.");
    }
    if (code.Bytecode.Length == 0 || (code.Bytecode.Length % 4) != 0)
    {
      throw new ArgumentException("SPIR-V bytecode length must be a non-zero multiple of 4 bytes.", nameof(code));
    }

    Device = device;
    Stage = code.Stage;
    EntryPoint = code.EntryPoint;

    fixed (byte* pCode = code.Bytecode.Span)
    {
      var info = new ShaderModuleCreateInfo
      {
        SType = StructureType.ShaderModuleCreateInfo,
        CodeSize = (nuint)code.Bytecode.Length,
        PCode = (uint*)pCode,
      };
      VulkanHelpers.Check(device.Vk.CreateShaderModule(device.Device, &info, null, out Handle), nameof(Vk.CreateShaderModule));
    }
  }

  public ShaderStage Stage { get; }
  public string EntryPoint { get; }

  public void Dispose()
  {
    if (Disposed) return;
    Disposed = true;
    Device.Vk.DestroyShaderModule(Device.Device, Handle, null);
  }
}

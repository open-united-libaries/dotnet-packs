namespace OpenUL.Graphics;

public interface IShaderModule : IDisposable
{
  ShaderStage Stage { get; }
  string EntryPoint { get; }
}

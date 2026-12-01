namespace OpenUL.Graphics;

[Flags]
public enum ShaderStage
{
  None = 0,
  Vertex = 1 << 0,
  Fragment = 1 << 1,
  Compute = 1 << 2,
}

public enum ShaderFormat
{
  SpirV,
  Glsl,
  Hlsl,
  Dxil,
  Msl,
}

public readonly record struct ShaderCode(
  ShaderStage Stage,
  ShaderFormat Format,
  ReadOnlyMemory<byte> Bytecode,
  string EntryPoint = "main");

public interface IShaderModule : IDisposable
{
  ShaderStage Stage { get; }
  string EntryPoint { get; }
}

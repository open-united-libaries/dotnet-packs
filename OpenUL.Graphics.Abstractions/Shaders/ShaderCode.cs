namespace OpenUL.Graphics;

public readonly record struct ShaderCode(
  ShaderStage Stage,
  ShaderFormat Format,
  ReadOnlyMemory<byte> Bytecode,
  string EntryPoint = "main");

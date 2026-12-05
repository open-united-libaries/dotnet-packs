namespace OpenUL.Graphics;

public readonly record struct BindGroupLayoutEntry(uint Binding, ShaderStage Visibility, BindingType Type);

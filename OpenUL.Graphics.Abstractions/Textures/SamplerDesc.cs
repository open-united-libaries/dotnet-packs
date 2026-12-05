namespace OpenUL.Graphics;

public readonly record struct SamplerDesc
{
  public SamplerDesc() { }
  public FilterMode MinFilter { get; init; } = FilterMode.Linear;
  public FilterMode MagFilter { get; init; } = FilterMode.Linear;
  public FilterMode MipFilter { get; init; } = FilterMode.Linear;
  public AddressMode AddressU { get; init; } = AddressMode.Repeat;
  public AddressMode AddressV { get; init; } = AddressMode.Repeat;
  public AddressMode AddressW { get; init; } = AddressMode.Repeat;
  public float MaxAnisotropy { get; init; } = 1.0f;
  public CompareOp? Compare { get; init; }
}

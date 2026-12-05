namespace OpenUL.Graphics;

public readonly record struct GraphicsDeviceOptions
{
  public GraphicsDeviceOptions() { }
  public string ApplicationName { get; init; } = "OpenUL::App";
  public bool EnableValidation { get; init; }
}

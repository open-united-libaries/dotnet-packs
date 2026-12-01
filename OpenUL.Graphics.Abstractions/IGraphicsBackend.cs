namespace OpenUL.Graphics;

public interface IGraphicsBackend
{
  bool IsSupported { get; }
  string Name { get; }

  IGraphicsDevice CreateDevice(GraphicsDeviceOptions options = default);
}

public readonly record struct GraphicsDeviceOptions
{
  public GraphicsDeviceOptions() { }
  public string ApplicationName { get; init; } = "OpenUL::App";
  public bool EnableValidation { get; init; }
}


public static class GraphicsBackend
{
  public static IGraphicsBackend Select(params ReadOnlySpan<IGraphicsBackend> candidates)
  {
    for (int i = 0; i < candidates.Length; i++)
    {
      if (candidates[i].IsSupported)
      {
        return candidates[i];
      }
    }
    throw new NotSupportedException("No graphics backend provided is supported on this platform.");
  }
}

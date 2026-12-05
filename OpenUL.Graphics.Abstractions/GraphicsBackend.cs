namespace OpenUL.Graphics;

public static class GraphicsBackend
{
  public static TBackendContract Select<TBackendContract>(params ReadOnlySpan<TBackendContract> candidates)
  where TBackendContract : IGraphicsBackend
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

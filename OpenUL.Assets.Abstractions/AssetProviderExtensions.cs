namespace OpenUL.Assets;

public static class AssetProviderExtensions
{
  public static IDisposable BeginOwning<TLookup>(this IAssetProvider<TLookup> provider)
    => new DisposeTrigger<TLookup>(provider);

  public static IAsyncDisposable BeginOwningAsync<TLookup>(this IAssetProvider<TLookup> provider)
    => new DisposeTrigger<TLookup>(provider);

  private struct DisposeTrigger<TLookup> : IDisposable, IAsyncDisposable
  {
    private readonly IAssetProvider<TLookup> Provider;
    public DisposeTrigger(IAssetProvider<TLookup> provider)
    {
      Provider = provider;
    }

    public void Dispose() => Provider.DisposeStreams();
    public ValueTask DisposeAsync() => Provider.DisposeStreamsAsync();
  }
}
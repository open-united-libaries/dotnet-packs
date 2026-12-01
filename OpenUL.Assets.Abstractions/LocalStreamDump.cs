namespace OpenUL.Assets;

public struct StreamOwner<TLookup> : IAssetProvider<TLookup>
{
  private readonly IAssetProvider<TLookup> Provider;
  public StreamOwner(IAssetProvider<TLookup> provider)
  {
    Provider = provider;
  }
  private readonly List<Stream> OpenStreams = new();
  public Stream Get(TLookup lookup, StreamLookupMode mode)
  {
    var stream = Get(lookup, mode);
    OpenStreams.Add(stream);
    return stream;
  }

  public void Dispose()
  {
    for (int i = 0; i < OpenStreams.Count; i++)
    {
      OpenStreams[i].Dispose();
    }
    OpenStreams.Clear();
  }
  public ValueTask DisposeAsync()
  {
    var tasks = new Task[OpenStreams.Count];
    for (int i = 0; i < OpenStreams.Count; i++)
    {
      tasks[i] = OpenStreams[i].DisposeAsync().AsTask();
    }
    OpenStreams.Clear();
    return new(Task.WhenAll(tasks));
  }
}
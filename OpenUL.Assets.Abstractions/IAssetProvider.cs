namespace OpenUL.Assets;

public interface IAssetProvider<TLookup> : IDisposable, IAsyncDisposable
{
  Stream OwnedStream(TLookup lookup, StreamLookupMode mode);
  Stream DetachedStream(TLookup lookup, StreamLookupMode mode);
  void DisposeStreams();
  ValueTask DisposeStreamsAsync();
}

// public interface IAssetProvider<TLookup, TSettings> : IDisposable, IAsyncDisposable
// {
//   TAsset LoadAsset<TLoader, TAsset>(TLookup path, TSettings settings)
//     where TLoader : IAssetLoader<TAsset>
//     where TAsset : IAsset;

//   TAsset LoadAsset<TLoader, TAsset, TOptions>(TLookup path, TSettings settings, TOptions options)
//     where TLoader : IAssetLoader<TAsset, TOptions>
//     where TAsset : IAsset;

//   void SaveAsset<TSaver, TAsset>(TLookup path, TSettings settings, TAsset asset)
//     where TSaver : IAssetSaver<TAsset>;

//   void SaveAsset<TSaver, TAsset, TOptions>(TLookup path, TSettings settings, TAsset asset, TOptions options)
//     where TSaver : IAssetSaver<TAsset, TOptions>;
// }
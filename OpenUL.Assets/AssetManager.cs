using System.Diagnostics.CodeAnalysis;

namespace OpenUL.Assets;

public class AssetManager<TLookup> : IDisposable, IAsyncDisposable
{
  public void Dispose()
  {
    GC.SuppressFinalize(this);
    Provider.Dispose();
  }

  public ValueTask DisposeAsync()
  {
    GC.SuppressFinalize(this);
    return Provider.DisposeAsync();
  }

  private readonly Dictionary<Type, Delegate> Loaders;
  private readonly Dictionary<Type, Delegate> Savers;
  private readonly IAssetProvider<TLookup> Provider;
  internal AssetManager(Dictionary<Type, Delegate> loaders, Dictionary<Type, Delegate> savers, IAssetProvider<TLookup> provider)
  {
    Savers = savers;
    Loaders = loaders;
    Provider = provider;
  }

  public TAsset Load<TAsset, TOptions>(TLookup lookup, TOptions options)
  {
    if (Loaders.TryGetValue(typeof(TAsset), out var loader))
    {
      var stream = Provider.Get(lookup, StreamLookupMode.Find);
      var asset = ((LoaderFunc<TAsset, TOptions>)loader)(stream, options);
      if (!typeof(TAsset).IsAssignableTo(typeof(IStreamingAsset)))
      {
        stream.Dispose();
      }
      return asset;
    }
    throw new ArgumentException($"No loader was mapped for asset '{typeof(TAsset).FullName}'");
  }

  public TAsset Load<TAsset>(TLookup lookup)
  {
    if (Loaders.TryGetValue(typeof(TAsset), out var loader))
    {
      var stream = Provider.Get(lookup, StreamLookupMode.Find);
      var asset = ((LoaderFunc<TAsset>)loader)(stream);
      if (!typeof(TAsset).IsAssignableTo(typeof(IStreamingAsset)))
      {
        stream.Dispose();
      }
      return asset;
    }
    throw new ArgumentException($"No loader was mapped for asset '{typeof(TAsset).FullName}'");
  }

  public bool TryLoad<TAsset>(TLookup lookup, out TAsset? asset)
  {
    if (Loaders.TryGetValue(typeof(TAsset), out var loader))
    {
      var stream = Provider.Get(lookup, StreamLookupMode.Find);
      asset = ((LoaderFunc<TAsset>)loader)(stream);
      if (!typeof(TAsset).IsAssignableTo(typeof(IStreamingAsset)))
      {
        stream.Dispose();
      }
      return true;
    }
    asset = default;
    return false;
  }

  public bool TryLoad<TAsset, TOptions>(TLookup lookup, TOptions options, out TAsset? asset)
  {
    if (Loaders.TryGetValue(typeof(TAsset), out var loader))
    {
      var stream = Provider.Get(lookup, StreamLookupMode.Find);
      asset = ((LoaderFunc<TAsset, TOptions>)loader)(stream, options);
      if (!typeof(TAsset).IsAssignableTo(typeof(IStreamingAsset)))
      {
        stream.Dispose();
      }
      return true;
    }
    asset = default;
    return false;
  }


  public void Save<TAsset, TOptions>(TLookup lookup, TAsset asset, TOptions options, bool throwOnOverwrite = false)
  {
    if (Savers.TryGetValue(typeof(TAsset), out var saver))
    {
      var stream = Provider.Get(lookup, throwOnOverwrite ? StreamLookupMode.Create : StreamLookupMode.FindOrCreate);
      ((SaverFunc<TAsset, TOptions>)saver)(stream, asset, options);
      if (!typeof(TAsset).IsAssignableTo(typeof(IStreamingAsset)))
      {
        stream.Dispose();
      }
      return;
    }
    throw new ArgumentException($"No saver was mapped for asset '{typeof(TAsset).FullName}'");
  }

  public void Save<TAsset>(TLookup lookup, TAsset asset, bool throwOnOverwrite = false)
  {
    if (Savers.TryGetValue(typeof(TAsset), out var saver))
    {
      var stream = Provider.Get(lookup, throwOnOverwrite ? StreamLookupMode.Create : StreamLookupMode.FindOrCreate);
      ((SaverFunc<TAsset>)saver)(stream, asset);
      if (!typeof(TAsset).IsAssignableTo(typeof(IStreamingAsset)))
      {
        stream.Dispose();
      }
      return;
    }
    throw new ArgumentException($"No saver was mapped for asset '{typeof(TAsset).FullName}'");
  }

  public bool TrySave<TAsset>(TLookup lookup, TAsset asset, bool throwOnOverwrite = false)
  {
    if (Savers.TryGetValue(typeof(TAsset), out var saver))
    {
      var stream = Provider.Get(lookup, throwOnOverwrite ? StreamLookupMode.Create : StreamLookupMode.FindOrCreate);
      ((SaverFunc<TAsset>)saver)(stream, asset);
      if (!typeof(TAsset).IsAssignableTo(typeof(IStreamingAsset)))
      {
        stream.Dispose();
      }
      return true;
    }
    return false;
  }

  public bool TrySave<TAsset, TOptions>(TLookup lookup, TAsset asset, TOptions options, bool throwOnOverwrite = false)
  {
    if (Savers.TryGetValue(typeof(TAsset), out var saver))
    {
      var stream = Provider.Get(lookup, throwOnOverwrite ? StreamLookupMode.Create : StreamLookupMode.FindOrCreate);
      ((SaverFunc<TAsset, TOptions>)saver)(stream, asset, options);
      if (!typeof(TAsset).IsAssignableTo(typeof(IStreamingAsset)))
      {
        stream.Dispose();
      }
      return true;
    }
    return false;
  }
}
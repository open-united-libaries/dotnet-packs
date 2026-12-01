namespace OpenUL.Assets;


internal delegate TAsset LoaderFunc<TAsset>(Stream stream);
internal delegate TAsset LoaderFunc<TAsset, TOptions>(Stream stream, TOptions options);

internal delegate void SaverFunc<TAsset>(Stream stream, TAsset asset);
internal delegate void SaverFunc<TAsset, TOptions>(Stream stream, TAsset asset, TOptions options);

public class AssetManagerBuilder
{

  private readonly Dictionary<Type, Delegate> Loaders = new();
  private readonly Dictionary<Type, Delegate> Savers = new();

  public AssetManagerBuilder Map<TAsset, TLoaderSaver>()
  where TLoaderSaver : IAssetLoader<TAsset>, IAssetSaver<TAsset>
  {
    Loaders[typeof(TAsset)] = (LoaderFunc<TAsset>)TLoaderSaver.Load;
    Savers[typeof(TAsset)] = (SaverFunc<TAsset>)TLoaderSaver.Save;
    return this;
  }

  public AssetManagerBuilder MapLoader<TAsset, TLoader>()
  where TLoader : IAssetLoader<TAsset>
  {
    Loaders[typeof(TAsset)] = (LoaderFunc<TAsset>)TLoader.Load;
    return this;
  }

  public AssetManagerBuilder MapLoader<TAsset, TOptions, TLoader>()
  where TLoader : IAssetLoader<TAsset, TOptions>
  {
    Loaders[typeof(TAsset)] = (LoaderFunc<TAsset, TOptions>)TLoader.Load;
    return this;
  }

  public AssetManagerBuilder MapSaver<TAsset, TLoader>()
  where TLoader : IAssetSaver<TAsset>
  {
    Savers[typeof(TAsset)] = (SaverFunc<TAsset>)TLoader.Save;
    return this;
  }

  public AssetManagerBuilder MapSaver<TAsset, TOptions, TLoader>()
  where TLoader : IAssetSaver<TAsset, TOptions>
  {
    Savers[typeof(TAsset)] = (SaverFunc<TAsset, TOptions>)TLoader.Save;
    return this;
  }

  public AssetManager<TLookup> Create<TLookup>(IAssetProvider<TLookup> provider)
  {
    return new(Loaders, Savers, provider);
  }
}
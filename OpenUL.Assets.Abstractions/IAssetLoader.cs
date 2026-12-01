namespace OpenUL.Assets;

public interface IAssetLoader<out TAsset>
where TAsset : allows ref struct
{
  static abstract TAsset Load(Stream stream);
}

public interface IAssetLoader<out TAsset, in TOptions>
where TAsset : allows ref struct
where TOptions : allows ref struct
{
  static abstract TAsset Load(Stream stream, TOptions options);
}

public interface IAssetLoaderAsync<TAsset>
{
  static abstract Task<TAsset> LoadAsync(Stream stream);
}

public interface IAssetLoaderAsync<TAsset, in TOptions>
where TOptions : allows ref struct
{
  static abstract Task<TAsset> LoadAsync(Stream stream, TOptions options);
}
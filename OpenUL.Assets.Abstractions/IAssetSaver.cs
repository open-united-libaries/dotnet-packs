namespace OpenUL.Assets;

public interface IAssetSaver<in TAsset>
where TAsset : allows ref struct
{
  static abstract void Save(Stream stream, TAsset asset);
}

public interface IAssetSaver<in TAsset, TOptions>
where TAsset : allows ref struct
where TOptions : allows ref struct
{
  static abstract void Save(Stream stream, TAsset asset, TOptions options);
}

public interface IAssetSaverAsync<in TAsset>
where TAsset : allows ref struct
{
  static abstract Task SaveAsync(Stream stream, TAsset asset);
}

public interface IAssetSaverAsync<in TAsset, TOptions>
where TAsset : allows ref struct
where TOptions : allows ref struct
{
  static abstract Task SaveAsync(Stream stream, TAsset asset, TOptions options);
}
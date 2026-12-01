namespace OpenUL.Assets;

public static class AssetProviderExtensions
{
  public static StreamOwner<TLookup> GetOwner<TLookup>(this IAssetProvider<TLookup> provider)
    => new(provider);
}
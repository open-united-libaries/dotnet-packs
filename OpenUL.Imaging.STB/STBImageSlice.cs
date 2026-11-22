using OpenUL.Assets;

namespace OpenUL.Imaging.STB;


public sealed class STBImageSlice
: IAssetSaver<ReadOnlyImageSlice>,
  IAssetSaver<ReadOnlyImageSlice, STBSaveOptions>
{
  private STBImageSlice() { }

  public static void Save(Stream stream, ReadOnlyImageSlice asset)
  {
    Save(stream, asset, STBSaveOptions.Default);
  }

  public static void Save(Stream stream, ReadOnlyImageSlice asset, STBSaveOptions options)
  {
    STBImage.SaveCore(stream, asset, options);
  }
}


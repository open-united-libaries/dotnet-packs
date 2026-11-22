using OpenUL.Assets;

namespace OpenUL.Imaging.STB;


public sealed class STBValueImage
: IAssetLoader<ValueImage>,
  IAssetLoader<ValueImage, STBLoadOptions>,
  IAssetSaver<ReadOnlyValueImage>,
  IAssetSaver<ReadOnlyValueImage, STBSaveOptions>
{
  private STBValueImage() { }

  public static ValueImage Load(Stream stream)
  {
    return Load(stream, STBLoadOptions.Default);
  }

  public static ValueImage Load(Stream stream, STBLoadOptions options)
  {
    var imageData = STBImage.LoadCore(stream, options);
    return imageData;
  }



  public static void Save(Stream stream, ReadOnlyValueImage asset)
  {
    Save(stream, asset, STBSaveOptions.Default);
  }

  public static void Save(Stream stream, ReadOnlyValueImage asset, STBSaveOptions options)
  {
    STBImage.SaveCore(stream, asset, options);
  }
}


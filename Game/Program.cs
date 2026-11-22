using System.Drawing;
using System.Threading.Channels;
using OpenUL.Assets;
using OpenUL.Imaging;
using OpenUL.Imaging.STB;
using OpenUL.Manshell;
using OpenUL.Manshell.Common;
using OpenUL.Mathematics.Vectors;
using OpenUL.Windowing;
using OpenUL.Windowing.Desktop;
using OpenUL.Windowing.Events;
using OpenUL.Windowing.GLFW;

namespace Game;

internal static class Program
{
  public static async Task Main()
  {
    var image = PixelImage<PixelRGBA<byte>>.Create(800, 600);
    var image2 = Image.Create(800, 600, 3, ImageChannelFormat.Short);

    for (int y = 0; y < image.Size.Height; y++)
    {
      for (int x = 0; x < image.Size.Width; x++)
      {
        image[x, y] = new()
        {
          Red = (byte)(Random.Shared.Next() % byte.MaxValue),
          Green = (byte)(Random.Shared.Next() % byte.MaxValue),
          Blue = (byte)(Random.Shared.Next() % byte.MaxValue),
          Alpha = 255,
        };
      }
    }

    using (var outImg = new FileStream("image.png", FileMode.Create))
    using (var outImgHalf = new FileStream("image-half.png", FileMode.Create))
    using (var outImgCenter = new FileStream("image-center.png", FileMode.Create))
    {
      STBImage.Save(outImg, image, new() { Format = STBFileFormat.PNG });
      STBImageSlice.Save(outImgHalf, image.SliceSize(400, 600), new() { Format = STBFileFormat.PNG });
      STBImageSlice.Save(outImgCenter, image.Slice(200, 150, 400, 300), new() { Format = STBFileFormat.PNG });
    }
  }
}
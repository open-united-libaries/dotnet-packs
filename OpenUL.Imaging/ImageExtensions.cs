using System.Runtime.CompilerServices;

namespace OpenUL.Imaging;

public static class ImageExtensions
{
  [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
  public static ImageSlice Slice<TImage>(this TImage image, int offX, int offY, int width, int height)
  where TImage : IImage
  {
    bool offsetOut = (uint)offX > (uint)image.Size.Width || (uint)offY > (uint)image.Size.Height;
    bool sizeOut = (uint)width > (uint)(image.Size.Width - offX) || (uint)height > (uint)(image.Size.Height - offY);
    if (offsetOut || sizeOut)
    {
      throw new IndexOutOfRangeException();
    }
    return new(image.Data, offX, offY, width, height, image.Channels, image.ChannelFormat, checked(image.Size.Width * image.Channels * image.ChannelFormat.GetByteSize()));
  }


  [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
  public static ImageSlice SliceOffset<TImage>(this TImage image, int offX, int offY)
  where TImage : IImage
    => Slice(image, offX, offY, image.Size.Width - offX, image.Size.Height - offY);


  [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
  public static ImageSlice SliceSize<TImage>(this TImage image, int width, int height)
  where TImage : IImage
    => Slice(image, 0, 0, width, height);



  [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
  public static ReadOnlyImageSlice SliceReadOnly<TImage>(this TImage image, int offX, int offY, int width, int height)
  where TImage : IReadOnlyImage
  {
    bool offsetOut = (uint)offX > (uint)image.Size.Width || (uint)offY > (uint)image.Size.Height;
    bool sizeOut = (uint)width > (uint)(image.Size.Width - offX) || (uint)height > (uint)(image.Size.Height - offY);
    if (offsetOut || sizeOut)
    {
      throw new IndexOutOfRangeException();
    }
    return new(image.DataAsMemory, offX, offY, width, height, image.Channels, image.ChannelFormat, checked(image.Size.Width * image.Channels * image.ChannelFormat.GetByteSize()));
  }


  [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
  public static ReadOnlyImageSlice SliceOffsetReadOnly<TImage>(this TImage image, int offX, int offY)
  where TImage : IReadOnlyImage
    => SliceReadOnly(image, offX, offY, image.Size.Width - offX, image.Size.Height - offY);


  [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
  public static ReadOnlyImageSlice SliceSizeReadOnly<TImage>(this TImage image, int width, int height)
  where TImage : IReadOnlyImage
    => SliceReadOnly(image, 0, 0, width, height);

  public static ImageSlice Slice(this ImageSlice image, int offX, int offY, int width, int height)
  {
    ValidateSlice(image.Size.Width, image.Size.Height, offX, offY, width, height);
    return new(image.Data, image.Offset.X + offX, image.Offset.Y + offY, width, height, image.Channels, image.ChannelFormat, image.Stride);
  }

  public static ReadOnlyImageSlice Slice(this ReadOnlyImageSlice image, int offX, int offY, int width, int height)
  {
    ValidateSlice(image.Size.Width, image.Size.Height, offX, offY, width, height);
    return new(image.DataAsMemory, image.Offset.X + offX, image.Offset.Y + offY, width, height, image.Channels, image.ChannelFormat, image.Stride);
  }

  private static void ValidateSlice(int imageWidth, int imageHeight, int offX, int offY, int width, int height)
  {
    if ((uint)offX > (uint)imageWidth || (uint)offY > (uint)imageHeight || (uint)width > (uint)(imageWidth - offX) || (uint)height > (uint)(imageHeight - offY))
    {
      throw new IndexOutOfRangeException();
    }
  }

  public static Image ToImage(this ReadOnlyImageSlice image)
  {
    int rowSize = checked(image.Size.Width * image.Channels * image.ChannelFormat.GetByteSize());
    byte[] data = new byte[checked(rowSize * image.Size.Height)];
    for (int y = 0; y < image.Size.Height; y++)
    {
      int offset = checked((image.Offset.Y + y) * image.Stride + image.Offset.X * image.Channels * image.ChannelFormat.GetByteSize());
      image.DataAsMemory.Span.Slice(offset, rowSize).CopyTo(data.AsSpan(y * rowSize, rowSize));
    }
    return new(data, image.Size.Width, image.Size.Height, image.Channels, image.ChannelFormat);
  }

  public static Image ToImage(this ImageSlice image) => ToImage((ReadOnlyImageSlice)image);

  public static ValueImage ToValueImage<TImage>(this TImage image)
  where TImage : IImage
    => new((byte[])image.Data.Clone(), image.Size.Width, image.Size.Height, image.Channels, image.ChannelFormat);

  public static ReadOnlyValueImage ToReadOnlyValueImage<TImage>(this TImage image)
  where TImage : IReadOnlyImage
    => new(image.DataAsMemory.ToArray(), image.Size.Width, image.Size.Height, image.Channels, image.ChannelFormat);

  public static Image ToImage<TImage>(this TImage image)
  where TImage : IImage
    => new((byte[])image.Data.Clone(), image.Size.Width, image.Size.Height, image.Channels, image.ChannelFormat);
}

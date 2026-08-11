namespace OpenULAN.Assets.Media;

public interface IPixel
{
  static abstract byte BytesPerChannel { get; }
  static abstract byte Channels { get; }
}
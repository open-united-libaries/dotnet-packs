using OpenUL.Imaging;

namespace OpenUL.Imaging;

public interface IPixel
{
  static abstract ImageChannelFormat ChannelFormat { get; }
  static abstract byte Channels { get; }
}
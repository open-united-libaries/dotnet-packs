using OpenUL.Assets;

namespace OpenUL.Audio.FFmpeg;

public sealed class FFmpegAudio : IAssetLoader<FFmpegStream>, IAssetLoader<FFmpegStream, AudioFormat>, IAssetLoader<FFmpegStream, FFmpegLoadOptions>
{
  private FFmpegAudio() { }

  public static FFmpegStream Load(Stream stream)
    => new(stream);

  public static FFmpegStream Load(Stream stream, AudioFormat targetFormat)
    => new(stream, targetFormat);

  public static FFmpegStream Load(Stream stream, FFmpegLoadOptions options)
    => new(stream, options);

}

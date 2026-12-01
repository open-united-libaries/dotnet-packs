using OpenUL.Assets;

namespace OpenUL.Audio.FFmpeg;

public sealed class FFmpegAudio : IAssetLoader<FFmpegDecoder>, IAssetLoader<FFmpegDecoder, AudioFormat>, IAssetLoader<FFmpegDecoder, FFmpegLoadOptions>
{
  private FFmpegAudio() { }

  public static FFmpegDecoder Load(Stream stream)
    => new(stream);

  public static FFmpegDecoder Load(Stream stream, AudioFormat targetFormat)
    => new(stream, targetFormat);

  public static FFmpegDecoder Load(Stream stream, FFmpegLoadOptions options)
    => new(stream, options);

}

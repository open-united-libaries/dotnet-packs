namespace OpenUL.Audio;

public interface IAudioPlayer
{
  IAudioController GetController(Stream stream, AudioFormat format);
}

public static class AudioPlayerExtensions
{
  public static IAudioController GetController<TPlayer, TSource>(this TPlayer self, TSource source)
  where TPlayer : IAudioPlayer
  where TSource : IAudioSource
    => self.GetController(source.SampleStream, source.Format);
}
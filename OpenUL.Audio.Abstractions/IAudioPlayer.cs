namespace OpenUL.Audio;

public interface IAudioPlayer : IAudioController, IDisposable
{
  public bool TryLoad(Stream? stream, AudioFormat format);
  public bool HasLoadedStream { get; }
}

public static class AudioPlayerExtensions
{
  public static bool TryLoad<TPlayer, TSource>(this TPlayer player, TSource source)
  where TPlayer : IAudioPlayer
  where TSource : IAudioSource
    => player.TryLoad(source.SampleStream, source.Format);
}

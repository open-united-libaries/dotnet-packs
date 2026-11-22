namespace OpenUL.Audio;

public class SyncAudioController
{
  public double Volume { get; set; }

  public AudioPlaybackState PlaybackState { get; private set; }
  public void Play() => PlaybackState = AudioPlaybackState.Playing;
  public void Pause() => PlaybackState = AudioPlaybackState.Paused;
  public void Reset() => PlaybackState = AudioPlaybackState.Finished;
}
namespace OpenUL.Audio;

public interface IAudioController : IDisposable
{
  public double Volume { get; set; }

  public AudioPlaybackState PlaybackState { get; set; }
  public AudioFormat Format { get; }
  public void Seek(long offsetFrame, SeekOrigin origin = SeekOrigin.Begin);
  public long FrameCount { get; }
  public long CurrentFrame { get; }

  public bool HasFrameCount { get; }
  public bool CanSeek { get; }
}

public static class AudioControllerExtensions
{
  public static void Reset<TController>(this TController controller)
  where TController : IAudioController
  {
    controller.Seek(0);
  }

  public static void Seek<TController>(this TController controller, TimeSpan timeStamp, SeekOrigin origin = SeekOrigin.Begin)
  where TController : IAudioController
  {
    controller.Seek((long)(timeStamp.TotalSeconds * controller.Format.SampleRate), origin);
  }

  public static void Play<TController>(this TController controller)
  where TController : IAudioController
    => controller.PlaybackState = AudioPlaybackState.Playing;

  public static void Pause<TController>(this TController controller)
  where TController : IAudioController
    => controller.PlaybackState = AudioPlaybackState.Paused;

  public static void Stop<TController>(this TController controller)
  where TController : IAudioController
    => controller.PlaybackState = AudioPlaybackState.Finished;
}
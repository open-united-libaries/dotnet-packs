using OpenUL.Audio.ALSA;
using OpenUL.Audio.CoreAudio;
using OpenUL.Audio.WASAPI;

namespace OpenUL.Audio;

public static class AudioPlayer
{
  public static IAudioPlayer Create(AudioFormat format, int bufferFrameCount = 1024)
  {
    if (OperatingSystem.IsLinux())
    {
      return new ALSAPlayer(format, bufferFrameCount);
    }
    if (OperatingSystem.IsWindows())
    {
      return new WASAPIPlayer(format, bufferFrameCount);
    }
    if (OperatingSystem.IsMacOS())
    {
      return new CoreAudioPlayer(format, bufferFrameCount);
    }

    throw new PlatformNotSupportedException("No audio playback backend is available for this platform.");
  }
}

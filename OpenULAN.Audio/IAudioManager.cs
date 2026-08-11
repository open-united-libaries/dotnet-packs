using OpenULAN.Audio;

namespace OpenULAN.OS.Audio;

public interface IAudioManager
{
  void Bind(IAudioSource source);
}
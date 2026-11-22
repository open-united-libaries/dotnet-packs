namespace OpenUL.Audio;

public interface IAudioSource : IDisposable
{
  Stream SampleStream { get; }
  AudioFormat Format { get; }
}
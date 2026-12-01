using System.Runtime.Versioning;

namespace OpenUL.Audio.CoreAudio;

[SupportedOSPlatform("macos")]
internal static class CoreAudioHelpers
{
  public static CoreAudioApi.AudioStreamBasicDescription ToASBD(AudioFormat format)
  {
    uint flags = format.SampleFormat switch
    {
      AudioSampleFormat.Byte
        => CoreAudioApi.kAudioFormatFlagIsPacked,
      AudioSampleFormat.SByte or
      AudioSampleFormat.Int16 or
      AudioSampleFormat.Int24 or
      AudioSampleFormat.Int32
        => CoreAudioApi.kAudioFormatFlagIsSignedInteger | CoreAudioApi.kAudioFormatFlagIsPacked,
      AudioSampleFormat.Single or
      AudioSampleFormat.Double
        => CoreAudioApi.kAudioFormatFlagIsFloat | CoreAudioApi.kAudioFormatFlagIsPacked,
      _ => throw new NotSupportedException($"AudioSampleFormat.{format.SampleFormat} is not natively supported by CoreAudio."),
    };

    if (!BitConverter.IsLittleEndian && format.BytesPerSample > 1)
    {
      flags |= CoreAudioApi.kAudioFormatFlagIsBigEndian;
    }

    return new CoreAudioApi.AudioStreamBasicDescription
    {
      SampleRate = format.FrameRate,
      FormatID = CoreAudioApi.kAudioFormatLinearPCM,
      FormatFlags = flags,
      BytesPerPacket = (uint)format.BytesPerFrame,
      FramesPerPacket = 1,
      BytesPerFrame = (uint)format.BytesPerFrame,
      ChannelsPerFrame = (uint)format.Channels,
      BitsPerChannel = (uint)(format.BytesPerSample * 8),
      Reserved = 0,
    };
  }

  public static void ThrowOnError(int status, string operation)
  {
    if (status != 0)
    {
      throw new Exception($"CoreAudio {operation} failed with OSStatus {status}");
    }
  }
}

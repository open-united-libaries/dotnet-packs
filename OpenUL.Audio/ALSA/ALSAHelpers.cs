using System.Runtime.Versioning;
namespace OpenUL.Audio.ALSA;

[SupportedOSPlatform("linux")]
public static class ALSAHelpers
{
  public static int ToAlsaFormat(AudioSampleFormat format) => format switch
  {
    AudioSampleFormat.Byte => ALSAApi.SND_PCM_FORMAT_U8,
    AudioSampleFormat.SByte => ALSAApi.SND_PCM_FORMAT_S8,

    AudioSampleFormat.UInt16 => BitConverter.IsLittleEndian
      ? ALSAApi.SND_PCM_FORMAT_U16_LE
      : ALSAApi.SND_PCM_FORMAT_U16_BE,
    AudioSampleFormat.UInt24 => BitConverter.IsLittleEndian
      ? ALSAApi.SND_PCM_FORMAT_U24_3LE
      : ALSAApi.SND_PCM_FORMAT_U24_3BE,
    AudioSampleFormat.UInt32 => BitConverter.IsLittleEndian
      ? ALSAApi.SND_PCM_FORMAT_U32_LE
      : ALSAApi.SND_PCM_FORMAT_U32_BE,
    AudioSampleFormat.Int16 => BitConverter.IsLittleEndian
      ? ALSAApi.SND_PCM_FORMAT_S16_LE
      : ALSAApi.SND_PCM_FORMAT_S16_BE,
    AudioSampleFormat.Int24 => BitConverter.IsLittleEndian
      ? ALSAApi.SND_PCM_FORMAT_S24_3LE
      : ALSAApi.SND_PCM_FORMAT_S24_3BE,
    AudioSampleFormat.Int32 => BitConverter.IsLittleEndian
      ? ALSAApi.SND_PCM_FORMAT_S32_LE
      : ALSAApi.SND_PCM_FORMAT_S32_BE,
    AudioSampleFormat.Single => BitConverter.IsLittleEndian
      ? ALSAApi.SND_PCM_FORMAT_FLOAT_LE
      : ALSAApi.SND_PCM_FORMAT_FLOAT_BE,
    AudioSampleFormat.Double => BitConverter.IsLittleEndian
      ? ALSAApi.SND_PCM_FORMAT_FLOAT64_LE
      : ALSAApi.SND_PCM_FORMAT_FLOAT64_BE,

    _ => throw new ArgumentOutOfRangeException(nameof(format))
  };
}
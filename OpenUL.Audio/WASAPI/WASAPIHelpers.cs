using System.Runtime.Versioning;

namespace OpenUL.Audio.WASAPI;

[SupportedOSPlatform("windows")]
internal static class WASAPIHelpers
{
  public static WASAPIApi.WaveFormatExtensible ToWaveFormat(AudioFormat format)
  {
    Guid subFormat = format.SampleFormat switch
    {
      AudioSampleFormat.Single => WASAPIApi.KSDATAFORMAT_SUBTYPE_IEEE_FLOAT,
      AudioSampleFormat.Byte
        or AudioSampleFormat.Int16
        or AudioSampleFormat.Int24
        or AudioSampleFormat.Int32 => WASAPIApi.KSDATAFORMAT_SUBTYPE_PCM,
      _ => throw new NotSupportedException($"AudioSampleFormat.{format.SampleFormat} is not natively supported by WASAPI."),
    };

    ushort bitsPerSample = (ushort)(format.BytesPerSample * 8);
    uint channelMask = format.Channels switch
    {
      1 => 0x00000004, // Front Center
      2 => 0x00000003, // Front Left | Front Right
      4 => 0x00000033, // Quad
      6 => 0x0000003F, // 5.1
      8 => 0x0000063F, // 7.1
      _ => 0,
    };

    return new WASAPIApi.WaveFormatExtensible
    {
      FormatTag = WASAPIApi.WAVE_FORMAT_EXTENSIBLE,
      Channels = (ushort)format.Channels,
      SamplesPerSec = (uint)format.FrameRate,
      AvgBytesPerSec = checked((uint)format.BytesPerSecond),
      BlockAlign = (ushort)format.BytesPerFrame,
      BitsPerSample = bitsPerSample,
      ExtraSize = 22,
      ValidBitsPerSample = bitsPerSample,
      ChannelMask = channelMask,
      SubFormat = subFormat,
    };
  }

  public static void ThrowOnError(int hr, string operation)
  {
    if (hr < 0)
    {
      throw new Exception($"WASAPI {operation} failed with HRESULT 0x{hr:X8}");
    }
  }
}

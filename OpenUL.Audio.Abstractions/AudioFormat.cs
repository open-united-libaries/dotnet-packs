namespace OpenUL.Audio;

public readonly record struct AudioFormat
{
  public AudioFormat(int frameRate, int channels, AudioSampleFormat sampleFormat)
  {
    FrameRate = frameRate;
    SampleFormat = sampleFormat;
    Channels = channels;
  }

  public int FrameRate
  {
    get; init
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
      field = value;
    }
  }
  public int Channels
  {
    get; init
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, nameof(Channels));
      field = value;
    }
  }
  public AudioSampleFormat SampleFormat { get; init; }

  public int BytesPerSample => this.SampleFormat switch
  {
    AudioSampleFormat.Byte or AudioSampleFormat.SByte => 1,
    AudioSampleFormat.Int16 or AudioSampleFormat.UInt16 => 2,
    AudioSampleFormat.Int24 or AudioSampleFormat.UInt24 => 3,
    AudioSampleFormat.Int32 or AudioSampleFormat.UInt32 or AudioSampleFormat.Single => 4,
    AudioSampleFormat.Int64 or AudioSampleFormat.UInt64 or AudioSampleFormat.Double => 8,
    _ => throw new NotSupportedException($"Unsupported AudioSampleFormat: {this.SampleFormat}")
  };

  public int BytesPerFrame => this.Channels * this.BytesPerSample;
  public long BytesPerSecond => (long)this.FrameRate * this.BytesPerFrame;


  public static AudioFormat Stereo16Bit { get; } = new()
  {
    Channels = 2,
    SampleFormat = AudioSampleFormat.Int16,
    FrameRate = 48000
  };

  public static AudioFormat Stereo8Bit { get; } = new()
  {
    Channels = 2,
    SampleFormat = AudioSampleFormat.Byte,
    FrameRate = 44100
  };
}
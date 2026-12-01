using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OpenUL.Audio;

public sealed class AudioMixerController : IAudioController
{
  private volatile float volume;
  private volatile bool muted;
  private volatile AudioPlaybackState playbackState;

  private long PendingSeekFrame;
  private volatile SeekOrigin PendingSeekOrigin;
  private int HasPendingSeek;
  private long CachedFrameCount = -1;
  private long CachedCurrentFrame = -1;

  internal int Index = -1;
  internal double Phase;
  internal int CarriedFrames;
  internal readonly byte[]? CarriedBytes;

  internal AudioMixerController(Stream stream, AudioFormat format, AudioFormat targetFormat, float volume, AudioPlaybackState initialState)
  {
    Stream = stream;
    Format = format;
    Volume = volume;
    playbackState = initialState;

    if (format.FrameRate != targetFormat.FrameRate)
    {
      CarriedBytes = new byte[2 * format.BytesPerFrame];
    }

    int bytesPerFrame = format.BytesPerFrame;
    if (HasFrameCount)
    {
      CachedFrameCount = stream.Length / bytesPerFrame;
    }
    if (stream.CanSeek)
    {
      CachedCurrentFrame = stream.Position / bytesPerFrame;
    }
  }

  public Stream Stream { get; }
  public AudioFormat Format { get; }

  public event Action? EndOfPlayback;

  public bool HasFrameCount => Stream switch
  {
    AudioReader reader => reader.HasLength,
    Stream s => s.CanSeek,
  };

  public bool CanSeek => Stream.CanSeek;
  public long FrameCount => Volatile.Read(ref CachedFrameCount);
  public long CurrentFrame => Volatile.Read(ref CachedCurrentFrame);

  public float Volume
  {
    get => volume;
    set
    {
      ArgumentOutOfRangeException.ThrowIfNegative(value);
      volume = value;
    }
  }

  public bool Muted
  {
    get => muted;
    set => muted = value;
  }

  public AudioPlaybackState PlaybackState
  {
    get => playbackState;
    set => playbackState = value;
  }

  public void Seek(long offsetFrame, SeekOrigin origin = SeekOrigin.Begin)
  {
    Volatile.Write(ref PendingSeekFrame, offsetFrame);
    PendingSeekOrigin = origin;
    Interlocked.Exchange(ref HasPendingSeek, 1);
  }

  internal void ApplyPendingSeek()
  {
    if (Interlocked.Exchange(ref HasPendingSeek, 0) == 0 || !Stream.CanSeek)
    {
      return;
    }

    int bytesPerFrame = Format.BytesPerFrame;
    long offsetBytes = checked(Volatile.Read(ref PendingSeekFrame) * bytesPerFrame);
    SeekOrigin origin = PendingSeekOrigin;

    long targetBytes = origin switch
    {
      SeekOrigin.Begin => offsetBytes,
      SeekOrigin.Current => checked(Stream.Position + offsetBytes),
      SeekOrigin.End => HasFrameCount ? checked(Stream.Length + offsetBytes) : offsetBytes,
      _ => offsetBytes,
    };

    if (targetBytes < 0)
    {
      targetBytes = 0;
    }
    else if (HasFrameCount && targetBytes > Stream.Length)
    {
      targetBytes = Stream.Length;
    }

    long newPos = Stream.Seek(targetBytes, SeekOrigin.Begin);
    Volatile.Write(ref CachedCurrentFrame, newPos / bytesPerFrame);
    CarriedFrames = 0;
    Phase = 0.0;
  }

  internal void UpdateCurrentFrame()
  {
    if (Stream.CanSeek)
    {
      Volatile.Write(ref CachedCurrentFrame, Stream.Position / Format.BytesPerFrame);
    }
  }

  internal void NotifyEndOfPlayback()
  {
    PlaybackState = AudioPlaybackState.Finished;
    EndOfPlayback?.Invoke();
  }
}

public sealed class AudioMixer : AudioReader
{
  private const int DefaultChunkFrames = 256;

  // PCM half-range (2^(bits - 1)) and max signed amplitude (2^(bits - 1) - 1)
  private const double Int8HalfRange = 128.0;
  private const double Int8MaxSigned = 127.0;
  private const double Int8InvScale = 1.0 / Int8HalfRange;

  private const double Int16HalfRange = 32768.0;
  private const double Int16MaxSigned = 32767.0;
  private const double Int16InvScale = 1.0 / Int16HalfRange;

  private const double Int24HalfRange = 8388608.0;
  private const double Int24MaxSigned = 8388607.0;
  private const double Int24MaxUnsigned = 16777215.0;
  private const double Int24InvScale = 1.0 / Int24HalfRange;
  private const int Int24SignBit = 0x800000;
  private const int Int24SignExtend = unchecked((int)0xFF000000);

  private const double Int32HalfRange = 2147483648.0;
  private const double Int32MaxSigned = 2147483647.0;
  private const double Int32InvScale = 1.0 / Int32HalfRange;

  private const double Int64HalfRange = 9223372036854775808.0;
  private const double Int64MaxSigned = 9223372036854775807.0;
  private const double Int64InvScale = 1.0 / Int64HalfRange;

  private readonly int ChunkFrames;
  private readonly double[] MixBuffer;
  private byte[] SourceBuffer;

  private ImmutableArray<AudioMixerController> Controllers = [];
  private volatile float volume = 1.0f;
  private bool Disposed;

  public AudioMixer(AudioFormat format, int chunkFrames = DefaultChunkFrames)
  {
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(chunkFrames);

    Format = format;
    ChunkFrames = chunkFrames;
    MixBuffer = new double[chunkFrames * format.Channels];
    SourceBuffer = new byte[chunkFrames * format.BytesPerFrame];
  }

  public override AudioFormat Format { get; }
  public override bool HasLength => false;
  public override bool CanRead => !Disposed;
  public override bool CanSeek => false;
  public override long Length => throw new NotSupportedException();
  public override long Position
  {
    get => throw new NotSupportedException();
    set => throw new NotSupportedException();
  }

  public float Volume
  {
    get => volume;
    set
    {
      ArgumentOutOfRangeException.ThrowIfNegative(value);
      volume = value;
    }
  }

  public int ControllerCount => Controllers.Length;

  public AudioMixerController Add(IAudioSource source, float volume = 1.0f, AudioPlaybackState initialState = AudioPlaybackState.Paused)
  {
    return Add(source.SampleStream, source.Format, volume, initialState);
  }

  public AudioMixerController Add(Stream stream, AudioFormat format, float volume = 1.0f, AudioPlaybackState initialState = AudioPlaybackState.Paused)
  {
    ObjectDisposedException.ThrowIf(Disposed, this);

    var controller = new AudioMixerController(stream, format, Format, volume, initialState);
    ImmutableArray<AudioMixerController> current = Controllers;
    controller.Index = current.Length;
    ImmutableInterlocked.InterlockedExchange(ref Controllers, current.Add(controller));
    return controller;
  }

  public bool Remove(AudioMixerController controller)
  {
    ImmutableArray<AudioMixerController> current = Controllers;
    int index = controller.Index;
    if ((uint)index >= (uint)current.Length || !ReferenceEquals(current[index], controller))
    {
      return false;
    }

    RemoveAt(current, index);
    return true;
  }

  public bool Remove(IAudioSource source)
  {
    return Remove(source.SampleStream);
  }

  public bool Remove(Stream stream)
  {
    ImmutableArray<AudioMixerController> current = Controllers;
    for (int i = 0; i < current.Length; i++)
    {
      if (ReferenceEquals(current[i].Stream, stream))
      {
        RemoveAt(current, i);
        return true;
      }
    }

    return false;
  }

  public void Clear()
  {
    ImmutableArray<AudioMixerController> current = Controllers;
    for (int i = 0; i < current.Length; i++)
    {
      current[i].Index = -1;
    }
    ImmutableInterlocked.InterlockedExchange(ref Controllers, []);
  }

  private void RemoveAt(ImmutableArray<AudioMixerController> current, int index)
  {
    int lastIndex = current.Length - 1;
    current[index].Index = -1;

    if (lastIndex == 0)
    {
      ImmutableInterlocked.InterlockedExchange(ref Controllers, []);
      return;
    }

    var next = new AudioMixerController[lastIndex];
    current.AsSpan(0, lastIndex).CopyTo(next);
    if (index < lastIndex)
    {
      AudioMixerController moved = current[lastIndex];
      next[index] = moved;
      moved.Index = index;
    }

    ImmutableInterlocked.InterlockedExchange(
      ref Controllers,
      ImmutableCollectionsMarshal.AsImmutableArray(next)
    );
  }

  public override long Seek(long offset, SeekOrigin origin)
    => throw new NotSupportedException();

  public override int Read(Span<byte> buffer)
  {
    ObjectDisposedException.ThrowIf(Disposed, this);

    int outChannels = Format.Channels;
    int bytesPerFrame = Format.BytesPerFrame;
    int totalFrames = buffer.Length / bytesPerFrame;
    if (totalFrames == 0)
    {
      return 0;
    }

    int usableBytes = totalFrames * bytesPerFrame;
    ImmutableArray<AudioMixerController> snapshot = Controllers;
    float masterVolume = volume;

    if (snapshot.IsEmpty || masterVolume == 0f)
    {
      FillSilence(buffer.Slice(0, usableBytes), Format.SampleFormat);
      return usableBytes;
    }

    int framesWritten = 0;
    while (framesWritten < totalFrames)
    {
      int chunkFrames = Math.Min(totalFrames - framesWritten, ChunkFrames);
      Span<double> mixSlice = MixBuffer.AsSpan(0, chunkFrames * outChannels);
      Span<byte> outSlice = buffer.Slice(framesWritten * bytesPerFrame, chunkFrames * bytesPerFrame);
      bool anyActive = false;

      for (int i = 0; i < snapshot.Length; i++)
      {
        AudioMixerController controller = snapshot[i];
        controller.ApplyPendingSeek();

        if (controller.PlaybackState != AudioPlaybackState.Playing)
        {
          continue;
        }

        if (!anyActive)
        {
          mixSlice.Clear();
          anyActive = true;
        }

        double gain = controller.Muted ? 0.0 : controller.Volume;
        if (controller.Format.FrameRate == Format.FrameRate)
        {
          MixSameRate(controller, mixSlice, chunkFrames, outChannels, gain);
        }
        else
        {
          MixResampled(controller, mixSlice, chunkFrames, outChannels, gain);
        }

        controller.UpdateCurrentFrame();
      }

      if (anyActive)
      {
        EncodeSamples(mixSlice, outSlice, Format.SampleFormat, masterVolume);
      }
      else
      {
        FillSilence(outSlice, Format.SampleFormat);
      }

      framesWritten += chunkFrames;
    }

    return usableBytes;
  }

  private Span<byte> GetSourceBuffer(int requiredBytes)
  {
    if (SourceBuffer.Length < requiredBytes)
    {
      SourceBuffer = new byte[requiredBytes];
    }
    return SourceBuffer.AsSpan(0, requiredBytes);
  }

  private void MixSameRate(AudioMixerController controller, Span<double> mixSlice, int chunkFrames, int outChannels, double gain)
  {
    AudioFormat srcFormat = controller.Format;
    int srcBytesPerFrame = srcFormat.BytesPerFrame;
    int srcChannels = srcFormat.Channels;

    Span<byte> srcBuf = GetSourceBuffer(chunkFrames * srcBytesPerFrame);
    int bytesRead = controller.Stream.ReadAtLeast(srcBuf, srcBuf.Length, throwOnEndOfStream: false);
    int framesRead = bytesRead / srcBytesPerFrame;

    if (framesRead > 0 && gain > 0.0)
    {
      if (srcChannels == outChannels && srcFormat.SampleFormat == AudioSampleFormat.Single)
      {
        ReadOnlySpan<float> samples = MemoryMarshal.Cast<byte, float>(srcBuf.Slice(0, framesRead * srcBytesPerFrame));
        for (int i = 0; i < samples.Length; i++)
        {
          mixSlice[i] += samples[i] * gain;
        }
      }
      else if (srcChannels == outChannels && srcFormat.SampleFormat == AudioSampleFormat.Int16)
      {
        ReadOnlySpan<short> samples = MemoryMarshal.Cast<byte, short>(srcBuf.Slice(0, framesRead * srcBytesPerFrame));
        double scale = Int16InvScale * gain;
        for (int i = 0; i < samples.Length; i++)
        {
          mixSlice[i] += samples[i] * scale;
        }
      }
      else
      {
        for (int f = 0; f < framesRead; f++)
        {
          ReadOnlySpan<byte> srcFrame = srcBuf.Slice(f * srcBytesPerFrame, srcBytesPerFrame);
          Span<double> dstFrame = mixSlice.Slice(f * outChannels, outChannels);
          AccumulateFrame(srcFrame, srcFormat.SampleFormat, srcChannels, dstFrame, gain);
        }
      }
    }

    if (bytesRead < srcBuf.Length)
    {
      controller.NotifyEndOfPlayback();
    }
  }

  private void MixResampled(AudioMixerController controller, Span<double> mixSlice, int chunkFrames, int outChannels, double gain)
  {
    AudioFormat srcFormat = controller.Format;
    int srcBytesPerFrame = srcFormat.BytesPerFrame;
    int srcChannels = srcFormat.Channels;
    double step = (double)srcFormat.FrameRate / Format.FrameRate;

    // Unconsumed frames (0..2) from the previous chunk sit at the start of SourceBuffer so interpolation stays seamless.
    int carriedFrames = controller.CarriedFrames;
    int maxSrcIndex = (int)Math.Floor(controller.Phase + (chunkFrames - 1) * step) + 1;
    int framesToRead = Math.Max(0, maxSrcIndex + 1 - carriedFrames);

    Span<byte> srcBuf = GetSourceBuffer((carriedFrames + framesToRead) * srcBytesPerFrame);
    if (carriedFrames > 0)
    {
      controller.CarriedBytes.AsSpan(0, carriedFrames * srcBytesPerFrame).CopyTo(srcBuf);
    }

    int bytesRead = 0;
    if (framesToRead > 0)
    {
      Span<byte> readSlice = srcBuf.Slice(carriedFrames * srcBytesPerFrame, framesToRead * srcBytesPerFrame);
      bytesRead = controller.Stream.ReadAtLeast(readSlice, readSlice.Length, throwOnEndOfStream: false);
    }
    int totalSrcFrames = carriedFrames + bytesRead / srcBytesPerFrame;

    if (totalSrcFrames == 0)
    {
      controller.CarriedFrames = 0;
      controller.Phase = 0.0;
      controller.NotifyEndOfPlayback();
      return;
    }

    double phase = controller.Phase;
    for (int f = 0; f < chunkFrames; f++)
    {
      int idx0 = (int)phase;
      if (idx0 >= totalSrcFrames)
      {
        controller.CarriedFrames = 0;
        controller.Phase = 0.0;
        controller.NotifyEndOfPlayback();
        return;
      }

      int idx1 = Math.Min(idx0 + 1, totalSrcFrames - 1);
      if (gain > 0.0)
      {
        double t = phase - idx0;
        ReadOnlySpan<byte> f0 = srcBuf.Slice(idx0 * srcBytesPerFrame, srcBytesPerFrame);
        ReadOnlySpan<byte> f1 = srcBuf.Slice(idx1 * srcBytesPerFrame, srcBytesPerFrame);
        Span<double> dstFrame = mixSlice.Slice(f * outChannels, outChannels);
        AccumulateInterpolatedFrame(f0, f1, t, srcFormat.SampleFormat, srcChannels, dstFrame, gain);
      }

      phase += step;
    }

    int consumed = (int)phase;
    int remaining = totalSrcFrames - consumed;
    if (remaining <= 0)
    {
      controller.CarriedFrames = 0;
      controller.Phase = 0.0;
      controller.NotifyEndOfPlayback();
      return;
    }

    srcBuf.Slice(consumed * srcBytesPerFrame, remaining * srcBytesPerFrame).CopyTo(controller.CarriedBytes!);
    controller.CarriedFrames = remaining;
    controller.Phase = phase - consumed;
  }

  private static void AccumulateFrame(ReadOnlySpan<byte> srcFrame, AudioSampleFormat srcFormat, int srcChannels, Span<double> dstFrame, double gain)
  {
    int dstChannels = dstFrame.Length;

    if (srcChannels == dstChannels)
    {
      for (int c = 0; c < dstChannels; c++)
      {
        dstFrame[c] += ReadSample(srcFrame, c, srcFormat) * gain;
      }
    }
    else if (srcChannels == 1)
    {
      double s = ReadSample(srcFrame, 0, srcFormat) * gain;
      for (int c = 0; c < dstChannels; c++)
      {
        dstFrame[c] += s;
      }
    }
    else if (dstChannels == 1)
    {
      double sum = 0.0;
      for (int c = 0; c < srcChannels; c++)
      {
        sum += ReadSample(srcFrame, c, srcFormat);
      }
      dstFrame[0] += (sum / srcChannels) * gain;
    }
    else
    {
      int count = Math.Min(srcChannels, dstChannels);
      for (int c = 0; c < count; c++)
      {
        dstFrame[c] += ReadSample(srcFrame, c, srcFormat) * gain;
      }
    }
  }

  private static void AccumulateInterpolatedFrame(
    ReadOnlySpan<byte> f0,
    ReadOnlySpan<byte> f1,
    double t,
    AudioSampleFormat srcFormat,
    int srcChannels,
    Span<double> dstFrame,
    double gain
  )
  {
    int dstChannels = dstFrame.Length;

    if (srcChannels == dstChannels)
    {
      for (int c = 0; c < dstChannels; c++)
      {
        double s0 = ReadSample(f0, c, srcFormat);
        double s1 = ReadSample(f1, c, srcFormat);
        dstFrame[c] += (s0 + (s1 - s0) * t) * gain;
      }
    }
    else if (srcChannels == 1)
    {
      double s0 = ReadSample(f0, 0, srcFormat);
      double s1 = ReadSample(f1, 0, srcFormat);
      double s = (s0 + (s1 - s0) * t) * gain;
      for (int c = 0; c < dstChannels; c++)
      {
        dstFrame[c] += s;
      }
    }
    else if (dstChannels == 1)
    {
      double sum = 0.0;
      for (int c = 0; c < srcChannels; c++)
      {
        double s0 = ReadSample(f0, c, srcFormat);
        double s1 = ReadSample(f1, c, srcFormat);
        sum += s0 + (s1 - s0) * t;
      }
      dstFrame[0] += (sum / srcChannels) * gain;
    }
    else
    {
      int count = Math.Min(srcChannels, dstChannels);
      for (int c = 0; c < count; c++)
      {
        double s0 = ReadSample(f0, c, srcFormat);
        double s1 = ReadSample(f1, c, srcFormat);
        dstFrame[c] += (s0 + (s1 - s0) * t) * gain;
      }
    }
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static double ReadSample(ReadOnlySpan<byte> frame, int channel, AudioSampleFormat format)
  {
    switch (format)
    {
      case AudioSampleFormat.Single:
        return MemoryMarshal.Cast<byte, float>(frame)[channel];
      case AudioSampleFormat.Double:
        return MemoryMarshal.Cast<byte, double>(frame)[channel];
      case AudioSampleFormat.Int16:
        return MemoryMarshal.Cast<byte, short>(frame)[channel] * Int16InvScale;
      case AudioSampleFormat.UInt16:
        return (MemoryMarshal.Cast<byte, ushort>(frame)[channel] - Int16HalfRange) * Int16InvScale;
      case AudioSampleFormat.Byte:
        return (frame[channel] - Int8HalfRange) * Int8InvScale;
      case AudioSampleFormat.SByte:
        return MemoryMarshal.Cast<byte, sbyte>(frame)[channel] * Int8InvScale;
      case AudioSampleFormat.Int24:
        {
          int b = channel * 3;
          int raw = frame[b] | (frame[b + 1] << 8) | (frame[b + 2] << 16);
          if ((raw & Int24SignBit) != 0)
          {
            raw |= Int24SignExtend;
          }
          return raw * Int24InvScale;
        }
      case AudioSampleFormat.UInt24:
        {
          int b = channel * 3;
          int raw = frame[b] | (frame[b + 1] << 8) | (frame[b + 2] << 16);
          return (raw - Int24HalfRange) * Int24InvScale;
        }
      case AudioSampleFormat.Int32:
        return MemoryMarshal.Cast<byte, int>(frame)[channel] * Int32InvScale;
      case AudioSampleFormat.UInt32:
        return (MemoryMarshal.Cast<byte, uint>(frame)[channel] - Int32HalfRange) * Int32InvScale;
      case AudioSampleFormat.Int64:
        return MemoryMarshal.Cast<byte, long>(frame)[channel] * Int64InvScale;
      case AudioSampleFormat.UInt64:
        return (MemoryMarshal.Cast<byte, ulong>(frame)[channel] - Int64HalfRange) * Int64InvScale;
      default:
        throw new NotSupportedException($"Unsupported AudioSampleFormat: {format}");
    }
  }

  private static void FillSilence(Span<byte> buffer, AudioSampleFormat format)
  {
    switch (format)
    {
      case AudioSampleFormat.Byte:
        buffer.Fill((byte)Int8HalfRange);
        break;
      case AudioSampleFormat.UInt16:
        MemoryMarshal.Cast<byte, ushort>(buffer).Fill((ushort)Int16HalfRange);
        break;
      case AudioSampleFormat.UInt24:
        for (int i = 0; i < buffer.Length; i += 3)
        {
          buffer[i] = 0x00;
          buffer[i + 1] = 0x00;
          buffer[i + 2] = (byte)Int8HalfRange;
        }
        break;
      case AudioSampleFormat.UInt32:
        MemoryMarshal.Cast<byte, uint>(buffer).Fill((uint)Int32HalfRange);
        break;
      case AudioSampleFormat.UInt64:
        MemoryMarshal.Cast<byte, ulong>(buffer).Fill((ulong)Int64HalfRange);
        break;
      default:
        buffer.Clear();
        break;
    }
  }

  private static void EncodeSamples(ReadOnlySpan<double> src, Span<byte> dst, AudioSampleFormat format, double masterGain)
  {
    switch (format)
    {
      case AudioSampleFormat.Single:
        {
          Span<float> output = MemoryMarshal.Cast<byte, float>(dst);
          for (int i = 0; i < src.Length; i++)
          {
            output[i] = (float)Math.Clamp(src[i] * masterGain, -1.0, 1.0);
          }
          break;
        }
      case AudioSampleFormat.Double:
        {
          Span<double> output = MemoryMarshal.Cast<byte, double>(dst);
          for (int i = 0; i < src.Length; i++)
          {
            output[i] = Math.Clamp(src[i] * masterGain, -1.0, 1.0);
          }
          break;
        }
      case AudioSampleFormat.Int16:
        {
          Span<short> output = MemoryMarshal.Cast<byte, short>(dst);
          for (int i = 0; i < src.Length; i++)
          {
            double v = Math.Clamp(src[i] * masterGain, -1.0, 1.0);
            output[i] = (short)Math.Clamp(Math.Round(v * Int16MaxSigned), short.MinValue, short.MaxValue);
          }
          break;
        }
      case AudioSampleFormat.UInt16:
        {
          Span<ushort> output = MemoryMarshal.Cast<byte, ushort>(dst);
          for (int i = 0; i < src.Length; i++)
          {
            double v = Math.Clamp(src[i] * masterGain, -1.0, 1.0);
            output[i] = (ushort)Math.Clamp(Math.Round(v * Int16MaxSigned + Int16HalfRange), ushort.MinValue, ushort.MaxValue);
          }
          break;
        }
      case AudioSampleFormat.Byte:
        {
          for (int i = 0; i < src.Length; i++)
          {
            double v = Math.Clamp(src[i] * masterGain, -1.0, 1.0);
            dst[i] = (byte)Math.Clamp(Math.Round(v * Int8MaxSigned + Int8HalfRange), byte.MinValue, byte.MaxValue);
          }
          break;
        }
      case AudioSampleFormat.SByte:
        {
          Span<sbyte> output = MemoryMarshal.Cast<byte, sbyte>(dst);
          for (int i = 0; i < src.Length; i++)
          {
            double v = Math.Clamp(src[i] * masterGain, -1.0, 1.0);
            output[i] = (sbyte)Math.Clamp(Math.Round(v * Int8MaxSigned), sbyte.MinValue, sbyte.MaxValue);
          }
          break;
        }
      case AudioSampleFormat.Int24:
        {
          for (int i = 0, b = 0; i < src.Length; i++, b += 3)
          {
            double v = Math.Clamp(src[i] * masterGain, -1.0, 1.0);
            int s = (int)Math.Clamp(Math.Round(v * Int24MaxSigned), -Int24HalfRange, Int24MaxSigned);
            dst[b] = (byte)(s & 0xFF);
            dst[b + 1] = (byte)((s >> 8) & 0xFF);
            dst[b + 2] = (byte)((s >> 16) & 0xFF);
          }
          break;
        }
      case AudioSampleFormat.UInt24:
        {
          for (int i = 0, b = 0; i < src.Length; i++, b += 3)
          {
            double v = Math.Clamp(src[i] * masterGain, -1.0, 1.0);
            int s = (int)Math.Clamp(Math.Round(v * Int24MaxSigned + Int24HalfRange), 0.0, Int24MaxUnsigned);
            dst[b] = (byte)(s & 0xFF);
            dst[b + 1] = (byte)((s >> 8) & 0xFF);
            dst[b + 2] = (byte)((s >> 16) & 0xFF);
          }
          break;
        }
      case AudioSampleFormat.Int32:
        {
          Span<int> output = MemoryMarshal.Cast<byte, int>(dst);
          for (int i = 0; i < src.Length; i++)
          {
            double v = Math.Clamp(src[i] * masterGain, -1.0, 1.0);
            output[i] = (int)Math.Clamp(Math.Round(v * Int32MaxSigned), int.MinValue, int.MaxValue);
          }
          break;
        }
      case AudioSampleFormat.UInt32:
        {
          Span<uint> output = MemoryMarshal.Cast<byte, uint>(dst);
          for (int i = 0; i < src.Length; i++)
          {
            double v = Math.Clamp(src[i] * masterGain, -1.0, 1.0);
            output[i] = (uint)Math.Clamp(Math.Round(v * Int32MaxSigned + Int32HalfRange), uint.MinValue, uint.MaxValue);
          }
          break;
        }
      case AudioSampleFormat.Int64:
        {
          Span<long> output = MemoryMarshal.Cast<byte, long>(dst);
          for (int i = 0; i < src.Length; i++)
          {
            double v = Math.Clamp(src[i] * masterGain, -1.0, 1.0);
            output[i] = v >= 1.0 ? long.MaxValue : v <= -1.0 ? long.MinValue : (long)(v * Int64MaxSigned);
          }
          break;
        }
      case AudioSampleFormat.UInt64:
        {
          Span<ulong> output = MemoryMarshal.Cast<byte, ulong>(dst);
          for (int i = 0; i < src.Length; i++)
          {
            double v = Math.Clamp(src[i] * masterGain, -1.0, 1.0);
            output[i] = v >= 1.0 ? ulong.MaxValue : v <= -1.0 ? 0ul : (ulong)(v * Int64MaxSigned + Int64HalfRange);
          }
          break;
        }
      default:
        throw new NotSupportedException($"Unsupported AudioSampleFormat: {format}");
    }
  }

  protected override void Dispose(bool disposing)
  {
    Disposed = true;
    Clear();
    base.Dispose(disposing);
  }
}

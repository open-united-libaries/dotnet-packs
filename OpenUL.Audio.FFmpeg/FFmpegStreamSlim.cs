using System.Diagnostics.CodeAnalysis;
using FFmpeg.AutoGen;

namespace OpenUL.Audio.FFmpeg;

internal class FFmpegStreamSlim : Stream, IAudioSource
{
  private const int IoBufferSize = 65536;
  // private const int AvErrorEof = -1094995501;
  // private const int AvErrorEagain = -11;



  private readonly Stream Source;

  private unsafe AVFormatContext* FormatCtx;
  private unsafe AVIOContext* IOCtx;
  private unsafe AVCodecContext* CodecCtx;
  private unsafe AVPacket* Packet;
  private unsafe AVFrame* Frame;
  private unsafe SwrContext* SwrCtx;
  private unsafe byte* IOBuffer;

  private readonly avio_alloc_context_read_packet ReadCallback;
  private readonly avio_alloc_context_seek SeekCallback;

  private int AudioStreamIndex = -1;
  private readonly AudioFormat NativeFormat;
  private bool Disposed;



  static FFmpegStreamSlim()
  {
    FFmpegLibraryLoader.EnsureInitialized();
  }

  public unsafe FFmpegStreamSlim(Stream source, AudioFormat? format = null)
  {
    if (format is not null && format.Value.SampleLayout != AudioSampleLayout.Interleaved)
    {
      throw new ArgumentException("AudioStream can only produce interleaved sample layouts. Plannar will fail.");
    }
    Source = source;
    ReadCallback = OnRead;
    SeekCallback = OnSeek;

    bool success = false;
    try
    {
      // 1. AVIO buffer + context
      IOBuffer = (byte*)ffmpeg.av_malloc(IoBufferSize);
      if (IOBuffer == null)
      {
        ThrowFFmpeg(nameof(ffmpeg.av_malloc));
      }

      IOCtx = ffmpeg.avio_alloc_context
      (
        buffer: IOBuffer,
        buffer_size: IoBufferSize,
        write_flag: 0,
        opaque: null,
        read_packet: ReadCallback,
        write_packet: null,
        seek: SeekCallback
      );
      if (IOCtx == null)
      {
        ThrowFFmpeg(nameof(ffmpeg.avio_alloc_context));
      }

      // 2. Format context + open input
      FormatCtx = ffmpeg.avformat_alloc_context();
      if (FormatCtx == null)
      {
        ThrowFFmpeg(nameof(ffmpeg.avformat_alloc_context));
      }
      FormatCtx->pb = IOCtx;

      var fmtCtxCopy = FormatCtx;
      ThrowOnError
      (
        ffmpeg.avformat_open_input(&fmtCtxCopy, url: null, fmt: null, options: null),
        nameof(ffmpeg.avformat_open_input)
      );
      FormatCtx = fmtCtxCopy;

      ThrowOnError
      (
        ffmpeg.avformat_find_stream_info(FormatCtx, options: null),
        nameof(ffmpeg.avformat_find_stream_info)
      );

      // 3. Find best audio stream + codec
      AVCodec* codec = null;
      AudioStreamIndex = ffmpeg.av_find_best_stream
      (
        ic: FormatCtx,
        type: AVMediaType.AVMEDIA_TYPE_AUDIO,
        wanted_stream_nb: -1,
        related_stream: -1,
        decoder_ret: &codec,
        flags: 0
      );
      if (AudioStreamIndex < 0)
      {
        ThrowFFmpeg(nameof(ffmpeg.av_find_best_stream));
      }

      // 4. Codec context
      CodecCtx = ffmpeg.avcodec_alloc_context3(codec);
      if (CodecCtx == null)
      {
        ThrowFFmpeg(nameof(ffmpeg.avcodec_alloc_context3));
      }

      AVStream* audioStream = FormatCtx->streams[AudioStreamIndex];
      ThrowOnError
      (
        ffmpeg.avcodec_parameters_to_context(CodecCtx, audioStream->codecpar),
        nameof(ffmpeg.avcodec_parameters_to_context)
      );
      ThrowOnError
      (
        ffmpeg.avcodec_open2(CodecCtx, codec, options: null),
        nameof(ffmpeg.avcodec_open2)
      );

      // 5. Detect native format
      var (sampleFmt, sampleLayout) = MapToAudioFormat(CodecCtx->sample_fmt);
      NativeFormat = new AudioFormat()
      {
        SampleRate = (uint)CodecCtx->sample_rate,
        Channels = (uint)CodecCtx->ch_layout.nb_channels,
        SampleFormat = sampleFmt,
        SampleLayout = sampleLayout,
      };

      // 6. Determine output format (always interleaved)
      Format = format is not null
        ? format.Value with { SampleLayout = AudioSampleLayout.Interleaved }
        : NativeFormat with { SampleLayout = AudioSampleLayout.Interleaved };

      // 7. SwrContext setup
      SetupSwrContext();

      // 8. Packet + frame
      Packet = ffmpeg.av_packet_alloc();
      Frame = ffmpeg.av_frame_alloc();

      // Stream metadata may describe an estimated duration rather than an exact decoded length.
      if (audioStream->duration > 0 && audioStream->time_base.den > 0)
      {
        long frames = ffmpeg.av_rescale_q(audioStream->duration, audioStream->time_base, new AVRational { num = 1, den = (int)Format.SampleRate });
        length = checked(frames * Format.BytesPerSample);
      }
      else if (FormatCtx->duration > 0)
      {
        long frames = ffmpeg.av_rescale_q(FormatCtx->duration, new AVRational { num = 1, den = ffmpeg.AV_TIME_BASE }, new AVRational { num = 1, den = (int)Format.SampleRate });
        length = checked(frames * Format.BytesPerSample);
      }

      success = true;
    }
    finally
    {
      if (!success)
      {
        CleanupFFmpeg();
      }
    }
  }

  ~FFmpegStreamSlim()
  {
    Dispose(false);
  }

  protected override void Dispose(bool disposing)
  {
    if (Disposed)
    {
      return;
    }
    Disposed = true;

    CleanupFFmpeg();

    if (disposing)
    {
      Source.Dispose();
    }

    base.Dispose(disposing);
  }

  private unsafe void CleanupFFmpeg()
  {
    if (SwrCtx != null)
    {
      var p = SwrCtx;
      ffmpeg.swr_free(&p);
      SwrCtx = null;
    }

    if (ConvertedBuffer != null)
    {
      ffmpeg.av_free(ConvertedBuffer);
      ConvertedBuffer = null;
    }

    if (Packet != null)
    {
      ffmpeg.av_packet_unref(Packet);
      var p = Packet;
      ffmpeg.av_packet_free(&p);
      Packet = null;
    }

    if (Frame != null)
    {
      var p = Frame;
      ffmpeg.av_frame_free(&p);
      Frame = null;
    }

    if (CodecCtx != null)
    {
      var p = CodecCtx;
      ffmpeg.avcodec_free_context(&p);
      CodecCtx = null;
    }

    if (FormatCtx != null)
    {
      var p = FormatCtx;
      ffmpeg.avformat_close_input(&p);
      FormatCtx = null;
    }

    // AVIO context and its buffer are NOT freed by avformat_close_input.
    // FFmpeg may have reallocated the buffer, so use ioCtx->buffer.
    if (IOCtx != null)
    {
      ffmpeg.av_free(IOCtx->buffer);
      IOCtx->buffer = null;
      ffmpeg.av_free(IOCtx);
      IOCtx = null;
      IOBuffer = null;
    }
    else if (IOBuffer != null)
    {
      ffmpeg.av_free(IOBuffer);
      IOBuffer = null;
    }
  }



  private unsafe int OnRead(void* opaque, byte* buf, int bufSize)
  {
    int read = Source.Read(new Span<byte>(buf, bufSize));
    return read == 0
      ? ffmpeg.AVERROR_EOF
      : read;
  }

  private unsafe long OnSeek(void* opaque, long offset, int whence)
  {
    if (whence == ffmpeg.AVSEEK_SIZE)
    {
      return Source.CanSeek
        ? Source.Length
        : -1;
    }

    if (!Source.CanSeek)
    {
      return -1;
    }

    SeekOrigin origin = whence switch
    {
      0 => SeekOrigin.Begin,
      1 => SeekOrigin.Current,
      2 => SeekOrigin.End,
      _ => (SeekOrigin)(-1),
    };

    return Source.Seek(offset, origin);
  }



  private static (AudioSampleFormat Format, AudioSampleLayout Layout) MapToAudioFormat(AVSampleFormat avFmt)
  {
    return avFmt switch
    {
      AVSampleFormat.AV_SAMPLE_FMT_U8 => (AudioSampleFormat.Byte, AudioSampleLayout.Interleaved),
      AVSampleFormat.AV_SAMPLE_FMT_U8P => (AudioSampleFormat.Byte, AudioSampleLayout.Planar),
      AVSampleFormat.AV_SAMPLE_FMT_S16 => (AudioSampleFormat.Int16, AudioSampleLayout.Interleaved),
      AVSampleFormat.AV_SAMPLE_FMT_S16P => (AudioSampleFormat.Int16, AudioSampleLayout.Planar),
      AVSampleFormat.AV_SAMPLE_FMT_S32 => (AudioSampleFormat.Int32, AudioSampleLayout.Interleaved),
      AVSampleFormat.AV_SAMPLE_FMT_S32P => (AudioSampleFormat.Int32, AudioSampleLayout.Planar),
      AVSampleFormat.AV_SAMPLE_FMT_S64 => (AudioSampleFormat.Int64, AudioSampleLayout.Interleaved),
      AVSampleFormat.AV_SAMPLE_FMT_S64P => (AudioSampleFormat.Int64, AudioSampleLayout.Planar),
      AVSampleFormat.AV_SAMPLE_FMT_FLT => (AudioSampleFormat.Single, AudioSampleLayout.Interleaved),
      AVSampleFormat.AV_SAMPLE_FMT_FLTP => (AudioSampleFormat.Single, AudioSampleLayout.Planar),
      AVSampleFormat.AV_SAMPLE_FMT_DBL => (AudioSampleFormat.Double, AudioSampleLayout.Interleaved),
      AVSampleFormat.AV_SAMPLE_FMT_DBLP => (AudioSampleFormat.Double, AudioSampleLayout.Planar),
      _ => throw new NotSupportedException($"Unsupported AVSampleFormat: {avFmt}")
    };
  }

  private static AVSampleFormat ToInterleaved(AudioSampleFormat fmt)
  {
    return fmt switch
    {
      AudioSampleFormat.Byte => AVSampleFormat.AV_SAMPLE_FMT_U8,
      AudioSampleFormat.Int16 => AVSampleFormat.AV_SAMPLE_FMT_S16,
      AudioSampleFormat.Int32 => AVSampleFormat.AV_SAMPLE_FMT_S32,
      AudioSampleFormat.Int64 => AVSampleFormat.AV_SAMPLE_FMT_S64,
      AudioSampleFormat.Single => AVSampleFormat.AV_SAMPLE_FMT_FLT,
      AudioSampleFormat.Double => AVSampleFormat.AV_SAMPLE_FMT_DBL,
      _ => throw new NotSupportedException($"Cannot map {fmt} to interleaved AVSampleFormat")
    };
  }



  private unsafe void SetupSwrContext()
  {
    bool needsSwr = false
      || NativeFormat.SampleLayout == AudioSampleLayout.Planar
      || Format.SampleRate != NativeFormat.SampleRate
      || Format.Channels != NativeFormat.Channels
      || Format.SampleFormat != NativeFormat.SampleFormat;

    if (!needsSwr)
    {
      return;
    }

    AVChannelLayout inLayout;
    AVChannelLayout outLayout;
    ffmpeg.av_channel_layout_default(&inLayout, (int)NativeFormat.Channels);
    ffmpeg.av_channel_layout_default(&outLayout, (int)Format.Channels);
    AVSampleFormat outFmt = ToInterleaved(Format.SampleFormat);

    SwrContext* swr = null;
    ThrowOnError
    (
      ffmpeg.swr_alloc_set_opts2
      (
        &swr,
        &outLayout, outFmt, (int)Format.SampleRate,
        &inLayout, CodecCtx->sample_fmt, CodecCtx->sample_rate,
        0, null
      ),
      nameof(ffmpeg.swr_alloc_set_opts2)
    );
    SwrCtx = swr;
    if (SwrCtx == null)
    {
      ThrowFFmpeg(nameof(ffmpeg.swr_alloc_set_opts2));
    }

    ThrowOnError
    (
      ffmpeg.swr_init(SwrCtx),
      nameof(ffmpeg.swr_init)
    );

    // Initial capacity; grows on demand in EnsureConvertedBufferCapacity.
    ConvertedBufferCapacity = 8192;
    int bufferBytes = ConvertedBufferCapacity * (int)Format.BytesPerSample;
    ConvertedBuffer = (byte*)ffmpeg.av_malloc((ulong)bufferBytes);
    if (ConvertedBuffer == null)
    {
      ThrowFFmpeg(nameof(ffmpeg.av_malloc));
    }
  }

  private unsafe void EnsureConvertedBufferCapacity(int requiredSamples)
  {
    if (requiredSamples <= ConvertedBufferCapacity)
    {
      return;
    }

    if (ConvertedBuffer != null)
    {
      ffmpeg.av_free(ConvertedBuffer);
    }

    ConvertedBufferCapacity = requiredSamples;
    int bufferBytes = ConvertedBufferCapacity * (int)Format.BytesPerSample;
    ConvertedBuffer = (byte*)ffmpeg.av_malloc((ulong)bufferBytes);
    if (ConvertedBuffer == null)
    {
      ThrowFFmpeg(nameof(ffmpeg.av_malloc));
    }
  }



  public Stream SampleStream => this;
  public AudioFormat Format { get; }
  public TimeSpan Duration => TimeSpan.FromSeconds((double)Length / (Format.SampleRate * Format.BytesPerSample));
  public TimeSpan CurrentTimestamp => TimeSpan.FromSeconds
  (
    (double)Position / (Format.SampleRate * Format.BytesPerSample)
  );

  public override bool CanRead => !Disposed;
  public override bool CanSeek => Source.CanSeek;
  public override bool CanWrite => false;
  public bool HasLength => length.HasValue;

  private readonly long? length;
  public override long Length
  {
    get
    {
      if (!length.HasValue)
      {
        throw new NotSupportedException("The decoded audio length is unknown.");
      }
      return length.Value;
    }
  }

  private long position;
  public override long Position
  {
    get => position;
    set => Seek(value, SeekOrigin.Begin);
  }

  private int FrameSampleOffset;
  private int FrameSampleCount;
  private bool HasFrame;

  private unsafe byte* ConvertedBuffer;
  private int ConvertedBufferCapacity;

  private bool ReachedEof;
  private bool SentFlushPacket;

  public override int Read(byte[] buffer, int offset, int count)
  {
    return Read(buffer.AsSpan(offset, count));
  }

  public override int Read(Span<byte> buffer)
  {
    ObjectDisposedException.ThrowIf(Disposed, this);

    int blockSize = (int)Format.BytesPerSample;
    int usableLength = (buffer.Length / blockSize) * blockSize;
    if (usableLength == 0)
    {
      return 0;
    }

    int totalBytesWritten = 0;

    while (totalBytesWritten < usableLength)
    {
      // 1. Copy remaining data from the current frame
      if (HasFrame)
      {
        int written = CopyFromCurrentFrame
        (
          buffer.Slice(totalBytesWritten, usableLength - totalBytesWritten)
        );
        totalBytesWritten += written;
        continue;
      }

      if (ReachedEof)
      {
        break;
      }

      // 2. Try to receive another frame (current packet may yield multiple)
      if (TryReceiveFrame())
      {
        continue;
      }

      // 3. If we already sent the flush packet and receive failed, we're done
      if (SentFlushPacket)
      {
        ReachedEof = true;
        break;
      }

      // 4. Read and send next packet to decoder
      if (TryReadAndSendPacket())
      {
        continue;
      }

      // 5. No more packets — send null to drain remaining frames from decoder
      unsafe
      {
        ffmpeg.avcodec_send_packet(CodecCtx, null);
      }
      SentFlushPacket = true;
    }

    position += totalBytesWritten;
    return totalBytesWritten;
  }

  private unsafe bool TryReadAndSendPacket()
  {
    while (true)
    {
      ffmpeg.av_packet_unref(Packet);

      int ret = ffmpeg.av_read_frame(FormatCtx, Packet);
      if (ret < 0)
      {
        return false;
      }

      if (Packet->stream_index != AudioStreamIndex)
      {
        continue;
      }

      ret = ffmpeg.avcodec_send_packet(CodecCtx, Packet);
      return ret >= 0;
    }
  }

  private unsafe bool TryReceiveFrame()
  {
    int ret = ffmpeg.avcodec_receive_frame(CodecCtx, Frame);
    if (ret < 0)
    {
      return false;
    }

    if (SwrCtx != null)
    {
      // Estimate output samples (may differ from input due to resampling).
      int outSamples = (int)ffmpeg.av_rescale_rnd
      (
        Frame->nb_samples,
        (long)Format.SampleRate,
        CodecCtx->sample_rate,
        AVRounding.AV_ROUND_UP
      );
      outSamples += 256;

      EnsureConvertedBufferCapacity(outSamples);

      byte* outBuf = ConvertedBuffer;
      int converted = ffmpeg.swr_convert
      (
        SwrCtx,
        &outBuf, ConvertedBufferCapacity,
        Frame->extended_data, Frame->nb_samples
      );

      if (converted <= 0)
      {
        return false;
      }

      FrameSampleCount = converted;
    }
    else
    {
      FrameSampleCount = Frame->nb_samples;
    }

    FrameSampleOffset = 0;
    HasFrame = FrameSampleCount > 0;
    return HasFrame;
  }

  private unsafe int CopyFromCurrentFrame(Span<byte> buffer)
  {
    int blockSize = (int)Format.BytesPerSample;
    int samplesAvailable = FrameSampleCount - FrameSampleOffset;
    int samplesRequested = buffer.Length / blockSize;
    int samplesToCopy = Math.Min(samplesAvailable, samplesRequested);

    if (samplesToCopy <= 0)
    {
      return 0;
    }

    int bytesToCopy = samplesToCopy * blockSize;
    int srcByteOffset = FrameSampleOffset * blockSize;

    // SwrContext path reads from the converted buffer; native path reads directly from the frame.
    byte* src = SwrCtx != null
      ? ConvertedBuffer + srcByteOffset
      : Frame->data[0] + srcByteOffset;

    new ReadOnlySpan<byte>(src, bytesToCopy).CopyTo(buffer);

    FrameSampleOffset += samplesToCopy;
    if (FrameSampleOffset >= FrameSampleCount)
    {
      HasFrame = false;
    }

    return bytesToCopy;
  }



  public override long Seek(long offset, SeekOrigin origin = SeekOrigin.Begin)
  {
    ObjectDisposedException.ThrowIf(Disposed, this);

    if (!CanSeek)
    {
      throw new NotSupportedException("Source stream does not support seeking");
    }

    int blockSize = (int)Format.BytesPerSample;

    long targetByte = origin switch
    {
      SeekOrigin.Begin => offset,
      SeekOrigin.Current => position + offset,
      SeekOrigin.End => Length + offset,
      _ => throw new ArgumentOutOfRangeException(nameof(origin))
    };

    // Snap down to block boundary.
    targetByte = Math.Max(0, targetByte);
    targetByte = (targetByte / blockSize) * blockSize;

    long sampleIndex = targetByte / blockSize;

    unsafe
    {
      AVStream* audioStream = FormatCtx->streams[AudioStreamIndex];

      long timestamp = ffmpeg.av_rescale_q
      (
        sampleIndex,
        new AVRational() { num = 1, den = (int)Format.SampleRate },
        audioStream->time_base
      );

      int ret = ffmpeg.av_seek_frame
      (
        FormatCtx,
        AudioStreamIndex,
        timestamp,
        ffmpeg.AVSEEK_FLAG_BACKWARD
      );
      ThrowOnError(ret, nameof(ffmpeg.av_seek_frame));

      ffmpeg.avcodec_flush_buffers(CodecCtx);
    }

    HasFrame = false;
    FrameSampleOffset = 0;
    FrameSampleCount = 0;
    ReachedEof = false;
    SentFlushPacket = false;
    position = targetByte;

    return position;
  }

  public long Seek(TimeSpan timestamp, SeekOrigin origin = SeekOrigin.Begin)
  {
    long sampleIndex = origin == SeekOrigin.Begin
      ? (long)(timestamp.TotalSeconds * Format.SampleRate)
      : (long)((Duration - timestamp).TotalSeconds * Format.SampleRate);
    long byteOffset = sampleIndex * (long)Format.BytesPerSample;
    return Seek(byteOffset, SeekOrigin.Begin);
  }



  public override void Write(byte[] buffer, int offset, int count)
  {
    throw new NotSupportedException();
  }

  public override void SetLength(long value)
  {
    throw new NotSupportedException();
  }

  public override void Flush()
  {
  }



  [DoesNotReturn]
  private static void ThrowFFmpeg([ConstantExpected] string methodName)
  {
    throw new InvalidOperationException($"FFmpeg error in <{methodName}>");
  }

  private static unsafe void ThrowOnError(int errorCode, [ConstantExpected] string methodName)
  {
    if (errorCode < 0)
    {
      Span<byte> msg = stackalloc byte[1024];
      fixed (byte* p = msg)
      {
        ffmpeg.av_strerror(errorCode, p, 1024);
      }
      throw new InvalidOperationException
      (
        $"FFmpeg error in <{methodName}>: {System.Text.Encoding.UTF8.GetString(msg).TrimEnd('\0')} ({errorCode})"
      );
    }
  }

}

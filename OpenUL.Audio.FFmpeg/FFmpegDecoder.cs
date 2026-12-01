using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using FFmpeg.AutoGen;
using OpenUL.Assets;

namespace OpenUL.Audio.FFmpeg;

public class FFmpegDecoder : AudioReader, IStreamingAsset
{
  private const int IoBufferSize = 65536;
  private const int SeekPrerollSeconds = 1;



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
  private readonly bool NativeIsPlanar;
  private readonly bool LeaveOpen;
  private bool Disposed;



  static FFmpegDecoder()
  {
    FFmpegLibraryLoader.EnsureInitialized();
  }

  public FFmpegDecoder(Stream source, AudioFormat? format = null)
  : this(source, new FFmpegLoadOptions { Format = format })
  { }

  public unsafe FFmpegDecoder(Stream source, FFmpegLoadOptions options)
  {
    if (!Enum.IsDefined(options.LengthMode))
    {
      throw new ArgumentOutOfRangeException(nameof(options));
    }
    if (options.LengthMode == FFmpegLengthMode.Measure && !source.CanSeek)
    {
      throw new NotSupportedException("Measuring audio length requires a seekable source stream.");
    }
    AudioFormat? format = options.Format;
    Source = source;
    LeaveOpen = options.LeaveOpen;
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

      AVStream* audioStream = FormatCtx->streams[AudioStreamIndex];
      CodecCtx = OpenDecoder(audioStream, codec);

      // 5. Detect native format
      var (sampleFmt, isPlanar) = MapToAudioFormat(CodecCtx->sample_fmt);
      NativeIsPlanar = isPlanar;
      NativeFormat = new AudioFormat(
        CodecCtx->sample_rate,
        CodecCtx->ch_layout.nb_channels,
        sampleFmt
      );

      // 6. Determine output format
      Format = format ?? NativeFormat;

      // 7. SwrContext setup
      SetupSwrContext();

      // 8. Packet + frame
      Packet = ffmpeg.av_packet_alloc();
      if (Packet == null)
      {
        ThrowFFmpeg(nameof(ffmpeg.av_packet_alloc));
      }
      Frame = ffmpeg.av_frame_alloc();
      if (Frame == null)
      {
        ThrowFFmpeg(nameof(ffmpeg.av_frame_alloc));
      }

      // Stream metadata may describe an estimated duration rather than an exact decoded length.
      if (audioStream->duration > 0 && audioStream->time_base.den > 0)
      {
        long frames = ffmpeg.av_rescale_q(audioStream->duration, audioStream->time_base, new AVRational { num = 1, den = (int)Format.FrameRate });
        length = checked(frames * Format.BytesPerFrame);
      }
      else if (FormatCtx->duration > 0)
      {
        long frames = ffmpeg.av_rescale_q(FormatCtx->duration, new AVRational { num = 1, den = ffmpeg.AV_TIME_BASE }, new AVRational { num = 1, den = (int)Format.FrameRate });
        length = checked(frames * Format.BytesPerFrame);
      }

      if (options.LengthMode == FFmpegLengthMode.Measure)
      {
        Seek(0, SeekOrigin.End);
        Seek(0, SeekOrigin.Begin);
      }

      success = true;
    }
    finally
    {
      if (!success)
      {
        CleanupFFmpeg();
        ReturnConvertedBuffer();
      }
    }
  }

  private static unsafe AVCodecContext* OpenDecoder(AVStream* stream, AVCodec* codec)
  {
    AVCodecContext* context = ffmpeg.avcodec_alloc_context3(codec);
    if (context == null)
    {
      ThrowFFmpeg(nameof(ffmpeg.avcodec_alloc_context3));
    }
    try
    {
      ThrowOnError(ffmpeg.avcodec_parameters_to_context(context, stream->codecpar), nameof(ffmpeg.avcodec_parameters_to_context));
      context->pkt_timebase = stream->time_base;
      ThrowOnError(ffmpeg.avcodec_open2(context, codec, null), nameof(ffmpeg.avcodec_open2));
      return context;
    }
    catch
    {
      ffmpeg.avcodec_free_context(&context);
      throw;
    }
  }

  ~FFmpegDecoder()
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
      ReturnConvertedBuffer();
      if (!LeaveOpen)
      {
        Source.Dispose();
      }
    }

    base.Dispose(disposing);
  }

  private void ReturnConvertedBuffer()
  {
    if (ConvertedBuffer is not null)
    {
      ArrayPool<byte>.Shared.Return(ConvertedBuffer);
      ConvertedBuffer = null;
      ConvertedBufferCapacity = 0;
    }
  }

  private unsafe void CleanupFFmpeg()
  {
    if (SwrCtx != null)
    {
      var p = SwrCtx;
      ffmpeg.swr_free(&p);
      SwrCtx = null;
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
    try
    {
      int read = Source.Read(new Span<byte>(buf, bufSize));
      return read == 0
        ? ffmpeg.AVERROR_EOF
        : read;
    }
    catch
    {
      return ffmpeg.AVERROR_UNKNOWN;
    }
  }

  private unsafe long OnSeek(void* opaque, long offset, int whence)
  {
    try
    {
      if ((whence & ffmpeg.AVSEEK_SIZE) != 0)
      {
        return Source.CanSeek
          ? Source.Length
          : -1;
      }

      if (!Source.CanSeek)
      {
        return -1;
      }

      SeekOrigin origin;
      switch (whence & ~ffmpeg.AVSEEK_FORCE)
      {
        case 0:
          origin = SeekOrigin.Begin;
          break;
        case 1:
          origin = SeekOrigin.Current;
          break;
        case 2:
          origin = SeekOrigin.End;
          break;
        default:
          return -1;
      }

      return Source.Seek(offset, origin);
    }
    catch
    {
      return -1;
    }
  }



  private static (AudioSampleFormat Format, bool IsPlanar) MapToAudioFormat(AVSampleFormat avFmt)
  {
    return avFmt switch
    {
      AVSampleFormat.AV_SAMPLE_FMT_U8 => (AudioSampleFormat.Byte, false),
      AVSampleFormat.AV_SAMPLE_FMT_U8P => (AudioSampleFormat.Byte, true),
      AVSampleFormat.AV_SAMPLE_FMT_S16 => (AudioSampleFormat.Int16, false),
      AVSampleFormat.AV_SAMPLE_FMT_S16P => (AudioSampleFormat.Int16, true),
      AVSampleFormat.AV_SAMPLE_FMT_S32 => (AudioSampleFormat.Int32, false),
      AVSampleFormat.AV_SAMPLE_FMT_S32P => (AudioSampleFormat.Int32, true),
      AVSampleFormat.AV_SAMPLE_FMT_S64 => (AudioSampleFormat.Int64, false),
      AVSampleFormat.AV_SAMPLE_FMT_S64P => (AudioSampleFormat.Int64, true),
      AVSampleFormat.AV_SAMPLE_FMT_FLT => (AudioSampleFormat.Single, false),
      AVSampleFormat.AV_SAMPLE_FMT_FLTP => (AudioSampleFormat.Single, true),
      AVSampleFormat.AV_SAMPLE_FMT_DBL => (AudioSampleFormat.Double, false),
      AVSampleFormat.AV_SAMPLE_FMT_DBLP => (AudioSampleFormat.Double, true),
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
      || NativeIsPlanar
      || Format.FrameRate != NativeFormat.FrameRate
      || Format.Channels != NativeFormat.Channels
      || Format.SampleFormat != NativeFormat.SampleFormat;

    if (!needsSwr)
    {
      return;
    }

    AVChannelLayout inLayout;
    AVChannelLayout outLayout;
    ffmpeg.av_channel_layout_default(&inLayout, NativeFormat.Channels);
    ffmpeg.av_channel_layout_default(&outLayout, Format.Channels);
    AVSampleFormat outFmt = ToInterleaved(Format.SampleFormat);

    SwrContext* swr = null;
    ThrowOnError
    (
      ffmpeg.swr_alloc_set_opts2
      (
        &swr,
        &outLayout, outFmt, Format.FrameRate,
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
    EnsureConvertedBufferCapacity(8192);
  }

  private void EnsureConvertedBufferCapacity(int requiredSamples)
  {
    if (requiredSamples <= ConvertedBufferCapacity)
    {
      return;
    }

    int requiredBytes = checked(requiredSamples * Format.BytesPerFrame);
    byte[] newBuffer = ArrayPool<byte>.Shared.Rent(requiredBytes);
    if (ConvertedBuffer is not null)
    {
      ArrayPool<byte>.Shared.Return(ConvertedBuffer);
    }

    ConvertedBuffer = newBuffer;
    ConvertedBufferCapacity = ConvertedBuffer.Length / Format.BytesPerFrame;
  }



  public override AudioFormat Format { get; }

  public override bool CanRead => !Disposed;
  public override bool CanSeek => Source.CanSeek;
  public override bool HasLength => length.HasValue;
  public bool IsLengthExact { get; private set; }

  private long? length;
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

  private int FrameByteOffset;
  private int FrameSampleCount;
  private bool HasFrame;

  private byte[]? ConvertedBuffer;
  private int ConvertedBufferCapacity;

  private bool ReachedEof;
  private bool AlignAfterSeek;
  private long TimelineOrigin = ffmpeg.AV_NOPTS_VALUE;
  private bool ObservedFirstFrame;
  private long? FirstPacketTimestamp;

  public override int Read(Span<byte> buffer)
  {
    ObjectDisposedException.ThrowIf(Disposed, this);

    int count = 0;
    while (count < buffer.Length && EnsureFrame())
    {
      int copied = CopyFromCurrentFrame(buffer.Slice(count));
      count += copied;
      position += copied;
    }
    return count;
  }

  private unsafe bool EnsureFrame()
  {
    while (!HasFrame && !ReachedEof)
    {
      int result = ffmpeg.avcodec_receive_frame(CodecCtx, Frame);
      if (result >= 0)
      {
        PrepareFrame();
        continue;
      }
      if (result == ffmpeg.AVERROR_EOF)
      {
        int tail = 0;
        if (SwrCtx != null)
        {
          fixed (byte* output = ConvertedBuffer)
          {
            byte* outPtr = output;
            tail = ffmpeg.swr_convert(SwrCtx, &outPtr, ConvertedBufferCapacity, null, 0);
          }
          ThrowOnError(tail, nameof(ffmpeg.swr_convert));
        }
        FrameSampleCount = tail;
        FrameByteOffset = 0;
        HasFrame = tail > 0;
        ReachedEof = !HasFrame;
        continue;
      }
      if (result != ffmpeg.AVERROR(ffmpeg.EAGAIN))
      {
        ThrowOnError(result, nameof(ffmpeg.avcodec_receive_frame));
      }
      if (!TryReadAndSendPacket())
      {
        ThrowOnError(ffmpeg.avcodec_send_packet(CodecCtx, null), nameof(ffmpeg.avcodec_send_packet));
      }
    }
    return HasFrame;
  }

  private unsafe bool TryReadAndSendPacket()
  {
    while (true)
    {
      ffmpeg.av_packet_unref(Packet);

      int ret = ffmpeg.av_read_frame(FormatCtx, Packet);
      if (ret == ffmpeg.AVERROR_EOF)
      {
        return false;
      }
      ThrowOnError(ret, nameof(ffmpeg.av_read_frame));

      if (Packet->stream_index != AudioStreamIndex)
      {
        continue;
      }

      FirstPacketTimestamp ??= Packet->dts == ffmpeg.AV_NOPTS_VALUE ? Packet->pts : Packet->dts;
      ret = ffmpeg.avcodec_send_packet(CodecCtx, Packet);
      ThrowOnError(ret, nameof(ffmpeg.avcodec_send_packet));
      return true;
    }
  }

  private unsafe void PrepareFrame()
  {
    long timestamp = Frame->best_effort_timestamp;
    if (!ObservedFirstFrame)
    {
      TimelineOrigin = timestamp;
      ObservedFirstFrame = true;
    }
    if (AlignAfterSeek)
    {
      AlignOutput(timestamp);
      AlignAfterSeek = false;
    }
    if (SwrCtx != null)
    {
      // Estimate output samples (may differ from input due to resampling).
      int outSamples = (int)ffmpeg.av_rescale_rnd
      (
        Frame->nb_samples,
        (long)Format.FrameRate,
        CodecCtx->sample_rate,
        AVRounding.AV_ROUND_UP
      );
      outSamples += 256;

      EnsureConvertedBufferCapacity(outSamples);

      int converted;
      fixed (byte* output = ConvertedBuffer)
      {
        byte* outBuf = output;
        converted = ffmpeg.swr_convert
        (
          SwrCtx,
          &outBuf, ConvertedBufferCapacity,
          Frame->extended_data, Frame->nb_samples
        );
      }

      ThrowOnError(converted, nameof(ffmpeg.swr_convert));

      FrameSampleCount = converted;
    }
    else
    {
      FrameSampleCount = Frame->nb_samples;
    }

    FrameByteOffset = 0;
    HasFrame = FrameSampleCount > 0;
  }

  private unsafe int CopyFromCurrentFrame(Span<byte> buffer)
  {
    int frameBytes = checked(FrameSampleCount * Format.BytesPerFrame);
    int bytesToCopy = Math.Min(frameBytes - FrameByteOffset, buffer.Length);

    ReadOnlySpan<byte> src = SwrCtx != null
      ? ConvertedBuffer.AsSpan(FrameByteOffset, bytesToCopy)
      : new ReadOnlySpan<byte>(Frame->data[0] + FrameByteOffset, bytesToCopy);

    src.CopyTo(buffer);
    FrameByteOffset += bytesToCopy;
    if (FrameByteOffset >= frameBytes)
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

    if (origin == SeekOrigin.End && offset == 0)
    {
      if (!ObservedFirstFrame)
      {
        EnsureFrame();
      }
      RestartAtBeginning();
      while (EnsureFrame())
      {
        int frameBytes = checked(FrameSampleCount * Format.BytesPerFrame);
        position = checked(position + frameBytes - FrameByteOffset);
        HasFrame = false;
      }
      length = position;
      IsLengthExact = true;
      return position;
    }

    long targetByte = origin switch
    {
      SeekOrigin.Begin => offset,
      SeekOrigin.Current => checked(position + offset),
      SeekOrigin.End => checked(Length + offset),
      _ => throw new ArgumentOutOfRangeException(nameof(origin))
    };
    if (targetByte < 0)
    {
      throw new IOException("Cannot seek before the beginning of the stream.");
    }

    if (targetByte == position)
    {
      return position;
    }
    if (!ObservedFirstFrame)
    {
      EnsureFrame();
    }
    long targetFrame = targetByte / Format.BytesPerFrame;
    // Leave a second of decoder history for overlap, bit reservoirs and resampling.
    long anchor = Math.Max(0, targetFrame - (long)SeekPrerollSeconds * Format.FrameRate);
    if (anchor == 0 || TimelineOrigin == ffmpeg.AV_NOPTS_VALUE || !TrySeekNear(anchor, targetByte))
    {
      RestartAtBeginning();
    }
    while (position < targetByte)
    {
      if (!EnsureFrame())
      {
        throw new IOException("Cannot seek beyond the decoded audio.");
      }
      int frameBytes = checked(FrameSampleCount * Format.BytesPerFrame);
      int skip = (int)Math.Min(targetByte - position, frameBytes - FrameByteOffset);
      FrameByteOffset += skip;
      position += skip;
      HasFrame = FrameByteOffset < frameBytes;
    }
    return position;
  }

  private unsafe bool TrySeekNear(long anchor, long targetByte)
  {
    AVStream* stream = FormatCtx->streams[AudioStreamIndex];
    if ((long)stream->time_base.num * CodecCtx->sample_rate > stream->time_base.den)
    {
      // This clock cannot identify the first decoded sample unambiguously.
      return false;
    }
    AVRational outputClock = new()
    {
      num = 1,
      den = Format.FrameRate
    };
    long timestamp = checked(TimelineOrigin + ffmpeg.av_rescale_q(anchor, outputClock, stream->time_base));
    if (ffmpeg.av_seek_frame(FormatCtx, AudioStreamIndex, timestamp, ffmpeg.AVSEEK_FLAG_BACKWARD) < 0)
    {
      return false;
    }
    ResetDecoder();
    AlignAfterSeek = true;
    return EnsureFrame() && position >= 0 && position <= targetByte;
  }

  private unsafe void AlignOutput(long timestamp)
  {
    position = -1;
    if (timestamp == ffmpeg.AV_NOPTS_VALUE || timestamp < TimelineOrigin)
    {
      return;
    }
    AVStream* stream = FormatCtx->streams[AudioStreamIndex];
    AVRational inputClock = new()
    {
      num = 1,
      den = CodecCtx->sample_rate
    };
    long inputFrame = ffmpeg.av_rescale_q(timestamp - TimelineOrigin, stream->time_base, inputClock);
    long period = CodecCtx->sample_rate / ffmpeg.av_gcd(CodecCtx->sample_rate, Format.FrameRate);
    int prefix = (int)(inputFrame % period);
    if (prefix > 0)
    {
      // Start the filter on the same sample phase as a sequential decode.
      ThrowOnError(ffmpeg.swr_inject_silence(SwrCtx, prefix), nameof(ffmpeg.swr_inject_silence));
    }
    long outputFrame = ffmpeg.av_rescale(inputFrame - prefix, Format.FrameRate, CodecCtx->sample_rate);
    position = checked(outputFrame * Format.BytesPerFrame);
  }

  private unsafe void RestartAtBeginning()
  {
    AVStream* stream = FormatCtx->streams[AudioStreamIndex];
    long start = FirstPacketTimestamp ?? ffmpeg.AV_NOPTS_VALUE;
    if (start == ffmpeg.AV_NOPTS_VALUE)
    {
      start = stream->start_time == ffmpeg.AV_NOPTS_VALUE ? 0 : stream->start_time;
    }
    ThrowOnError(ffmpeg.av_seek_frame(FormatCtx, AudioStreamIndex, start, ffmpeg.AVSEEK_FLAG_BACKWARD), nameof(ffmpeg.av_seek_frame));
    // Recreate the initial codec state, including AAC noise synthesis and priming.
    AVCodecContext* previous = CodecCtx;
    CodecCtx = OpenDecoder(stream, previous->codec);
    ffmpeg.avcodec_free_context(&previous);
    ResetDecoder();
    position = 0;
  }

  private unsafe void ResetDecoder()
  {
    ffmpeg.avcodec_flush_buffers(CodecCtx);
    if (SwrCtx != null)
    {
      ffmpeg.swr_close(SwrCtx);
      ThrowOnError(ffmpeg.swr_init(SwrCtx), nameof(ffmpeg.swr_init));
    }
    AlignAfterSeek = false;
    HasFrame = false;
    ReachedEof = false;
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

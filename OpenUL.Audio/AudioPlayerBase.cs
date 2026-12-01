namespace OpenUL.Audio;

public abstract class AudioPlayerBase : IAudioPlayer
{
  protected readonly int BufferFrameCount;
  protected readonly ManualResetEventSlim WakeGate = new(false);

  protected volatile Stream? PlayingStream;
  protected volatile bool Disposed;

  private long PendingSeekFrame;
  private volatile SeekOrigin PendingSeekOrigin;
  private int HasPendingSeek;

  private volatile AudioPlaybackState playbackState = AudioPlaybackState.Paused;
  private long CachedFrameCount = -1;
  private long CachedCurrentFrame = -1;

  protected AudioPlayerBase(AudioFormat format, int bufferFrameCount)
  {
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bufferFrameCount);

    Format = format;
    BufferFrameCount = bufferFrameCount;
  }

  public AudioFormat Format { get; }
  public event Action? EndOfPlayback;

  public AudioPlaybackState PlaybackState
  {
    get => playbackState;
    set
    {
      ObjectDisposedException.ThrowIf(Disposed, this);
      playbackState = value;
      OnWake();
    }
  }

  public bool HasLoadedStream => PlayingStream != null;

  public bool HasFrameCount => PlayingStream switch
  {
    AudioReader reader => reader.HasLength,
    Stream stream => stream.CanSeek,
    _ => false,
  };

  public bool CanSeek => PlayingStream?.CanSeek ?? false;

  public long FrameCount
  {
    get
    {
      if (!HasLoadedStream)
      {
        throw new InvalidOperationException("No audio stream is currently loaded.");
      }
      return Volatile.Read(ref CachedFrameCount);
    }
  }

  public long CurrentFrame => Volatile.Read(ref CachedCurrentFrame);

  public bool TryLoad(Stream? stream, AudioFormat format)
  {
    ObjectDisposedException.ThrowIf(Disposed, this);

    if (stream is not null && format != Format)
    {
      return false;
    }

    int bytesPerFrame = Format.BytesPerFrame;
    bool canSeek = stream?.CanSeek ?? false;
    bool hasFrameCount = stream switch
    {
      AudioReader reader => reader.HasLength,
      Stream s => s.CanSeek,
      _ => false,
    };

    Volatile.Write(ref CachedFrameCount, hasFrameCount ? stream!.Length / bytesPerFrame : -1);
    Volatile.Write(ref CachedCurrentFrame, canSeek ? stream!.Position / bytesPerFrame : -1);
    Interlocked.Exchange(ref HasPendingSeek, 0);
    PlayingStream = stream;

    if (stream is not null && PlaybackState == AudioPlaybackState.Playing)
    {
      OnWake();
    }

    return true;
  }

  public void Seek(long offsetFrame, SeekOrigin origin = SeekOrigin.Begin)
  {
    ObjectDisposedException.ThrowIf(Disposed, this);

    Volatile.Write(ref PendingSeekFrame, offsetFrame);
    PendingSeekOrigin = origin;
    Interlocked.Exchange(ref HasPendingSeek, 1);
    OnWake();
  }

  protected bool HasPendingSeekRequest => Volatile.Read(ref HasPendingSeek) != 0;

  protected virtual void OnWake()
  {
    WakeGate.Set();
  }

  protected void ApplyPendingSeek(Stream? stream)
  {
    if (Interlocked.Exchange(ref HasPendingSeek, 0) != 0 && stream is { CanSeek: true })
    {
      int bytesPerFrame = Format.BytesPerFrame;
      long offsetFrame = Volatile.Read(ref PendingSeekFrame);
      long newPos = stream.Seek(checked(offsetFrame * bytesPerFrame), PendingSeekOrigin);
      if (ReferenceEquals(PlayingStream, stream))
      {
        Volatile.Write(ref CachedCurrentFrame, newPos / bytesPerFrame);
      }
    }
  }

  protected int ReadChunk(Stream stream, Span<byte> destination)
  {
    int bytesPerFrame = Format.BytesPerFrame;
    int totalRead = stream.ReadAtLeast(destination, destination.Length, throwOnEndOfStream: false);
    if (stream.CanSeek && ReferenceEquals(PlayingStream, stream))
    {
      Volatile.Write(ref CachedCurrentFrame, stream.Position / bytesPerFrame);
    }

    if (totalRead > 0)
    {
      int framesToWrite = (totalRead + bytesPerFrame - 1) / bytesPerFrame;
      int validBytes = framesToWrite * bytesPerFrame;
      if (totalRead < validBytes)
      {
        destination.Slice(totalRead, validBytes - totalRead).Clear();
      }
    }

    return totalRead;
  }

  protected void NotifyEndOfPlayback(Stream stream)
  {
    if (!Disposed && ReferenceEquals(PlayingStream, stream))
    {
      Interlocked.CompareExchange(
        ref playbackState,
        AudioPlaybackState.Finished,
        AudioPlaybackState.Playing
      );

      EndOfPlayback?.Invoke();
    }
  }

  protected void WaitUntilAwake()
  {
    WakeGate.Reset();
    bool skip = Disposed
      || HasPendingSeekRequest
      || (PlaybackState == AudioPlaybackState.Playing && PlayingStream is not null);
    if (!skip)
    {
      WakeGate.Wait();
    }
  }

  protected bool BeginDispose()
  {
    if (Disposed)
    {
      return false;
    }

    Disposed = true;
    playbackState = AudioPlaybackState.Finished;
    OnWake();
    return true;
  }

  public abstract void Dispose();
}

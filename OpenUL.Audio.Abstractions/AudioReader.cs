namespace OpenUL.Audio;

public abstract class AudioReader : Stream, IAudioSource
{
  public abstract AudioFormat Format { get; }

  public Stream SampleStream => this;

  public abstract bool HasLength { get; }

  public long FrameCount => Length / Format.BytesPerFrame;
  public long CurrentFrame => Position / Format.BytesPerFrame;

  public TimeSpan Duration
    => TimeSpan.FromSeconds((double)Length / Format.BytesPerSecond);

  public TimeSpan CurrentTimestamp
    => TimeSpan.FromSeconds((double)Position / Format.BytesPerSecond);

  public long SeekFrame(long frameOffset, SeekOrigin origin = SeekOrigin.Begin)
  {
    long byteOffset = checked(frameOffset * Format.BytesPerFrame);
    return Seek(byteOffset, origin) / Format.BytesPerFrame;
  }

  public long Seek(TimeSpan timestamp, SeekOrigin origin = SeekOrigin.Begin)
  {
    long frameOffset = checked((long)(timestamp.TotalSeconds * Format.FrameRate));
    long byteOffset = checked(frameOffset * Format.BytesPerFrame);
    return Seek(byteOffset, origin);
  }

  public sealed override bool CanWrite => false;

  public sealed override int Read(byte[] buffer, int offset, int count)
  {
    ValidateBufferArguments(buffer, offset, count);
    return Read(buffer.AsSpan(offset, count));
  }

  public abstract override int Read(Span<byte> buffer);

  public sealed override void Write(byte[] buffer, int offset, int count)
    => throw new NotSupportedException();

  public sealed override void Write(ReadOnlySpan<byte> buffer)
    => throw new NotSupportedException();

  public sealed override void SetLength(long value)
    => throw new NotSupportedException();

  public override void Flush() { }
}

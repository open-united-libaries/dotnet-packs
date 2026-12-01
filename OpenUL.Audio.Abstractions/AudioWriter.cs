namespace OpenUL.Audio;

public abstract class AudioWriter : Stream
{
  public abstract AudioFormat Format { get; }

  public sealed override bool CanRead => false;
  public sealed override bool CanSeek => false;
  public override long Length => throw new NotSupportedException();

  public override long Position
  {
    get => throw new NotSupportedException();
    set => throw new NotSupportedException();
  }

  public sealed override int Read(byte[] buffer, int offset, int count)
    => throw new NotSupportedException();

  public sealed override int Read(Span<byte> buffer)
    => throw new NotSupportedException();

  public sealed override long Seek(long offset, SeekOrigin origin)
    => throw new NotSupportedException();

  public sealed override void SetLength(long value)
    => throw new NotSupportedException();

  public sealed override void Write(byte[] buffer, int offset, int count)
  {
    ValidateBufferArguments(buffer, offset, count);
    Write(buffer.AsSpan(offset, count));
  }

  public abstract override void Write(ReadOnlySpan<byte> buffer);
}

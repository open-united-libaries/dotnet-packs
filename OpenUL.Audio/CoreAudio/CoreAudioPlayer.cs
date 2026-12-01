using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace OpenUL.Audio.CoreAudio;

[SupportedOSPlatform("macos")]
public sealed unsafe class CoreAudioPlayer : AudioPlayerBase
{
  private const int RingBufferCount = 3;

  private readonly nint Queue;
  private readonly GCHandle SelfHandle;
  private readonly ConcurrentQueue<nint> FreeBuffers = new();
  private readonly Task PlaybackTask;

  public CoreAudioPlayer(AudioFormat format, int bufferFrameCount = 1024)
    : base(format, bufferFrameCount)
  {
    var asbd = CoreAudioHelpers.ToASBD(format);
    SelfHandle = GCHandle.Alloc(this);

    try
    {
      CoreAudioHelpers.ThrowOnError(
        status: CoreAudioApi.AudioQueueNewOutput(
          inFormat: asbd,
          inCallbackProc: &OnBufferComplete,
          inUserData: GCHandle.ToIntPtr(SelfHandle),
          inCallbackRunLoop: default,
          inCallbackRunLoopMode: default,
          inFlags: default,
          outAQ: out Queue
        ),
        operation: nameof(CoreAudioApi.AudioQueueNewOutput)
      );

      uint bufferBytes = checked((uint)(bufferFrameCount * format.BytesPerFrame));
      for (int i = 0; i < RingBufferCount; i++)
      {
        CoreAudioHelpers.ThrowOnError(
          status: CoreAudioApi.AudioQueueAllocateBuffer(Queue, bufferBytes, out CoreAudioApi.AudioQueueBuffer* buf),
          operation: nameof(CoreAudioApi.AudioQueueAllocateBuffer)
        );
        FreeBuffers.Enqueue((nint)buf);
      }
    }
    catch
    {
      if (Queue != 0)
      {
        CoreAudioApi.AudioQueueDispose(Queue, inImmediate: true);
      }
      if (SelfHandle.IsAllocated)
      {
        SelfHandle.Free();
      }
      WakeGate.Dispose();
      throw;
    }

    PlaybackTask = Task.Run(Run);
  }

  [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
  private static void OnBufferComplete(nint userData, nint queue, CoreAudioApi.AudioQueueBuffer* buffer)
  {
    if (GCHandle.FromIntPtr(userData).Target is CoreAudioPlayer player && !player.Disposed)
    {
      player.FreeBuffers.Enqueue((nint)buffer);
      player.OnWake();
    }
  }

  private void Run()
  {
    int bytesPerFrame = Format.BytesPerFrame;
    int bufferBytes = BufferFrameCount * bytesPerFrame;
    bool started = false;

    while (!Disposed)
    {
      Stream? stream = PlayingStream;
      ApplyPendingSeek(stream);

      if (PlaybackState != AudioPlaybackState.Playing || stream is null)
      {
        if (started)
        {
          CoreAudioApi.AudioQueuePause(Queue);
          started = false;
        }

        WaitUntilAwake();
        continue;
      }

      if (!FreeBuffers.TryDequeue(out nint bufPtr))
      {
        WakeGate.Reset();
        bool skip = Disposed
          || HasPendingSeekRequest
          || !FreeBuffers.IsEmpty
          || PlaybackState != AudioPlaybackState.Playing;
        if (!skip)
        {
          WakeGate.Wait();
        }
        continue;
      }

      var buf = (CoreAudioApi.AudioQueueBuffer*)bufPtr;
      Span<byte> dst = new(buf->AudioData, bufferBytes);
      int totalRead = ReadChunk(stream, dst);

      if (totalRead > 0)
      {
        int framesToWrite = (totalRead + bytesPerFrame - 1) / bytesPerFrame;
        buf->AudioDataByteSize = (uint)(framesToWrite * bytesPerFrame);

        CoreAudioHelpers.ThrowOnError(
          status: CoreAudioApi.AudioQueueEnqueueBuffer(Queue, buf, 0, 0),
          operation: nameof(CoreAudioApi.AudioQueueEnqueueBuffer)
        );

        if (!started)
        {
          CoreAudioHelpers.ThrowOnError(
            status: CoreAudioApi.AudioQueueStart(Queue, 0),
            operation: nameof(CoreAudioApi.AudioQueueStart)
          );
          started = true;
        }
      }
      else
      {
        FreeBuffers.Enqueue(bufPtr);
      }

      if (totalRead < bufferBytes)
      {
        NotifyEndOfPlayback(stream);
      }
    }
  }

  public override void Dispose()
  {
    if (!BeginDispose())
    {
      return;
    }

    try
    {
      CoreAudioApi.AudioQueueStop(Queue, inImmediate: true);
      PlaybackTask.Wait();
    }
    finally
    {
      CoreAudioApi.AudioQueueDispose(Queue, inImmediate: true);
      if (SelfHandle.IsAllocated)
      {
        SelfHandle.Free();
      }
      WakeGate.Dispose();
    }
  }
}

using System.Runtime.Versioning;

namespace OpenUL.Audio.WASAPI;

[SupportedOSPlatform("windows")]
public sealed unsafe class WASAPIPlayer : AudioPlayerBase
{
  private readonly long BufferDurationHns;
  private readonly nint WakeEvent;
  private readonly Task PlaybackTask;
  private readonly ManualResetEventSlim InitDone = new(false);
  private Exception? InitException;

  public WASAPIPlayer(AudioFormat format, int bufferFrameCount = 1024, int latencyUs = 50000)
    : base(format, bufferFrameCount)
  {
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(latencyUs);

    // Validate format eagerly on the caller thread.
    _ = WASAPIHelpers.ToWaveFormat(format);

    BufferDurationHns = Math.Max(latencyUs * 10L, (long)bufferFrameCount * 10_000_000L / format.FrameRate);
    WakeEvent = WASAPIApi.CreateEvent(0, bManualReset: true, bInitialState: false, 0);
    if (WakeEvent == 0)
    {
      throw new Exception("Failed to create WASAPI wake event.");
    }

    PlaybackTask = Task.Run(Run);
    InitDone.Wait();
    InitDone.Dispose();

    if (InitException is not null)
    {
      WASAPIApi.CloseHandle(WakeEvent);
      WakeGate.Dispose();
      throw InitException;
    }
  }

  protected override void OnWake()
  {
    base.OnWake();
    if (WakeEvent != 0)
    {
      WASAPIApi.SetEvent(WakeEvent);
    }
  }

  private void Run()
  {
    IAudioClient? audioClient = null;
    nint audioEvent = 0;
    bool comInitialized = false;
    bool started = false;

    try
    {
      int hr = WASAPIApi.CoInitializeEx(0, WASAPIApi.COINIT_MULTITHREADED);
      if (hr >= 0)
      {
        comInitialized = true;
      }
      else if (hr != WASAPIApi.RPC_E_CHANGED_MODE)
      {
        WASAPIHelpers.ThrowOnError(hr, nameof(WASAPIApi.CoInitializeEx));
      }

      WASAPIHelpers.ThrowOnError(
        hr: WASAPIApi.CoCreateInstance(
          WASAPIApi.CLSID_MMDeviceEnumerator,
          0,
          WASAPIApi.CLSCTX_ALL,
          WASAPIApi.IID_IMMDeviceEnumerator,
          out IMMDeviceEnumerator enumerator),
        operation: nameof(WASAPIApi.CoCreateInstance)
      );

      enumerator.GetDefaultAudioEndpoint(WASAPIApi.eRender, WASAPIApi.eConsole, out IMMDevice device);
      device.Activate(WASAPIApi.IID_IAudioClient, WASAPIApi.CLSCTX_ALL, 0, out nint audioClientPtr);
      audioClient = WASAPIApi.ToCom<IAudioClient>(audioClientPtr);

      var waveFmt = WASAPIHelpers.ToWaveFormat(Format);
      uint flags = 0
        | WASAPIApi.AUDCLNT_STREAMFLAGS_EVENTCALLBACK
        | WASAPIApi.AUDCLNT_STREAMFLAGS_AUTOCONVERTPCM
        | WASAPIApi.AUDCLNT_STREAMFLAGS_SRC_DEFAULT_QUALITY;

      audioClient.Initialize(WASAPIApi.AUDCLNT_SHAREMODE_SHARED, flags, BufferDurationHns, 0, waveFmt, 0);

      audioEvent = WASAPIApi.CreateEvent(0, bManualReset: false, bInitialState: false, 0);
      if (audioEvent == 0)
      {
        throw new Exception("Failed to create WASAPI audio buffer event.");
      }

      audioClient.SetEventHandle(audioEvent);
      audioClient.GetBufferSize(out uint clientBufferFrames);
      audioClient.GetService(WASAPIApi.IID_IAudioRenderClient, out nint renderClientPtr);
      IAudioRenderClient renderClient = WASAPIApi.ToCom<IAudioRenderClient>(renderClientPtr);

      InitDone.Set();

      int bytesPerFrame = Format.BytesPerFrame;
      nint* waitHandles = stackalloc nint[2];
      waitHandles[0] = audioEvent;
      waitHandles[1] = WakeEvent;

      while (!Disposed)
      {
        Stream? stream = PlayingStream;
        ApplyPendingSeek(stream);

        if (PlaybackState != AudioPlaybackState.Playing || stream is null)
        {
          if (started)
          {
            audioClient.Stop();
            started = false;
          }

          WASAPIApi.ResetEvent(WakeEvent);
          WaitUntilAwake();
          continue;
        }

        if (!started)
        {
          audioClient.Start();
          started = true;
        }

        WASAPIApi.ResetEvent(WakeEvent);
        audioClient.GetCurrentPadding(out uint padding);
        uint availableFrames = clientBufferFrames - padding;

        if (availableFrames == 0)
        {
          WASAPIApi.WaitForMultipleObjects(2, waitHandles, bWaitAll: false, WASAPIApi.INFINITE);
          continue;
        }

        uint framesToRequest = Math.Min(availableFrames, (uint)BufferFrameCount);
        renderClient.GetBuffer(framesToRequest, out byte* bufferPtr);

        int requestedBytes = (int)framesToRequest * bytesPerFrame;
        Span<byte> dst = new(bufferPtr, requestedBytes);
        int totalRead = ReadChunk(stream, dst);
        uint framesWritten = (uint)((totalRead + bytesPerFrame - 1) / bytesPerFrame);

        uint releaseFlags = framesWritten == 0
          ? WASAPIApi.AUDCLNT_BUFFERFLAGS_SILENT
          : 0;
        renderClient.ReleaseBuffer(framesWritten, releaseFlags);

        if (totalRead < requestedBytes)
        {
          NotifyEndOfPlayback(stream);
        }
      }
    }
    catch (Exception ex)
    {
      if (!InitDone.IsSet)
      {
        InitException = ex;
        InitDone.Set();
        return;
      }
      throw;
    }
    finally
    {
      if (started && audioClient is not null)
      {
        audioClient.Stop();
      }
      if (audioEvent != 0)
      {
        WASAPIApi.CloseHandle(audioEvent);
      }
      if (comInitialized)
      {
        WASAPIApi.CoUninitialize();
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
      PlaybackTask.Wait();
    }
    finally
    {
      WASAPIApi.CloseHandle(WakeEvent);
      WakeGate.Dispose();
    }
  }
}

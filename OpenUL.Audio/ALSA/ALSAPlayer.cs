using System.Runtime.Versioning;

namespace OpenUL.Audio.ALSA;

[SupportedOSPlatform("linux")]
public sealed class ALSAPlayer : AudioPlayerBase
{
  private readonly IntPtr Pcm;
  private readonly string Device;
  private readonly int Latency;
  private readonly Task PlaybackTask;

  public ALSAPlayer(AudioFormat format, int bufferFrameCount = 1024, string device = "default", int latencyUs = 50000)
    : base(format, bufferFrameCount)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(device);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(latencyUs);

    Device = device;
    Latency = latencyUs;

    int err = ALSAApi.SndPcmOpen(out this.Pcm, this.Device, ALSAApi.SND_PCM_STREAM_PLAYBACK, 0);
    if (err < 0)
    {
      throw new Exception($"Failed to open ALSA audio device \"{this.Device}\"! Error: {err}");
    }

    err = ALSAApi.SndPcmSetParams(
      pcm: this.Pcm,
      format: ALSAHelpers.ToAlsaFormat(format.SampleFormat),
      access: ALSAApi.SND_PCM_ACCESS_RW_INTERLEAVED,
      channels: format.Channels,
      rate: format.FrameRate,
      soft_resample: 1,
      latency: this.Latency
    );
    if (err < 0)
    {
      ALSAApi.SndPcmClose(this.Pcm);
      throw new Exception($"Failed to configure ALSA audio device \"{this.Device}\"! Error: {err}");
    }

    PlaybackTask = Task.Run(Run);
  }

  private void Run()
  {
    int bytesPerFrame = Format.BytesPerFrame;
    int outSize = BufferFrameCount * bytesPerFrame;
    Span<byte> outBuff = stackalloc byte[outSize];

    while (!Disposed)
    {
      Stream? stream = PlayingStream;
      ApplyPendingSeek(stream);

      if (PlaybackState != AudioPlaybackState.Playing || stream is null)
      {
        WaitUntilAwake();
        continue;
      }

      int totalRead = ReadChunk(stream, outBuff);

      if (totalRead > 0)
      {
        int framesToWrite = (totalRead + bytesPerFrame - 1) / bytesPerFrame;
        int frameOffset = 0;

        while (frameOffset < framesToWrite && !Disposed)
        {
          int remainingFrames = framesToWrite - frameOffset;
          Span<byte> slice = outBuff.Slice(frameOffset * bytesPerFrame, remainingFrames * bytesPerFrame);
          int written = ALSAApi.SndPcmWrite(this.Pcm, slice, (ulong)remainingFrames);
          if (written < 0)
          {
            int recovered = ALSAApi.SndPcmRecover(this.Pcm, written, 0);
            if (recovered < 0)
            {
              throw new Exception($"ALSA audio buffer error: {recovered}");
            }
            continue;
          }

          frameOffset += written;
        }
      }

      if (totalRead < outSize)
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
      PlaybackTask.Wait();
    }
    finally
    {
      WakeGate.Dispose();

      int err = ALSAApi.SndPcmDrain(Pcm);
      if (err < 0)
      {
        ALSAApi.SndPcmRecover(this.Pcm, err, 0);
      }
      ALSAApi.SndPcmClose(Pcm);
    }
  }
}

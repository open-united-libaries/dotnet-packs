namespace OpenUL.Audio.FFmpeg;

public readonly struct FFmpegLoadOptions
{
  public AudioFormat? Format { get; init; }
  public FFmpegLengthMode LengthMode { get; init; }
  public bool LeaveOpen { get; init; }
}

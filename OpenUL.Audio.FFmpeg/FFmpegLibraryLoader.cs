using System.Runtime.InteropServices;
using FFmpeg.AutoGen;

namespace OpenUL.Audio.FFmpeg;

internal static class FFmpegLibraryLoader
{
  private static readonly Lock Gate = new();
  private static bool Initialized;

  public static void EnsureInitialized()
  {
    if (Initialized)
    {
      return;
    }
    lock (Gate)
    {
      if (Initialized)
      {
        return;
      }

      string baseDir = AppContext.BaseDirectory;
      string rid = ResolveRid();
      string ridNative = Path.Combine(baseDir, "runtimes", rid, "native");

      ffmpeg.RootPath = Directory.Exists(ridNative)
        ? ridNative
        : baseDir;

      DynamicallyLoadedBindings.Initialize();
      Initialized = true;
      ffmpeg.av_log_set_level(ffmpeg.AV_LOG_QUIET);
    }
  }

  private static string ResolveRid()
  {
    string arch = RuntimeInformation.ProcessArchitecture switch
    {
      Architecture.X64 => "x64",
      Architecture.X86 => "x86",
      Architecture.Arm64 => "arm64",
      Architecture.Arm => "arm",
      _ => throw new PlatformNotSupportedException($"Unsupported architecture: {RuntimeInformation.ProcessArchitecture}")
    };

    if (OperatingSystem.IsWindows())
    {
      return $"win-{arch}";
    }
    if (OperatingSystem.IsMacOS())
    {
      return $"osx-{arch}";
    }
    if (OperatingSystem.IsLinux())
    {
      return $"linux-{arch}";
    }
    throw new PlatformNotSupportedException("Unsupported OS for FFmpeg native loading.");
  }
}

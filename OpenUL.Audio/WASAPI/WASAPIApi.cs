using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Runtime.Versioning;

namespace OpenUL.Audio.WASAPI;

[SupportedOSPlatform("windows")]
[GeneratedComInterface]
[Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
internal partial interface IMMDeviceEnumerator
{
  void EnumAudioEndpoints(int dataFlow, int dwStateMask, out nint ppDevices);
  void GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice ppEndpoint);
}

[SupportedOSPlatform("windows")]
[GeneratedComInterface]
[Guid("D666063F-1587-4E43-81F1-B948E807363F")]
internal partial interface IMMDevice
{
  void Activate(in Guid iid, uint dwClsCtx, nint pActivationParams, out nint ppInterface);
}

[SupportedOSPlatform("windows")]
[GeneratedComInterface]
[Guid("1CB9AD4C-DBFA-4C32-B178-C2F568A703B2")]
internal partial interface IAudioClient
{
  void Initialize(int shareMode, uint streamFlags, long hnsBufferDuration, long hnsPeriodicity, in WASAPIApi.WaveFormatExtensible pFormat, nint audioSessionGuid);
  void GetBufferSize(out uint pNumBufferFrames);
  void GetStreamLatency(out long phnsLatency);
  void GetCurrentPadding(out uint pNumPaddingFrames);
  [PreserveSig]
  int IsFormatSupported(int shareMode, in WASAPIApi.WaveFormatExtensible pFormat, out nint ppClosestMatch);
  void GetMixFormat(out nint ppDeviceFormat);
  void GetDevicePeriod(out long phnsDefaultDevicePeriod, out long phnsMinimumDevicePeriod);
  void Start();
  void Stop();
  void Reset();
  void SetEventHandle(nint eventHandle);
  void GetService(in Guid riid, out nint ppv);
}

[SupportedOSPlatform("windows")]
[GeneratedComInterface]
[Guid("F294ACFC-3146-4483-A7BF-ADDCA7C260E2")]
internal unsafe partial interface IAudioRenderClient
{
  void GetBuffer(uint numFramesRequested, out byte* ppData);
  void ReleaseBuffer(uint numFramesWritten, uint dwFlags);
}

[SupportedOSPlatform("windows")]
internal static unsafe partial class WASAPIApi
{
  public static readonly Guid CLSID_MMDeviceEnumerator = new("BCDE0395-E52F-467C-8E3D-C4579291692E");
  public static readonly Guid IID_IMMDeviceEnumerator = new("A95664D2-9614-4F35-A746-DE8DB63617E6");
  public static readonly Guid IID_IAudioClient = new("1CB9AD4C-DBFA-4C32-B178-C2F568A703B2");
  public static readonly Guid IID_IAudioRenderClient = new("F294ACFC-3146-4483-A7BF-ADDCA7C260E2");

  public static readonly Guid KSDATAFORMAT_SUBTYPE_PCM = new("00000001-0000-0010-8000-00AA00389B71");
  public static readonly Guid KSDATAFORMAT_SUBTYPE_IEEE_FLOAT = new("00000003-0000-0010-8000-00AA00389B71");

  public const uint COINIT_MULTITHREADED = 0x0;
  public const uint CLSCTX_ALL = 23;

  public const int RPC_E_CHANGED_MODE = unchecked((int)0x80010106);

  public const int eRender = 0;
  public const int eConsole = 0;

  public const int AUDCLNT_SHAREMODE_SHARED = 0;
  public const uint AUDCLNT_STREAMFLAGS_EVENTCALLBACK = 0x00040000;
  public const uint AUDCLNT_STREAMFLAGS_AUTOCONVERTPCM = 0x80000000;
  public const uint AUDCLNT_STREAMFLAGS_SRC_DEFAULT_QUALITY = 0x08000000;

  public const uint AUDCLNT_BUFFERFLAGS_SILENT = 0x2;

  public const ushort WAVE_FORMAT_EXTENSIBLE = 0xFFFE;

  public const uint INFINITE = 0xFFFFFFFF;

  [StructLayout(LayoutKind.Sequential, Pack = 1)]
  public struct WaveFormatExtensible
  {
    public ushort FormatTag;
    public ushort Channels;
    public uint SamplesPerSec;
    public uint AvgBytesPerSec;
    public ushort BlockAlign;
    public ushort BitsPerSample;
    public ushort ExtraSize;
    public ushort ValidBitsPerSample;
    public uint ChannelMask;
    public Guid SubFormat;
  }

  [LibraryImport("ole32.dll")]
  public static partial int CoInitializeEx(nint pvReserved, uint dwCoInit);

  [LibraryImport("ole32.dll")]
  public static partial void CoUninitialize();

  [LibraryImport("ole32.dll")]
  public static partial int CoCreateInstance(in Guid rclsid, nint pUnkOuter, uint dwClsContext, in Guid riid, out IMMDeviceEnumerator ppv);

  [LibraryImport("kernel32.dll", EntryPoint = "CreateEventW", SetLastError = true)]
  public static partial nint CreateEvent(nint lpEventAttributes, [MarshalAs(UnmanagedType.Bool)] bool bManualReset, [MarshalAs(UnmanagedType.Bool)] bool bInitialState, nint lpName);

  [LibraryImport("kernel32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static partial bool SetEvent(nint hEvent);

  [LibraryImport("kernel32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static partial bool ResetEvent(nint hEvent);

  [LibraryImport("kernel32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static partial bool CloseHandle(nint hObject);

  [LibraryImport("kernel32.dll", SetLastError = true)]
  public static partial uint WaitForMultipleObjects(uint nCount, nint* lpHandles, [MarshalAs(UnmanagedType.Bool)] bool bWaitAll, uint dwMilliseconds);

  public static T ToCom<T>(nint ptr) where T : class
  {
    try
    {
      return ComInterfaceMarshaller<T>.ConvertToManaged((void*)ptr)
        ?? throw new InvalidOperationException($"Failed to wrap COM pointer as {typeof(T).Name}.");
    }
    finally
    {
      Marshal.Release(ptr);
    }
  }
}

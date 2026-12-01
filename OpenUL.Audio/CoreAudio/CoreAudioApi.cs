using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace OpenUL.Audio.CoreAudio;

[SupportedOSPlatform("macos")]
internal static unsafe partial class CoreAudioApi
{
  public const string LibName = "/System/Library/Frameworks/AudioToolbox.framework/AudioToolbox";

  public const uint kAudioFormatLinearPCM = 0x6C70636D; // 'lpcm'

  public const uint kAudioFormatFlagIsFloat = 1u << 0;
  public const uint kAudioFormatFlagIsBigEndian = 1u << 1;
  public const uint kAudioFormatFlagIsSignedInteger = 1u << 2;
  public const uint kAudioFormatFlagIsPacked = 1u << 3;

  [StructLayout(LayoutKind.Sequential)]
  public struct AudioStreamBasicDescription
  {
    public double SampleRate;
    public uint FormatID;
    public uint FormatFlags;
    public uint BytesPerPacket;
    public uint FramesPerPacket;
    public uint BytesPerFrame;
    public uint ChannelsPerFrame;
    public uint BitsPerChannel;
    public uint Reserved;
  }

  [StructLayout(LayoutKind.Sequential)]
  public struct AudioQueueBuffer
  {
    public uint AudioDataBytesCapacity;
    public byte* AudioData;
    public uint AudioDataByteSize;
    public nint UserData;
    public uint PacketDescriptionCapacity;
    public nint PacketDescriptions;
    public uint PacketDescriptionCount;
  }

  [LibraryImport(LibName)]
  public static partial int AudioQueueNewOutput(
    in AudioStreamBasicDescription inFormat,
    delegate* unmanaged[Cdecl]<nint, nint, AudioQueueBuffer*, void> inCallbackProc,
    nint inUserData,
    nint inCallbackRunLoop,
    nint inCallbackRunLoopMode,
    uint inFlags,
    out nint outAQ
  );

  [LibraryImport(LibName)]
  public static partial int AudioQueueAllocateBuffer(nint inAQ, uint inBufferByteSize, out AudioQueueBuffer* outBuffer);

  [LibraryImport(LibName)]
  public static partial int AudioQueueEnqueueBuffer(nint inAQ, AudioQueueBuffer* inBuffer, uint inNumPacketDescs, nint inPacketDescs);

  [LibraryImport(LibName)]
  public static partial int AudioQueueStart(nint inAQ, nint inStartTime);

  [LibraryImport(LibName)]
  public static partial int AudioQueuePause(nint inAQ);

  [LibraryImport(LibName)]
  public static partial int AudioQueueStop(nint inAQ, [MarshalAs(UnmanagedType.U1)] bool inImmediate);

  [LibraryImport(LibName)]
  public static partial int AudioQueueDispose(nint inAQ, [MarshalAs(UnmanagedType.U1)] bool inImmediate);
}

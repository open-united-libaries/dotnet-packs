using System.Runtime.CompilerServices;

namespace OpenUL.VirtualMachine;

public static class ULLRegId
{
  public const byte RegisterCount = 4;
  public const byte RStack = 0x00;
  public const byte RPgIdx = 0x01;
  public const byte RByte = 0x02;
  public const byte RShort = RByte + 2 * sizeof(ulong) / sizeof(byte) * RegisterCount;
  public const byte RInt = RShort + 2 * sizeof(ulong) / sizeof(short) * RegisterCount;
  public const byte RLong = RInt + 2 * sizeof(ulong) / sizeof(long) * RegisterCount;
}
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OpenUL.VirtualMachine;

[StructLayout(LayoutKind.Explicit)]
public struct ULLRegister
{
  [FieldOffset(0)]
  public InlineArray16<byte> Byte;

  [FieldOffset(0)]
  public InlineArray8<short> Short;

  [FieldOffset(0)]
  public InlineArray4<int> Int;

  [FieldOffset(0)]
  public InlineArray2<long> Long;
}
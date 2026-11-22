namespace OpenUL.VirtualMachine;

public static class ULLOpCode
{
  public const byte NoOp = 0x00;
  public const byte RegWrite = 0x01;
  public const byte RegRead = 0x02;

  public const byte Write = 0x03;
  public const byte Read = 0x04; // 
  public const byte Alloc = 0x05; // alloc <reg: size> <>
  public const byte Push = 0x05; // push <reg: src>
  public const byte Pop = 0x06; // pop <reg: dest>

  public const byte Branch = 0x07; // br <reg: cond> <line: true> <line: false>
  public const byte GoTo = 0x08; // goto <line: line>
}
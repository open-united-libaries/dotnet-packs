using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using System.Security.Authentication.ExtendedProtection;
using System.Threading.Channels;

namespace OpenUL.VirtualMachine;

public class ULLMachine
{
  private readonly object ProgramLock = new();
  private ImmutableArray<byte> LoadedProgram;

  private ImmutableArray<byte> ReadProgram()
  {
    lock (ProgramLock)
    {
      return LoadedProgram;
    }
  }

  public void LoadProgram(ImmutableArray<byte> program)
  {
    lock (ProgramLock)
    {
      LoadedProgram = program;
    }
  }

  public Thread Run(int stackSize = 1024 * 1024)
  {
    return new Thread(() => RunCore(stackSize), stackSize + 1024);
  }

  private void RunCore(int stackSize)
  {
    Span<byte> stack = stackalloc byte[stackSize];
    var stackHead = stackSize;
    var program = ReadProgram();
    var registers = new InlineArray4<ULLRegister>();

    for (int i = 0; i < program.Length; i++)
    {
      switch (program[i])
      {
        case ULLOpCode.NoOp:
        default: break;

        case ULLOpCode.Alloc:
          i++;
          switch (program[i])
          {

          }
          break;
      }
    }
  }
}

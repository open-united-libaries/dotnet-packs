using System.Runtime.CompilerServices;

namespace OpenUL.Utility.Unsafe;

unsafe public readonly struct ActionPtr
{
  private readonly delegate*<void> Fn;
  public void Invoke()
  {

  }
}
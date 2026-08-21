using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace OpenULAN.Windowing;

public interface IWindowHandle<TSelf>
  where TSelf : IWindowHandle<TSelf>
{
  static abstract TSelf FromWindowHandle(ulong loWord, ulong hiWord);
  WindowHandle ToWindowHandle();
}

public readonly record struct WindowHandle() : IEquatable<WindowHandle>, IEqualityOperators<WindowHandle, WindowHandle, bool>
{
  private WindowHandle(Type type, ulong lo, ulong hi)
  : this()
  {
    Type = type;
    LoWord = lo;
    HiWord = hi;
  }

  private readonly Type? Type;
  private readonly ulong LoWord;
  private readonly ulong HiWord;
  public bool TryGet<THandle>([NotNullWhen(true)] out THandle? handle)
    where THandle : IWindowHandle<THandle>
  {
    if (typeof(THandle) != Type)
    {
      handle = default;
      return false;
    }
    handle = THandle.FromWindowHandle(LoWord, HiWord);
    return true;
  }

  public static WindowHandle Create<THandle>(ulong loWord, ulong hiWord)
    where THandle : IWindowHandle<THandle>
  {
    return new(typeof(THandle), loWord, hiWord);
  }
}
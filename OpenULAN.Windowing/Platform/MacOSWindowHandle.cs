namespace OpenULAN.Windowing.Platform;

public readonly record struct MacOSWindowHandle : IWindowHandle<MacOSWindowHandle>
{
  public nint Window { get; init; }

  static MacOSWindowHandle Create(nint window)
    => new()
    {
      Window = window,
    };

  static MacOSWindowHandle IWindowHandle<MacOSWindowHandle>.FromWindowHandle(ulong loWord, ulong hiWord)
    => Create((nint)loWord);

  public WindowHandle ToWindowHandle()
    => WindowHandle.Create<MacOSWindowHandle>((ulong)Window, default);
}
namespace OpenULAN.Windowing.Platform;

public readonly record struct X11WindowHandle : IWindowHandle<X11WindowHandle>
{
  public nint Display { get; init; }
  public ulong Window { get; init; }

  static X11WindowHandle Create(nint display, ulong window)
    => new()
    {
      Display = display,
      Window = window,
    };

  static X11WindowHandle IWindowHandle<X11WindowHandle>.FromWindowHandle(ulong loWord, ulong hiWord)
    => Create((nint)loWord, hiWord);

  public WindowHandle ToWindowHandle()
    => WindowHandle.Create<X11WindowHandle>((ulong)Display, Window);
}
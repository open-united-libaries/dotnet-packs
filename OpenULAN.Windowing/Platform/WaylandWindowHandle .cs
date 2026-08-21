namespace OpenULAN.Windowing.Platform;

public readonly record struct WaylandWindowHandle : IWindowHandle<WaylandWindowHandle>
{
  public nint Display { get; init; }
  public nint Surface { get; init; }

  static WaylandWindowHandle Create(nint display, nint window)
    => new()
    {
      Display = display,
      Surface = window,
    };

  static WaylandWindowHandle IWindowHandle<WaylandWindowHandle>.FromWindowHandle(ulong loWord, ulong hiWord)
    => Create((nint)loWord, (nint)hiWord);

  public WindowHandle ToWindowHandle()
    => WindowHandle.Create<WaylandWindowHandle>((ulong)Display, (ulong)Surface);
}
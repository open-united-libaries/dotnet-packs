namespace OpenULAN.Windowing.Platform;

public readonly record struct IOSWindowHandle : IWindowHandle<IOSWindowHandle>
{
  public nint Window { get; init; }
  public nint View { get; init; }

  static IOSWindowHandle Create(nint window, nint view)
    => new()
    {
      Window = window,
      View = view,
    };

  static IOSWindowHandle IWindowHandle<IOSWindowHandle>.FromWindowHandle(ulong loWord, ulong hiWord)
    => Create((nint)loWord, (nint)hiWord);

  public WindowHandle ToWindowHandle()
    => WindowHandle.Create<IOSWindowHandle>((ulong)Window, (ulong)View);
}
namespace OpenULAN.Windowing.Platform;

public readonly record struct Win32WindowHandle : IWindowHandle<Win32WindowHandle>
{
  public nint HWnd { get; init; }
  public nint HInstance { get; init; }

  static Win32WindowHandle Create(nint hWnd, nint hInstance)
    => new()
    {
      HWnd = hWnd,
      HInstance = hInstance,
    };

  static Win32WindowHandle IWindowHandle<Win32WindowHandle>.FromWindowHandle(ulong loWord, ulong hiWord)
    => Create((nint)loWord, (nint)hiWord);

  public WindowHandle ToWindowHandle()
    => WindowHandle.Create<Win32WindowHandle>((ulong)HWnd, (ulong)HInstance);
}
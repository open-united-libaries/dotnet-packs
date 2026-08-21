namespace OpenULAN.Windowing.Platform;

public readonly record struct AndroidWindowHandle : IWindowHandle<AndroidWindowHandle>
{
  public nint NativeWindow { get; init; }

  static AndroidWindowHandle Create(nint nativeWindow)
    => new()
    {
      NativeWindow = nativeWindow,
    };

  static AndroidWindowHandle IWindowHandle<AndroidWindowHandle>.FromWindowHandle(ulong loWord, ulong hiWord)
    => Create((nint)loWord);

  public WindowHandle ToWindowHandle()
    => WindowHandle.Create<AndroidWindowHandle>((ulong)NativeWindow, default);
}
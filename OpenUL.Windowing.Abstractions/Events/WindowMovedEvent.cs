using OpenUL.Drawing;

namespace OpenUL.Windowing.Events;

public readonly record struct WindowMovedEventArgs(int X, int Y)
{
  public PixelPoint Position => new(X, Y);
}

public delegate void WindowMovedEventHandler(WindowMovedEventArgs args);

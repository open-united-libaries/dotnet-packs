using OpenUL.Drawing;

namespace OpenUL.Windowing.Events;

public readonly record struct WindowResizedEventArgs(int Width, int Height)
{
  public PixelSize Size => new(Width, Height);
}

public delegate void WindowResizedEventHandler(WindowResizedEventArgs args);

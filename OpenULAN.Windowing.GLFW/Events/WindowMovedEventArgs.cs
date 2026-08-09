using OpenULAN.Windowing.Desktop.Events;
using OpenULAN.Windowing.Events;

namespace OpenULAN.Windowing.GLFW.Events;

internal sealed class WindowMovedEventArgs : WindowEventArgs, IWindowMovedEventArgs
{
  public (int X, int Y) Position { get; set; }
}
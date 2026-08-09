using OpenULAN.Windowing.Events;

namespace OpenULAN.Windowing.GLFW.Events;

internal sealed class WindowFocusedEventArgs : WindowEventArgs, IWindowFocusedEventArgs
{
  public bool IsFocused { get; set; }
}
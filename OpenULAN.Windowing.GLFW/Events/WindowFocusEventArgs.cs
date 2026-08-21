using OpenULAN.Windowing.Events;

namespace OpenULAN.Windowing.GLFW.Events;

internal sealed class WindowFocusEventArgs : WindowEventArgs, IWindowFocusEventArgs
{
  public bool IsFocused { get; set; }
}
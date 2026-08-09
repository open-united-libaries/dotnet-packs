using OpenULAN.Windowing.Events;

namespace OpenULAN.Windowing.GLFW.Events;

internal sealed class WindowVisibilityEventArgs : WindowEventArgs, IWindowVisibilityEventArgs
{
  public bool IsVisible { get; set; }
}
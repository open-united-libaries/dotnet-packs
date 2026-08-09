using OpenULAN.Windowing.Events;

namespace OpenULAN.Windowing.GLFW.Events;

internal sealed class WindowClosingEventArgs : WindowEventArgs, IWindowClosingEventArgs
{
  public bool Close { get; set; }
}
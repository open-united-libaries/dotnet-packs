using OpenULAN.Windowing.Events;

namespace OpenULAN.Windowing.GLFW.Events;

internal sealed class WindowFocusingEventArgs : WindowEventArgs, IWindowFocusingEventArgs
{
  public bool Focus { get; set; }
}
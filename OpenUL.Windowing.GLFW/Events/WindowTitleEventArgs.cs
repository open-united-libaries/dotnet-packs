using OpenUL.Windowing.Desktop.Events;

namespace OpenUL.Windowing.GLFW.Events;

public sealed class WindowTitleEventArgs : WindowEventArgs, IWindowTitleEventArgs
{
  public string Title { get; set; } = string.Empty;
}
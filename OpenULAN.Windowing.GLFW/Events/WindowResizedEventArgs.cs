using OpenULAN.Windowing.Events;

namespace OpenULAN.Windowing.GLFW.Events;

internal sealed class WindowResizedEventArgs : WindowEventArgs, IWindowResizedEventArgs
{
  public (uint Width, uint Height) Size { get; set; }
}
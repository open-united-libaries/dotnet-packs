using OpenUL.Devices.Events;

namespace OpenUL.Devices;

public interface IMouse : IPointer
{
  CursorMode CursorMode { get; set; }
  bool RawMotion { get; set; }
  bool IsButtonDown(MouseButton button);

  event MouseButtonEventHandler? ButtonDown;
  event MouseButtonEventHandler? ButtonUp;
  event MouseScrollEventHandler? Scrolled;
}

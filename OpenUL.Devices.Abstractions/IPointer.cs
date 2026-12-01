using OpenUL.Devices.Events;

namespace OpenUL.Devices;

public interface IPointer : IDevice
{
  (double X, double Y) Position { get; }
  (double X, double Y) Delta { get; }
  bool IsInside { get; }

  event PointerMoveEventHandler? Moved;
  event PointerHoverEventHandler? HoverChanged;
}

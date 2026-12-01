using OpenUL.Devices.Events;

namespace OpenUL.Devices;

public interface IGamepad : IDevice
{
  bool IsButtonDown(GamepadButton button);
  float GetAxis(GamepadAxis axis);
  void SetVibration(float leftMotor, float rightMotor);

  event GamepadButtonEventHandler? ButtonDown;
  event GamepadButtonEventHandler? ButtonUp;
  event GamepadAxisEventHandler? AxisMoved;
}

using OpenUL.Devices.Events;

namespace OpenUL.Devices;

public interface IKeyboard : IDevice
{
  KeyModifiers Modifiers { get; }
  bool IsKeyDown(Key key);

  event KeyEventHandler? KeyDown;
  event KeyEventHandler? KeyUp;
  event KeyEventHandler? KeyRepeat;
  event TextInputEventHandler? TextInput;
}

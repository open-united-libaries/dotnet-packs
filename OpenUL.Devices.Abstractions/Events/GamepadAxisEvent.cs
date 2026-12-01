namespace OpenUL.Devices.Events;

public readonly record struct GamepadAxisEventArgs(GamepadAxis Axis, float Value, float Delta);

public delegate void GamepadAxisEventHandler(GamepadAxisEventArgs args);

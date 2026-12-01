namespace OpenUL.Devices.Events;

public readonly record struct GamepadButtonEventArgs(GamepadButton Button);

public delegate void GamepadButtonEventHandler(GamepadButtonEventArgs args);

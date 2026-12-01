namespace OpenUL.Devices.Events;

public readonly record struct MouseButtonEventArgs(MouseButton Button, KeyModifiers Modifiers);

public delegate void MouseButtonEventHandler(MouseButtonEventArgs args);

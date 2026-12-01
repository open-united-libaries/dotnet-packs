namespace OpenUL.Devices.Events;

public readonly record struct MouseScrollEventArgs(double OffsetX, double OffsetY);

public delegate void MouseScrollEventHandler(MouseScrollEventArgs args);

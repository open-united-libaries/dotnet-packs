namespace OpenUL.Devices.Events;

public readonly record struct PointerMoveEventArgs(double X, double Y, double DeltaX, double DeltaY);

public delegate void PointerMoveEventHandler(PointerMoveEventArgs args);

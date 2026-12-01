namespace OpenUL.Devices.Events;

public readonly record struct PointerHoverEventArgs(bool IsInside);

public delegate void PointerHoverEventHandler(PointerHoverEventArgs args);

namespace OpenUL.Windowing.Events;

public readonly record struct WindowFocusEventArgs(bool IsFocused);

public delegate void WindowFocusEventHandler(WindowFocusEventArgs args);

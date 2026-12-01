namespace OpenUL.Windowing.Events;

public readonly record struct WindowClosedEventArgs;

public delegate void WindowClosedEventHandler(WindowClosedEventArgs args);

namespace OpenUL.Windowing.Events;

public readonly record struct WindowUpdateEventArgs;

public delegate void WindowUpdateEventHandler(WindowUpdateEventArgs args);

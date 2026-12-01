namespace OpenUL.Windowing.Events;

public readonly record struct WindowTitleEventArgs(string Title);

public delegate void WindowTitleEventHandler(WindowTitleEventArgs args);

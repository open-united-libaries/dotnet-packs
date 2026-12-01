namespace OpenUL.Windowing.Events;

public readonly record struct WindowVisibilityEventArgs(bool IsVisible);

public delegate void WindowVisibilityEventHandler(WindowVisibilityEventArgs args);

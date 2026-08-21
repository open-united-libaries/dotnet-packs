namespace OpenULAN.Windowing.Desktop.Events;

public interface IWindowTitleEventArgs
{
  string Title { get; }
}

public delegate void WindowTitleEventHandler(string title);
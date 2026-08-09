namespace OpenULAN.Windowing.Desktop.Events;

public interface IWindowMovedEventArgs
{
  (int X, int Y) Position { get; }
}
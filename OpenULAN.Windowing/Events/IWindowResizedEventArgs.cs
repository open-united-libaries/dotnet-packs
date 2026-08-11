namespace OpenULAN.Windowing.Events;

public interface IWindowResizedEventArgs
{
  (int Width, int Height) Size { get; }
}
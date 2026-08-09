namespace OpenULAN.Windowing.Events;

public interface IWindowResizedEventArgs
{
  (uint Width, uint Height) Size { get; }
}
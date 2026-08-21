namespace OpenULAN.Windowing.Desktop;

public interface IDesktopWindowingBackend<out TWindowContract> : IWindowingBackend<TWindowContract, DesktopWindowProps>
  where TWindowContract : IDesktopWindow;
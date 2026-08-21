namespace OpenULAN.Windowing.Desktop;

public static class DesktopWindowingBackend
{
  public static IWindowingBackend<IDesktopWindow, DesktopWindowProps> Select
  (params ReadOnlySpan<IWindowingBackend<IDesktopWindow, DesktopWindowProps>> selectionList)
    => WindowingBackend.SelectContract<IDesktopWindow, DesktopWindowProps>(selectionList);


  public static IDesktopWindowingBackend<IDesktopWindow> Select
  (params ReadOnlySpan<IDesktopWindowingBackend<IDesktopWindow>> selectionList)
    => SelectContract(selectionList);


  public static IDesktopWindowingBackend<TWindowContract> SelectContract<TWindowContract>
  (params ReadOnlySpan<IDesktopWindowingBackend<TWindowContract>> selectionList)
    where TWindowContract : IDesktopWindow
  {
    int idx = WindowingBackend.Helpers.GetSuportedBackendIndex(selectionList)
      ?? throw WindowingBackend.Helpers.GetNoBackendException();
    return selectionList[idx];
  }
}
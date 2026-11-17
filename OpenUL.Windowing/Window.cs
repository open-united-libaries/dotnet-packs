using OpenUL.Windowing.Desktop;

namespace OpenUL.Windowing;

public static class Window
{
  public static IWindow OpenDesktop<T>(DesktopWindowProps props)
  where T : IWindowingBackendProvider<IDesktopWindow, DesktopWindowProps>
  {
    return T.Backend.OpenWindow(props);
  }

  public static IWindow OpenDesktop<T>(string title, int width, int height, int? x = null, int? y = null)
  where T : IWindowingBackendProvider<IDesktopWindow, DesktopWindowProps>
  {
    return T.Backend.OpenWindow(new(title, width, height, x, y));
  }

  public static void PollEvents<T>()
  where T : IWindowingBackendProvider<IDesktopWindow, DesktopWindowProps>
  {
    T.Backend.PollEvents();
  }

  public static void CloseAll<T>()
  where T : IWindowingBackendProvider<IDesktopWindow, DesktopWindowProps>
  {
    T.Backend.CloseAll();
  }

  public static void DestroyAll<T>()
  where T : IWindowingBackendProvider<IDesktopWindow, DesktopWindowProps>
  {
    T.Backend.DestroyAll();
  }

  public static void UpdateAllClients<T>()
  where T : IWindowingBackendProvider<IDesktopWindow, DesktopWindowProps>
  {
    T.Backend.UpdateAllClients();
  }

  public static void WaitEvents<T>()
  where T : IWindowingBackendProvider<IDesktopWindow, DesktopWindowProps>
  {
    T.Backend.WaitEvents();
  }
}
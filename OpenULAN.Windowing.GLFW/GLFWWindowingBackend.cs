using OpenULAN.Windowing.Desktop;
using Lib = Silk.NET.GLFW;

namespace OpenULAN.Windowing.GLFW;

public sealed class GLFWWindowingBackend : IWindowingBackend<GLFWWindow, DesktopWindowProps>
{
  private readonly Lib.Glfw Glfw;
  private readonly HashSet<GLFWWindow> OpenWindows = new();
  private GLFWWindowingBackend()
  {
    Glfw = Lib.Glfw.GetApi();
    IsSupported = Glfw.Init();
  }

  public static GLFWWindowingBackend Instance { get; } = new();


  private bool Disposed = false;
  public void Dispose()
  {
    if (Disposed)
    {
      return;
    }

    Disposed = true;
    GC.SuppressFinalize(this);
    foreach (var win in OpenWindows)
    {
      win.Destroy();
    }
    Glfw.Dispose();
  }


  public bool IsSupported { get; private set; }
  public int OpenCount => OpenWindows.Count;


  public GLFWWindow OpenWindow(DesktopWindowProps properties)
  {
    unsafe
    {
      Glfw.WindowHint(Lib.WindowHintClientApi.ClientApi, Lib.ClientApi.NoApi);
      Glfw.WindowHint(Lib.WindowHintBool.Resizable, properties.Resizable);
      Glfw.WindowHint(Lib.WindowHintBool.Focused, properties.Focused);
      Glfw.WindowHint(Lib.WindowHintBool.Visible, properties.Visible);
      var handle = Glfw.CreateWindow(
        (int)properties.Size.Width,
        (int)properties.Size.Height,
        properties.Title ?? string.Empty,
        null,
        null
      );

      if (handle == null)
      {
        Glfw.GetError(out var description);
        int count = 0;
        while (description[count] != 0)
        {
          count++;
        }
        string text = new((sbyte*)description, 0, count);
        throw new Lib.GlfwException(text);
      }

      if (properties.Position is not null)
      {
        var (x, y) = properties.Position.Value;
        Glfw.SetWindowPos(handle, x, y);
      }

      GLFWWindow window = new(this, Glfw, handle, properties);
      OpenWindows.Add(window);
      return window;
    }
  }

  public GLFWWindow OpenWindow()
    => OpenWindow(new() { Size = (800, 600), Title = "Untitled" });

  public void PollEvents()
  {
    Glfw.PollEvents();
  }

  public void WaitEvents()
  {
    Glfw.WaitEvents();
  }

  public void UpdateAll()
  {
    foreach (var win in OpenWindows)
    {
      win.Update();
    }
  }

  public void CloseAll()
  {
    foreach (var win in OpenWindows)
    {
      win.Close();
    }
  }

  public void DestroyAll()
  {
    OpenWindows.Clear();
    foreach (var win in OpenWindows)
    {
      win.Destroy();
    }
  }

  internal void RemoveWindow(GLFWWindow window)
  {
    OpenWindows.Remove(window);
  }

  internal Events.WindowClosedEventArgs ClosedEvent { get; } = new();
  internal Events.WindowClosingEventArgs ClosingEvent { get; } = new();
  internal Events.WindowClosingEventArgs ClosingUserEvent { get; } = new();
  internal Events.WindowFocusedEventArgs FocusedEvent { get; } = new();
  internal Events.WindowFocusingEventArgs FocusingEvent { get; } = new();
  internal Events.WindowRedrawEventArgs RedrawEvent { get; } = new();
  internal Events.WindowResizedEventArgs ResizedEvent { get; } = new();
  internal Events.WindowMovedEventArgs MovedEvent { get; } = new();
  internal Events.WindowVisibilityEventArgs VisibilityEvent { get; } = new();
  internal Events.WindowVisibilityEventArgs VisibilityUserEvent { get; } = new();
  internal Events.WindowTitleEventArgs TitleEvent { get; } = new();
}

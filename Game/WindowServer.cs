using OpenULAN.Windowing;
using OpenULAN.Windowing.Desktop;
using OpenULAN.Windowing.Desktop.Events;
using OpenULAN.Windowing.Events;
using OpenULAN.Windowing.GLFW;

public class WindowServer
{
  private static uint Id = 0;
  public IDesktopWindow Window { get; }
  private IWindowingBackend<IDesktopWindow, DesktopWindowProps> Backend { get; }

  public WindowServer()
  {
    Backend = DesktopWindowingBackend.Select(
      new GLFWWindowingBackend()
    );

    Window = Backend.OpenWindow(new()
    {
      Size = (800, 600),
      Title = $"Server #{Id}",
      Resizable = true,
    });

    Window.Show();
    Window.Event += EventHandler;

    Id++;
  }

  public void Run()
  {
    while (Window.IsOpen)
    {
      Backend.WaitEvents();
      Backend.UpdateWindows();
    }
  }

  private static void EventHandler(WindowEventArgs winArgs)
  {
    switch (winArgs)
    {
      case IWindowResizedEventArgs args:
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(args.Size);
        Console.ResetColor();
        break;

      case IWindowMovedEventArgs args:
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(args.Position);
        Console.ResetColor();
        break;
    }
  }
}
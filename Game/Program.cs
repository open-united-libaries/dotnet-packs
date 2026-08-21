using OpenULAN.Manshell;
using OpenULAN.Manshell.Common;
using OpenULAN.Windowing.Desktop;
using OpenULAN.Windowing.Events;
using OpenULAN.Windowing.GLFW;

namespace Game;

internal static class Program
{
  public static void Main()
  {
    using var backend = DesktopWindowingBackend.Select(
      GLFWWindowingBackend.Instance
    );

    var win = backend.OpenWindow(new()
    {
      Size = (800, 600),
      Title = "Game",
      Resizable = true,
    });

    win.Event += (e) =>
    {
      switch (e)
      {
        case IWindowClosingEventArgs args:
          Console.WriteLine("Window is closing... it should close any minute now");
          return;

        case IWindowClosedEventArgs args:
          Console.WriteLine("Window is closed. done... bye");
          return;
      }
    };

    win.Show();

    ManshellContext context = new();
    context.Assemblies.AddRange(AppDomain.CurrentDomain.GetAssemblies());
    context.AddCmds(Manshell.Common);
    context.SetVar(nameof(backend), backend);
    context.SetVar(nameof(win), win);
    ManshellConsole console = new();
    ManshellRuntime runtime = new(console, context);

    string command = string.Empty;
    using SemaphoreSlim commandReady = new(0, 1);
    using SemaphoreSlim commandDone = new(0, 1);

    var manshell = Task.Run(async () =>
    {
      while (context.Running)
      {
        console.PrintPath();
        command = console.ReadLine();
        commandReady.Release();
        await commandDone.WaitAsync();
      }
    });

    var rendering = Task.Run(() =>
    {
      try
      {
        while (win.Update())
        {
          Thread.Sleep(1000);
        }
      }
      catch (Exception ex)
      {
        Console.WriteLine(ex);
      }
    });

    while (context.Running)
    {
      //backend.UpdateAll();
      backend.PollEvents();
      if (commandReady.Wait(0))
      {
        runtime.Execute(command);
        commandDone.Release();
      }
    }
  }
}
using System.Threading.Channels;
using OpenULAN.Manshell;
using OpenULAN.Manshell.Common;
using OpenULAN.Windowing.Desktop;
using OpenULAN.Windowing.Events;
using OpenULAN.Windowing.GLFW;

namespace Game;

internal static class Program
{
  public static async Task Main()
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

    var channel = Channel.CreateBounded<CommandRequest>(1);

    var manshell = Task.Run(async () =>
    {
      while (context.Running)
      {
        console.PrintPath();
        var command = console.ReadLine();
        CommandRequest request = new() { Command = command, };
        channel.Writer.TryWrite(request);
        await request.Completed.Task;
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
      if (channel.Reader.TryRead(out var request))
      {
        runtime.Execute(request.Command);
        request.Completed.SetResult();
      }
    }

    await manshell;
    await rendering;
  }
}

public readonly struct CommandRequest
{
  public required string Command
  {
    get; init
    {
      field = value;
      Completed = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }
  }
  public TaskCompletionSource Completed { get; private init; }
}
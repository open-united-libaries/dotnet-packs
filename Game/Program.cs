using System.Collections;
using System.Diagnostics.Contracts;
using OpenULAN.Manshell;
using OpenULAN.Manshell.Common;
using OpenULAN.Windowing.Desktop;
using OpenULAN.Windowing.GLFW;
using VB = Microsoft.VisualBasic;

var backend = DesktopWindowingBackend.Select(
  GLFWWindowingBackend.Instance
);

var win = backend.OpenWindow(new()
{
  Size = (800, 600),
  Title = "Game",
  Resizable = true,
});

win.Show();

ManshellContext context = new();
context.Assemblies.AddRange(AppDomain.CurrentDomain.GetAssemblies());
context.AddCmds(Manshell.Standard);
context.SetVar("backend", backend);
context.SetVar("win", win);
ManshellConsole console = new();
ManshellRuntime runtime = new(console, context);
var manshell = Task.Run(() =>
{
  while (context.Running)
  {
    runtime.Execute(console.ReadLine());
  }
});

while (context.Running)
{
  backend.UpdateAll();
  backend.WaitEvents();
  Console.WriteLine("event happened");
}
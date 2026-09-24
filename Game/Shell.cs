using OpenUL.Manshell;
using OpenUL.Manshell.Common;

namespace Game;

public static class Shell
{
  public static void Run((string Name, object? Value)[]? variables = null)
  {
    ManshellConsole console = new();
    ManshellRuntime runtime = new(console);
    runtime.Context.Assemblies.AddRange(AppDomain.CurrentDomain.GetAssemblies());
    runtime.Context.AddCmds(ManshellLib.Common);
    if (variables != null)
    {
      foreach (var var in variables)
      {
        runtime.Context.SetVar(var.Name, var.Value);
      }
    }

    while (runtime.IsRunning)
    {
      console.PrintPath();
      var command = console.ReadLine();
      runtime.Execute(command);
    }
  }
}
using System.Collections;
using System.Runtime.InteropServices;
using OpenUL.Manshell;
using OpenUL.Manshell.Common;

ManshellConsole console = new();
ManshellRuntime runtime = new(console);
runtime.Context.Assemblies.AddRange(AppDomain.CurrentDomain.GetAssemblies());
runtime.Context.AddCmds(ManshellLib.Common);
runtime.Context.AddCmds(ManshellLib.IO);
runtime.Context.AddCmds(ManshellLib.Assembly);

while (runtime.IsRunning)
{
  console.PrintPath();
  var command = console.ReadLine();
  runtime.Execute(command);
}
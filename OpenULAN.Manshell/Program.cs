using System.Collections;
using System.Runtime.InteropServices;
using OpenULAN.Manshell;
using OpenULAN.Manshell.Common;

ManshellContext context = new();
context.Assemblies.AddRange(AppDomain.CurrentDomain.GetAssemblies());
for (int i = 0; i < Manshell.Common.Count; i++)
{
  context.AddCmd(Manshell.Common[i]);
}

ManshellRuntime runtime = new(new ManshellConsole(), context);
while (context.Running)
{
  var line = ConsoleReader.ReadColoredLine();
  runtime.Execute(line);
}

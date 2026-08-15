using System.Collections;
using System.Runtime.InteropServices;
using OpenULAN.Manshell;
using OpenULAN.Manshell.Common;

ManshellContext context = new();
context.Assemblies.AddRange(AppDomain.CurrentDomain.GetAssemblies());
for (int i = 0; i < Manshell.Standard.Count; i++)
{
  context.AddCmd(Manshell.Standard[i]);
}

ManshellRuntime runtime = new(new ManshellConsole(), context);
while (context.Running)
{
  Console.ForegroundColor = ConsoleColor.DarkGray;
  Console.Write(Directory.GetCurrentDirectory());
  Console.ForegroundColor = ConsoleColor.Yellow;
  Console.Write(" >_ ");
  Console.ResetColor();

  var line = ConsoleReader.ReadColoredLine();
  runtime.Execute(line);
}

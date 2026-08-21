using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using VB = Microsoft.VisualBasic;

namespace OpenULAN.Manshell.Common;

public sealed class HelpCmd : ManshellCmd
{
  public override Type[] Args { get; } =
  [
    typeof(ManshellCmd),
  ];
  public override int MinimumArgs => 0;
  public override string[] Names { get; } = ["help", "?"];

  protected override object? OnRun(ManshellContext context, ReadOnlySpan<ManshellArg> args)
  {
    if (args.Length == 0)
    {
      foreach (var cmd in context.Cmds)
      {
        Console.WriteLine(cmd.GetHelp());
      }
      return null;
    }

    var question = args[0].Value as ManshellCmd ?? throw new InvalidOperationException("Expected a Manshell command object");
    Console.WriteLine(question.GetHelp());
    return null;
  }
}
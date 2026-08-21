using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using VB = Microsoft.VisualBasic;

namespace OpenULAN.Manshell.Common;

public sealed class CmdCmd : ManshellCmd
{
  public override Type[] Args { get; } =
  [
    typeof(ManshellCmd),
    typeof(ManshellInfiniteArgs),
  ];
  public override int MinimumArgs => 1;
  public override string[] Names { get; } = ["cmd", "."];

  protected override object? OnRun(ManshellContext context, ReadOnlySpan<ManshellArg> args)
  {
    var cmd = args[0].Value as ManshellCmd ?? throw new InvalidOperationException("Expected a Manshell command");
    cmd.Run(context, args.Slice(1));
    return context.LastResult;
  }

}

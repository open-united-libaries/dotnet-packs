namespace OpenULAN.Manshell.Common;

public sealed class Read_InCmd : ManshellCmd
{
  public override Type[] Args { get; } =
  [
    typeof(ManshellNamedArg),
  ];
  public override string[] Names { get; } = ["read-in"];
  public override int MinimumArgs => 0;

  protected override object? OnRun(ManshellContext context, ReadOnlySpan<ManshellArg> args)
  {
    var line = Console.ReadLine();

    if (args.Length > 0)
    {
      context.SetVar(args[0].Name, line);
      return null;
    }

    return line;
  }
}

namespace OpenULAN.Manshell.Common;

public sealed class Get_DirCmd : ManshellCmd
{
  public override Type[] Args { get; } = [];
  public override string[] Names { get; } = ["get-dir"];
  public override int MinimumArgs => 0;

  protected override object? OnRun(ManshellContext context, ReadOnlySpan<ManshellArg> args)
  {
    return Directory.GetCurrentDirectory();
  }
}

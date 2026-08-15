namespace OpenULAN.Manshell.Common;

public sealed class List_VarsCmd : ManshellCmd
{
  public override Type[] Args { get; } = [];
  public override string[] Names { get; } = ["list-vars"];
  public override int MinimumArgs => 0;

  protected override object? OnRun(ManshellContext context, ReadOnlySpan<ManshellArg> args)
  {
    var names = new List<string>();
    foreach (var pair in context.Vars)
    {
      names.Add($"{pair.Key} = {pair.Value}");
    }
    return names;
  }
}

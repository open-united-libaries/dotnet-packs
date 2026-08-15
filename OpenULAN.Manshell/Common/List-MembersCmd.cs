using System.Reflection;

namespace OpenULAN.Manshell.Common;

public sealed class List_MembersCmd : ManshellCmd
{
  public override Type[] Args { get; } =
  [
    typeof(ManshellAnyArg),
  ];
  public override string[] Names { get; } = ["list-members"];
  public override int MinimumArgs => 1;

  protected override object? OnRun(ManshellContext context, ReadOnlySpan<ManshellArg> args)
  {
    var self = args[0];
    object? obj = context.GetValue(self);


    if (obj == null)
    {
      context.LastException = new NullReferenceException();
      return null;
    }

    Type type = obj as Type ?? obj.GetType();
    var members = new List<string>();

    foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static))
    {
      members.Add($"prop   {prop.PropertyType.Name} {prop.Name}");
    }

    foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static))
    {
      if (method.IsSpecialName)
      {
        continue;
      }
      var paramList = string.Join(", ", method.GetParameters().Select(p => p.ParameterType.Name));
      members.Add($"meth   {method.ReturnType.Name} {method.Name}({paramList})");
    }

    return members;
  }
}

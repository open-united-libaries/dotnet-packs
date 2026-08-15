using System.Reflection;

namespace OpenULAN.Manshell.Common;

public sealed class List_TypesCmd : ManshellCmd
{
  public override Type[] Args { get; } =
  [
    typeof(string),
  ];
  public override string[] Names { get; } = ["list-types"];
  public override int MinimumArgs => 1;

  protected override object? OnRun(ManshellContext context, ReadOnlySpan<ManshellArg> args)
  {
    var fragment = args[0].Value as string ?? "";
    var results = new List<Type>();

    foreach (var asm in context.Assemblies)
    {
      Type?[] types;
      try
      {
        types = asm.GetTypes();
      }
      catch (ReflectionTypeLoadException ex)
      {
        types = ex.Types;
      }

      foreach (var type in types)
      {
        if (type?.FullName?.Contains(fragment, StringComparison.OrdinalIgnoreCase) == true)
        {
          results.Add(type);
        }
      }
    }

    return results;
  }
}

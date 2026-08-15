using System.Reflection;

namespace OpenULAN.Manshell;

public class ManshellContext
{
  public const string LastName = "@";
  public bool Running { get; set; } = true;
  public object? LastResult
  {
    get;
    set
    {
      NamedVars["@"] = value;
      field = value;
    }
  }
  public Exception? LastException { get; set; }

  private readonly Dictionary<string, object?> NamedVarsDict;
  private readonly Dictionary<string, object?>.AlternateLookup<ReadOnlySpan<char>> NamedVars;
  private readonly Dictionary<string, ManshellCmd>.AlternateLookup<ReadOnlySpan<char>> Commands;
  public ManshellContext()
  {
    NamedVarsDict = new Dictionary<string, object?>();
    NamedVars = NamedVarsDict.GetAlternateLookup<ReadOnlySpan<char>>();
    Commands = new Dictionary<string, ManshellCmd>().GetAlternateLookup<ReadOnlySpan<char>>();
  }

  public IReadOnlyDictionary<string, object?> Vars => NamedVarsDict;



  public void SetVar(ReadOnlySpan<char> name, object? value)
  {
    if (name.SequenceEqual(LastName))
    {
      return;
    }
    if (name.IsEmpty)
    {
      return;
    }
    if (value == null)
    {
      NamedVars.Remove(name);
      return;
    }
    NamedVars[name] = value;
  }

  public object? GetVar(ReadOnlySpan<char> name)
  {
    if (name.IsEmpty)
    {
      return null;
    }

    NamedVars.TryGetValue(name, out var value);
    return value;
  }
  public void RemoveVar(ReadOnlySpan<char> name)
  {
    if (name.IsEmpty)
    {
      return;
    }
    NamedVars.Remove(name);
  }

  public List<Assembly> Assemblies { get; } = new();


  public void AddCmd<TCmd>()
    where TCmd : ManshellCmd, new()
  {
    TCmd cmd = new();
    foreach (var name in cmd.Names)
    {
      Commands[name] = cmd;
    }
  }

  public void AddCmd(ManshellCmd cmd)
  {
    foreach (var name in cmd.Names)
    {
      Commands[name] = cmd;
    }
  }

  public void AddCmds(IEnumerable<ManshellCmd> cmds)
  {
    foreach (var cmd in cmds)
    {
      foreach (var name in cmd.Names)
      {
        Commands[name] = cmd;
      }
    }
  }


  public ManshellCmd? GetCmd(ReadOnlySpan<char> name)
  {
    if (name.IsEmpty)
    {
      return null;
    }

    Commands.TryGetValue(name, out var value);
    return value;
  }


  public void RemoveCmd<TCmd>()
    where TCmd : ManshellCmd, new()
  {
    TCmd cmd = new();
    foreach (var name in cmd.Names)
    {
      Commands.Remove(name);
    }
  }

  public void RemoveCmd(ManshellCmd cmd)
  {
    foreach (var name in cmd.Names)
    {
      Commands.Remove(name);
    }
  }

  public object? GetValue(ManshellArg arg)
  {
    return arg.IsName
      ? GetVar(arg.Name)
      : arg.Value;
  }
}
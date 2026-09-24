using System.Reflection;
using System.Text;

namespace OpenUL.Manshell;

public abstract class ManshellCmd
{
  public abstract Type[] Args { get; }
  public abstract string[] Names { get; }
  public abstract int MinimumArgs { get; }

  public void Run(ManshellContext context, ReadOnlySpan<ManshellArg> args)
  {
    if (args.Length > Args.Length)
    {
      context.Throw(new ManshellCmdArgException(this, args.Length, $"Too many arguments"));
      return;
    }
    if (args.Length < MinimumArgs)
    {
      context.Throw(new ManshellCmdArgException(this, -1, $"Too few arguments"));
      return;
    }
    for (int i = 0; i < args.Length; i++)
    {
      var value = args[i].Value;
      if (Args[i] == typeof(object))
      {
        continue;
      }
      if (Args[i] == typeof(ManshellNamedArg) && args[i].IsName)
      {
        continue;
      }
      if (value == null)
      {
        continue;
      }
      if (!Args[i].IsInstanceOfType(value))
      {
        context.Throw(new ManshellCmdArgException(this, i, "Invalid argument type"));
        return;
      }
    }
    try
    {
      context.LastResult = OnRun(context, args);
    }
    catch (Exception ex) when (ex is TargetInvocationException { InnerException: not null } wrapped)
    {
      var inner = wrapped.InnerException;
      if (inner != null)
      {
        context.Throw(inner);
      }
    }
  }

  protected abstract object? OnRun(ManshellContext context, ReadOnlySpan<ManshellArg> args);

  public string GetHelp()
  {
    StringBuilder help = new();
    help.Append(GetType().Name);
    help.Append(":  ");
    for (uint i = 0; i < Names.Length; i++)
    {
      if (i > 0)
      {
        help.Append(" | ");
      }
      help.Append(Names[i]);
    }
    uint a;
    for (a = 0; a < Args.Length; a++)
    {
      if (a == MinimumArgs + 1)
      {
        help.Append(" [");
      }
      help.Append(" <");
      var name = ManshellArg.GetName(Args[a]);
      help.Append(name);
      help.Append('>');
    }
    if (a > MinimumArgs + 1)
    {
      help.Append(" ]");
    }
    return help.ToString();
  }
}
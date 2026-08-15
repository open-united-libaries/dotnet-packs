namespace OpenULAN.Manshell;

public readonly struct ManshellArg
{
  public ManshellArg(object? value)
  {
    Value = value;
    IsName = false;
  }

  public ManshellArg(string name)
  {
    Value = name;
    IsName = true;
  }

  public object? Value { get; }
  public bool IsName { get; }
  public string Name
  {
    get
    {
      if (Value is not string x || IsName == false)
      {
        throw new InvalidOperationException("Arg must be a name");
      }
      return x;
    }
  }
}

public static class ManshellNameArg;
public static class ManshellAnyArg;
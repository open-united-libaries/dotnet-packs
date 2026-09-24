using System.Collections;
using System.IO.Enumeration;
using System.Text;

namespace OpenUL.Manshell;

public class ManshellConsole : IManshellConsole
{
  public TextWriter StdOut => Console.Out;
  public TextReader StdIn => Console.In;

  public void PrintPath()
  {
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.Write(Directory.GetCurrentDirectory());
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write(" >_ ");
    Console.ResetColor();
  }

  public string ReadLine()
  {
    return ConsoleReader.ReadColoredLine();
  }
  public void PrintResult(object? obj)
  {
    Console.ForegroundColor = ConsoleColor.DarkMagenta;
    Console.Write($"{ManshellContext.LastName}");
    Console.ResetColor();
    Console.Write(" = ");
    PrintObjectCore(obj, 0);
  }
  public void PrintException(Exception ex) => PrintExceptionCore(ex);
  private static void PrintObjectCore(object? obj, int indent)
  {
    switch (obj)
    {
      case string: goto default;

      case IEnumerable x:
        PrintEnumerable(x, indent);
        return;

      case Exception x:
        PrintExceptionCore(x);
        return;

      default:
        Console.WriteLine(obj);
        return;
    }
  }

  private static void PrintEnumerableElementPrefix(EnumerablePrefixStyle style, int indent, int index, object? key = null)
  {
    Console.ForegroundColor = ConsoleColor.DarkGray;
    StringBuilder sb = new();
    for (int i = 1; i < indent; i++)
    {
      sb.Append("|   ");
    }
    sb.Append("|- ");
    switch (style)
    {
      default:
      case EnumerablePrefixStyle.Listed:
        Console.Write(sb.ToString());
        break;

      case EnumerablePrefixStyle.Indexed:
        sb.Append("[\u001b[92m");
        sb.Append(index);
        sb.Append("\u001b[90m]: ");
        goto default;

      case EnumerablePrefixStyle.Keyed:
        sb.Append("[\u001b[91m");
        sb.Append(key);
        sb.Append("\u001b[90m]: ");
        goto default;
    }
    Console.ResetColor();
  }

  private enum EnumerablePrefixStyle
  {
    Listed,
    Indexed,
    Keyed,
  }

  private static void PrintEnumerable(IEnumerable enumerable, int indent)
  {
    EnumerablePrefixStyle style = EnumerablePrefixStyle.Listed;

    Console.WriteLine(enumerable.GetType());
    switch (enumerable)
    {
      case IList:
        style = EnumerablePrefixStyle.Indexed;
        goto default;

      case FileSystemEnumerable<string> dir:
        foreach (var entry in dir)
        {
          PrintEnumerableElementPrefix(EnumerablePrefixStyle.Listed, indent + 1, 0, null);
          Console.WriteLine(Path.GetFileName(entry.AsSpan()));
        }
        return;


      case IDictionary dict:
        foreach (var key in dict.Keys)
        {
          PrintEnumerableElementPrefix(EnumerablePrefixStyle.Keyed, indent + 1, 0, key);
          PrintObjectCore(dict[key], indent + 1);
        }
        return;

      default:
        int i = 0;
        foreach (var obj in enumerable)
        {
          PrintEnumerableElementPrefix(style, indent + 1, i, null);
          PrintObjectCore(obj, indent + 1);
          i++;
        }
        return;
    }
  }

  private static void PrintExceptionCore(Exception ex)
  {
    Console.ForegroundColor = ConsoleColor.DarkRed;
    Console.WriteLine(ex.ToString());
    Console.ResetColor();
  }
}

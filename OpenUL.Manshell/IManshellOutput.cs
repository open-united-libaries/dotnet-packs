namespace OpenUL.Manshell;

public interface IManshellConsole
{
  void PrintPath();
  void PrintException(Exception ex);
  void PrintResult(object? obj);
  TextWriter StdOut { get; }
  TextReader StdIn { get; }
}
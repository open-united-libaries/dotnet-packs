namespace OpenULAN.Manshell;

public interface IManshellOutput
{
  void PrintPath();
  void PrintException(Exception ex);
  void PrintResult(object? obj);
}
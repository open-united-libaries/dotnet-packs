namespace OpenULAN.Manshell;

public interface IManshellOutput
{
  void PrintException(Exception ex);
  void PrintResult(object? obj);
}
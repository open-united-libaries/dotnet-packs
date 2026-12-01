namespace OpenUL.Devices;

public interface IDevice
{
  string Name { get; }
  bool IsConnected { get; }
}

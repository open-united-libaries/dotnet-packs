namespace OpenUL.Devices;

public class DeviceException : Exception
{
  public DeviceException() { }
  public DeviceException(string message) : base(message) { }
  public DeviceException(string message, IDevice? device)
  : base(
    device == null
      ? $"Device instance is null: {message}"
      : $"Device {device.Name} ({(device.IsConnected ? "connected" : "not connected")}): {message}"
  )
  { }
  public DeviceException(string message, Exception inner) : base(message, inner) { }
}
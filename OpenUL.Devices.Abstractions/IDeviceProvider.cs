using System.Collections;

namespace OpenUL.Devices;

public interface IDeviceProvider : IDisposable
{
  bool IsSupported { get; }
  IReadOnlyList<IDevice> Devices { get; }

  event Action<IDevice>? DeviceConnected;
  event Action<IDevice>? DeviceDisconnected;

  void Poll() { }
}

public static class DeviceProviderExtensions
{
  public static TDevice? GetFirstDevice<TDevice>(this IDeviceProvider provider)
  where TDevice : class, IDevice
  {
    var devices = provider.Devices;
    for (int i = 0; i < devices.Count; i++)
    {
      if (devices[i] is TDevice match)
      {
        return match;
      }
    }
    return null;
  }

  public static DeviceEnumerable<TDevice> GetAllDevices<TDevice>(this IDeviceProvider provider)
  where TDevice : class, IDevice
  {
    return new DeviceEnumerable<TDevice>(provider.Devices);
  }
}

public readonly struct DeviceEnumerable<TDevice> : IEnumerable<TDevice>
where TDevice : class, IDevice
{
  private readonly IReadOnlyList<IDevice> Devices;
  public DeviceEnumerable(IReadOnlyList<IDevice> devices) => Devices = devices;
  public Enumerator GetEnumerator() => new Enumerator(Devices);

  IEnumerator<TDevice> IEnumerable<TDevice>.GetEnumerator() => GetEnumerator();
  IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();


  public struct Enumerator : IEnumerator<TDevice>
  {
    private readonly IReadOnlyList<IDevice> Devices;
    private int Index;

    public Enumerator(IReadOnlyList<IDevice> devices)
    {
      Devices = devices;
      Index = -1;
      current = null!;
    }

    private TDevice current;
    public readonly TDevice Current => current;

    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
      while (++Index < Devices.Count)
      {
        if (Devices[Index] is TDevice match)
        {
          current = match;
          return true;
        }
      }
      return false;
    }

    public void Reset()
    {
      Index = -1;
    }

    public void Dispose()
    {
    }
  }
}
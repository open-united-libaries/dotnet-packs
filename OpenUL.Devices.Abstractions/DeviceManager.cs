namespace OpenUL.Devices;

public sealed class DeviceManager : IDeviceProvider
{
  private readonly List<IDeviceProvider> Providers = [];
  private readonly List<IDevice> AllDevices = [];
  private bool Disposed;

  public bool IsSupported => true;
  public IReadOnlyList<IDevice> Devices => AllDevices;

  public event Action<IDevice>? DeviceConnected;
  public event Action<IDevice>? DeviceDisconnected;

  public void Add(IDeviceProvider provider)
  {
    ObjectDisposedException.ThrowIf(Disposed, this);
    if (!provider.IsSupported || Providers.Contains(provider))
    {
      return;
    }

    Providers.Add(provider);
    provider.DeviceConnected += OnProviderDeviceConnected;
    provider.DeviceDisconnected += OnProviderDeviceDisconnected;

    var existing = provider.Devices;
    for (int i = 0; i < existing.Count; i++)
    {
      IDevice device = existing[i];
      AllDevices.Add(device);
      DeviceConnected?.Invoke(device);
    }
  }

  public bool Remove(IDeviceProvider provider)
  {
    int index = Providers.IndexOf(provider);
    if (index < 0)
    {
      return false;
    }

    Providers.RemoveAt(index);
    provider.DeviceConnected -= OnProviderDeviceConnected;
    provider.DeviceDisconnected -= OnProviderDeviceDisconnected;

    var existing = provider.Devices;
    for (int i = 0; i < existing.Count; i++)
    {
      IDevice device = existing[i];
      if (AllDevices.Remove(device))
      {
        DeviceDisconnected?.Invoke(device);
      }
    }

    return true;
  }

  public void Poll()
  {
    ObjectDisposedException.ThrowIf(Disposed, this);
    for (int i = 0; i < Providers.Count; i++)
    {
      Providers[i].Poll();
    }
  }

  private void OnProviderDeviceConnected(IDevice device)
  {
    AllDevices.Add(device);
    DeviceConnected?.Invoke(device);
  }

  private void OnProviderDeviceDisconnected(IDevice device)
  {
    if (AllDevices.Remove(device))
    {
      DeviceDisconnected?.Invoke(device);
    }
  }

  public void Dispose()
  {
    if (Disposed)
    {
      return;
    }
    Disposed = true;

    for (int i = 0; i < Providers.Count; i++)
    {
      IDeviceProvider provider = Providers[i];
      provider.DeviceConnected -= OnProviderDeviceConnected;
      provider.DeviceDisconnected -= OnProviderDeviceDisconnected;
    }

    Providers.Clear();
    AllDevices.Clear();
  }
}

namespace OpenUL.Devices;

public static class DeviceProvider
{
  public static IDeviceProvider Select(params ReadOnlySpan<IDeviceProvider> candidates)
  {
    for (int i = 0; i < candidates.Length; i++)
    {
      if (candidates[i].IsSupported)
      {
        return candidates[i];
      }
    }
    throw new NotSupportedException("No device provider provided is supported on this platform.");
  }

  public static bool TrySelect(out IDeviceProvider? provider, params ReadOnlySpan<IDeviceProvider> candidates)
  {
    for (int i = 0; i < candidates.Length; i++)
    {
      if (candidates[i].IsSupported)
      {
        provider = candidates[i];
        return true;
      }
    }
    provider = null;
    return false;
  }

  public static IDeviceProvider[] SelectAll(params ReadOnlySpan<IDeviceProvider> candidates)
  {
    int count = 0;
    for (int i = 0; i < candidates.Length; i++)
    {
      if (candidates[i].IsSupported)
      {
        count++;
      }
    }

    if (count == 0)
    {
      return [];
    }

    var result = new IDeviceProvider[count];
    int dst = 0;
    for (int i = 0; i < candidates.Length; i++)
    {
      if (candidates[i].IsSupported)
      {
        result[dst++] = candidates[i];
      }
    }
    return result;
  }
}

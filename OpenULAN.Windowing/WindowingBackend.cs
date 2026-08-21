using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace OpenULAN.Windowing;

public static class WindowingBackend
{
  public static IWindowingBackend<TWindowContract, TWindowProps> SelectContract<TWindowContract, TWindowProps>
  (params ReadOnlySpan<IWindowingBackend<TWindowContract, TWindowProps>> selectionList)
    where TWindowContract : IWindow
    where TWindowProps : IWindowProps
  {
    int idx = Helpers.GetSuportedBackendIndex(selectionList) ?? throw Helpers.GetNoBackendException();
    return selectionList[idx];
  }

  public static IWindowingBackend<TWindowContract> SelectContract<TWindowContract>
  (params ReadOnlySpan<IWindowingBackend<TWindowContract>> selectionList)
    where TWindowContract : IWindow
  {
    int idx = Helpers.GetSuportedBackendIndex(selectionList) ?? throw Helpers.GetNoBackendException();
    return selectionList[idx];
  }



  public static IWindowingBackend<IWindow, TWindowProps> SelectPropsContract<TWindowProps>
  (params ReadOnlySpan<IWindowingBackend<IWindow, TWindowProps>> selectionList)
    where TWindowProps : IWindowProps
    => SelectContract<IWindow, TWindowProps>(selectionList);

  public static IWindowingBackend<IWindow> Select
  (params ReadOnlySpan<IWindowingBackend<IWindow>> selectionList)
    => SelectContract<IWindow>(selectionList);



  public static class Helpers
  {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int? GetSuportedBackendIndex<TWindowContract>
      (params ReadOnlySpan<IWindowingBackend<TWindowContract>> selectionList)
      where TWindowContract : IWindow
    {
      for (int i = 0; i < selectionList.Length; i++)
      {
        if (selectionList[i].IsSupported)
        {
          return i;
        }
      }
      return null;
    }

    public static Exception GetNoBackendException()
      => new NotSupportedException("No backend provided is supported on this platform");
  }
}
namespace OpenULAN.Windowing;

public interface IWindowingBackend<out TWindowContract, in TWindowProps> : IWindowingBackend<TWindowContract>
  where TWindowContract : IWindow
  where TWindowProps : IWindowProps
{
  TWindowContract OpenWindow(TWindowProps properties);
}

public interface IWindowingBackend<out TWindowContract> : IDisposable
  where TWindowContract : IWindow
{
  event Action<Exception>? Error;
  bool IsSupported { get; }
  int OpenCount { get; }
  TWindowContract OpenWindow();
  void PollEvents();
  void WaitEvents();
  void UpdateAll();
  void CloseAll();
  void DestroyAll();
}
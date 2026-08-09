namespace OpenULAN.Windowing;

public interface IWindow
{
  (uint Width, uint Height) Size { get; }
  WindowHandle Handle { get; }
  bool IsVisible { get; }
  bool IsFocused { get; }
  bool IsOpen { get; }

  void Show();
  void Hide();
  bool Update();
  void Close();
  void Destroy();
  void RequestFocus();
  void RequestRedraw();

  event Action<WindowEventArgs>? Event;
}

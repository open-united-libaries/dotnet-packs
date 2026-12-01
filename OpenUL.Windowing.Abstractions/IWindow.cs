using OpenUL.Drawing;
using OpenUL.Windowing.Events;

namespace OpenUL.Windowing;

public interface IWindow : IDisposable
{
  PixelSize Size { get; }
  WindowHandle Handle { get; }
  bool IsVisible { get; }
  bool IsFocused { get; }
  bool IsOpen { get; }

  void Show();
  void Hide();
  bool UpdateClient();
  void Close();
  void Focus();

  event WindowResizedEventHandler? Resized;
  event WindowVisibilityEventHandler? VisibilityChanged;
  event WindowFocusEventHandler? FocusChanged;
  event WindowUpdateEventHandler? Updated;
  event WindowClosingEventHandler? Closing;
  event WindowClosedEventHandler? Closed;
}

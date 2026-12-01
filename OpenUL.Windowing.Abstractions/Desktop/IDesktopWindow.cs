using System.Runtime.CompilerServices;
using OpenUL.Drawing;
using OpenUL.Windowing.Events;

namespace OpenUL.Windowing.Desktop;

public interface IDesktopWindow : IWindow
{
  new PixelSize Size { get; set; }
  PixelSize IWindow.Size
  {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get => Size;
  }

  PixelPoint Position { get; set; }
  string Title { get; set; }
  bool IsResizeable { get; }

  event WindowMovedEventHandler? Moved;
  event WindowTitleEventHandler? TitleChanged;
}

using System.Runtime.CompilerServices;

namespace OpenULAN.Windowing.Desktop;

public interface IDesktopWindow : IWindow
{
  new (uint Width, uint Height) Size { get; set; }
  (uint Width, uint Height) IWindow.Size
  {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get => Size;
  }

  (int X, int Y) Position { get; set; }
  string Title { get; set; }
  bool IsResizeable { get; }
}

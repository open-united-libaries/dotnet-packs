namespace OpenULAN.Windowing.Desktop;

public struct DesktopWindowProps : IWindowProps
{
  public bool Visible { get; init; }
  public bool Focused { get; init; }

  public (int X, int Y) Position { get; init; }
  public required (uint Width, uint Height) Size { get; init; }
  public required string Title { get; init; }
  public bool Resizable { get; init; }
}

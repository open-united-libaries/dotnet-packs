namespace OpenUL.Windowing.Events;

public readonly ref struct WindowClosingEventArgs
{
  private readonly ref bool close;

  public WindowClosingEventArgs(ref bool close)
  {
    this.close = ref close;
  }

  public bool Close
  {
    get => close;
    set => close = value;
  }
}

public delegate void WindowClosingEventHandler(WindowClosingEventArgs args);

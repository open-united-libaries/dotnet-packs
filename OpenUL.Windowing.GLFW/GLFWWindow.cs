using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using OpenUL.Devices;
using OpenUL.Drawing;
using OpenUL.Windowing.Desktop;
using OpenUL.Windowing.Events;
using OpenUL.Windowing.GLFW.Devices;
using Lib = Silk.NET.GLFW;

namespace OpenUL.Windowing.GLFW;

public class GLFWWindow : IDesktopWindow, IDeviceProvider
{
  private readonly GLFWWindowingBackend Backend;
  private readonly Lib.Glfw Glfw;
  private readonly IDevice[] WindowDevices;
  internal unsafe GLFWWindow(GLFWWindowingBackend backend, Lib.Glfw glfw, Lib.WindowHandle* handle, in DesktopWindowProps props)
  {
    Backend = backend;
    AtomicHandlePtr = (nint)handle;
    Glfw = glfw;

    Handle = backend.CreateWindowHandle(handle);
    Keyboard = new GLFWKeyboard(glfw, handle);
    Mouse = new GLFWMouse(glfw, handle);
    WindowDevices = [Keyboard, Mouse];

    AtomicSize.LoWord = props.Size.Width;
    AtomicSize.HiWord = props.Size.Height;
    if (props.Position.HasValue)
    {
      AtomicPosition.LoWord = props.Position.Value.X;
      AtomicPosition.HiWord = props.Position.Value.Y;
    }
    else
    {
      Glfw.GetWindowPos(HandlePtr, out AtomicPosition.LoWord, out AtomicPosition.HiWord);
    }

    AtomicTitle = props.Title;
    AtomicIsVisible = props.Visible;
    AtomicIsFocused = props.Focused;

    IsResizeable = props.Resizable;

    Glfw.SetWindowCloseCallback(HandlePtr, OnClosing);
    Glfw.SetWindowPosCallback(HandlePtr, OnMoved);
    Glfw.SetWindowSizeCallback(HandlePtr, OnResized);
    Glfw.SetWindowFocusCallback(HandlePtr, OnFocused);
    Glfw.SetWindowIconifyCallback(HandlePtr, OnMinimize);
    Glfw.SetWindowMaximizeCallback(HandlePtr, OnMaximize);
    Glfw.SetWindowRefreshCallback(HandlePtr, OnRefresh);
  }

  private AtomicDWord32 AtomicSize;
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private void SetAtomicSize(PixelSize value)
  {
    AtomicDWord32 word = new()
    {
      LoWord = value.Width,
      HiWord = value.Height,
    };
    Interlocked.Exchange(ref AtomicSize.Data, word.Data);
  }
  public PixelSize Size
  {
    get
    {
      AtomicDWord32 copy = default;
      Interlocked.Exchange(ref copy.Data, AtomicSize.Data);
      return new(copy.LoWord, copy.HiWord);
    }
    set
    {
      if (!IsOpen)
      {
        return;
      }

      SetAtomicSize(value);
      unsafe { Glfw.SetWindowSize(HandlePtr, value.Width, value.Height); }
    }
  }

  private AtomicDWord32 AtomicPosition;
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private void SetAtomicPosition(PixelPoint value)
  {
    AtomicDWord32 word = new()
    {
      LoWord = value.X,
      HiWord = value.Y,
    };
    Interlocked.Exchange(ref AtomicPosition.Data, word.Data);
  }
  public PixelPoint Position
  {
    get
    {
      AtomicDWord32 copy = default;
      Interlocked.Exchange(ref copy.Data, AtomicPosition.Data);
      return new(copy.LoWord, copy.HiWord);
    }
    set
    {
      if (!IsOpen)
      {
        return;
      }

      SetAtomicPosition(value);
      unsafe { Glfw.SetWindowPos(HandlePtr, value.X, value.Y); }
    }
  }

  [StructLayout(LayoutKind.Explicit)]
  private struct AtomicDWord32
  {
    [FieldOffset(0)]
    public ulong Data;


    [FieldOffset(0)]
    public int LoWord;


    [FieldOffset(sizeof(int))]
    public int HiWord;
  }


  private string AtomicTitle;
  public string Title
  {
    get
    {
      string result = null!;
      Interlocked.Exchange(ref result, AtomicTitle);
      return result;
    }
    set
    {
      if (!IsOpen)
      {
        return;
      }

      Interlocked.Exchange(ref AtomicTitle, value);
      unsafe { Glfw.SetWindowTitle(HandlePtr, value); }

      TitleChanged?.Invoke(new(value));
    }
  }

  private volatile nint AtomicHandlePtr;
  private unsafe Lib.WindowHandle* HandlePtr => (Lib.WindowHandle*)AtomicHandlePtr;
  public WindowHandle Handle { get; }

  private volatile bool AtomicIsVisible;
  public bool IsVisible => AtomicIsVisible;

  private volatile bool AtomicIsFocused;
  public bool IsFocused => AtomicIsFocused;

  public bool IsOpen => AtomicHandlePtr != 0;

  public bool IsResizeable { get; private init; }



  public GLFWKeyboard Keyboard { get; }
  public GLFWMouse Mouse { get; }

  public bool IsSupported => true;
  public IReadOnlyList<IDevice> Devices => IsOpen ? WindowDevices : [];

  event Action<IDevice>? IDeviceProvider.DeviceConnected
  {
    add { }
    remove { }
  }
  public event Action<IDevice>? DeviceDisconnected;

  public event WindowResizedEventHandler? Resized;
  public event WindowVisibilityEventHandler? VisibilityChanged;
  public event WindowFocusEventHandler? FocusChanged;
  public event WindowUpdateEventHandler? Updated;
  public event WindowClosingEventHandler? Closing;
  public event WindowClosedEventHandler? Closed;
  public event WindowMovedEventHandler? Moved;
  public event WindowTitleEventHandler? TitleChanged;

  private volatile bool AtomicShouldClose;
  public bool ShouldClose => AtomicShouldClose;
  public bool UpdateClient()
  {
    if (!IsOpen)
    {
      return false;
    }
    if (AtomicShouldClose)
    {
      Dispose();
      return false;
    }

    Updated?.Invoke(default);
    return true;
  }

  public unsafe void Close()
  {
    if (!IsOpen)
    {
      return;
    }

    Glfw.SetWindowShouldClose(HandlePtr, true);
    OnClosing(HandlePtr);
  }

  public unsafe void Dispose()
  {
    if (!IsOpen)
    {
      return;
    }

    var handle = (Lib.WindowHandle*)Interlocked.Exchange(ref AtomicHandlePtr, 0);
    Glfw.DestroyWindow(handle);

    AtomicIsVisible = false;
    AtomicTitle = string.Empty;
    AtomicIsFocused = false;
    AtomicPosition = default;
    AtomicSize = default;

    Keyboard.Disconnect();
    Mouse.Disconnect();
    DeviceDisconnected?.Invoke(Keyboard);
    DeviceDisconnected?.Invoke(Mouse);

    Closed?.Invoke(default);
    Backend.RemoveWindow(this);
  }

  public unsafe void Hide()
  {
    if (!IsOpen)
    {
      return;
    }

    Glfw.HideWindow(HandlePtr);
    OnVisibility(false);
  }

  public unsafe void Show()
  {
    if (!IsOpen)
    {
      return;
    }

    Glfw.ShowWindow(HandlePtr);
    OnVisibility(true);
  }

  public unsafe void Focus()
  {
    if (!IsOpen)
    {
      return;
    }

    Glfw.FocusWindow(HandlePtr);
  }

  private void OnVisibility(bool isVisible)
  {
    Interlocked.Exchange(ref AtomicIsVisible, isVisible);

    VisibilityChanged?.Invoke(new(isVisible));
  }

  private unsafe void OnMinimize(Lib.WindowHandle* handle, bool minimized)
  {
    Interlocked.Exchange(ref AtomicIsVisible, !minimized);

    VisibilityChanged?.Invoke(new(!minimized));
  }

  private unsafe void OnMaximize(Lib.WindowHandle* handle, bool maximized)
  {
  }

  private unsafe void OnRefresh(Lib.WindowHandle* handle)
  {
    Glfw.PostEmptyEvent();
    Updated?.Invoke(default);
  }

  private unsafe void OnClosing(Lib.WindowHandle* handle)
  {
    bool close = true;
    Closing?.Invoke(new(ref close));

    if (!close)
    {
      Glfw.SetWindowShouldClose(handle, false);
      return;
    }
    Interlocked.Exchange(ref AtomicShouldClose, true);
    Glfw.PostEmptyEvent();
  }

  private unsafe void OnFocused(Lib.WindowHandle* handle, bool isFocused)
  {
    Interlocked.Exchange(ref AtomicIsFocused, isFocused);

    FocusChanged?.Invoke(new(isFocused));
  }

  private unsafe void OnMoved(Lib.WindowHandle* handle, int x, int y)
  {
    SetAtomicPosition(new(x, y));

    Moved?.Invoke(new(x, y));
  }

  private unsafe void OnResized(Lib.WindowHandle* handle, int width, int height)
  {
    if (width <= 0 && height <= 0)
    {
      return;
    }
    SetAtomicSize(new(width, height));

    Resized?.Invoke(new(width, height));
  }
}
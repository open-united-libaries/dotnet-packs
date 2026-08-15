using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using OpenULAN.Windowing.Desktop;
using Lib = Silk.NET.GLFW;

namespace OpenULAN.Windowing.GLFW;

public class GLFWWindow : IDesktopWindow
{
  private readonly GLFWWindowingBackend Backend;
  private readonly Lib.Glfw Glfw;
  internal unsafe GLFWWindow(GLFWWindowingBackend backend, Lib.Glfw glfw, Lib.WindowHandle* handle, in DesktopWindowProps props)
  {
    Backend = backend;
    AtomicHandlePtr = (nint)handle;
    Glfw = glfw;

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
    Glfw.SetWindowRefreshCallback(HandlePtr, OnRedraw);
  }

  private AtomicDWord32 AtomicSize;
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private void SetAtomicSize((int Width, int Height) value)
  {
    AtomicDWord32 word = new()
    {
      LoWord = value.Width,
      HiWord = value.Height,
    };
    Interlocked.Exchange(ref AtomicSize.Data, word.Data);
  }
  public (int Width, int Height) Size
  {
    get
    {
      AtomicDWord32 copy = default;
      Interlocked.Exchange(ref copy.Data, AtomicSize.Data);
      return (copy.LoWord, copy.HiWord);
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
  private void SetAtomicPosition((int X, int Y) value)
  {
    AtomicDWord32 word = new()
    {
      LoWord = value.X,
      HiWord = value.Y,
    };
    Interlocked.Exchange(ref AtomicPosition.Data, word.Data);
  }
  public (int X, int Y) Position
  {
    get
    {
      AtomicDWord32 copy = default;
      Interlocked.Exchange(ref copy.Data, AtomicPosition.Data);
      return (copy.LoWord, copy.HiWord);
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

      Backend.TitleEvent.Title = value;
      PostEvent(Backend.TitleEvent);
    }
  }

  private volatile nint AtomicHandlePtr;
  private unsafe Lib.WindowHandle* HandlePtr => (Lib.WindowHandle*)AtomicHandlePtr;
  public WindowHandle Handle => new((ulong)AtomicHandlePtr);

  private volatile bool AtomicIsVisible;
  public bool IsVisible => AtomicIsVisible;

  private volatile bool AtomicIsFocused;
  public bool IsFocused => AtomicIsFocused;

  public bool IsOpen => AtomicHandlePtr != 0;

  public bool IsResizeable { get; private init; }



  public event Action<WindowEventArgs>? Event;

  private volatile bool AtomicShouldClose;
  public bool ShouldClose => AtomicShouldClose;
  public unsafe bool Update()
  {
    if (!IsOpen)
    {
      return false;
    }
    if (AtomicShouldClose)
    {
      Destroy();
    }
    return IsOpen;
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

  public unsafe void Destroy()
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

    PostEvent(Backend.ClosedEvent);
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

  public unsafe void RequestFocus()
  {
    if (!IsOpen)
    {
      return;
    }

    Glfw.FocusWindow(HandlePtr);
  }

  public void RequestRedraw()
  {
    if (!IsOpen)
    {
      return;
    }
  }



  private void OnVisibility(bool isVisible)
  {
    Interlocked.Exchange(ref AtomicIsVisible, isVisible);

    Backend.VisibilityEvent.IsVisible = isVisible;
    PostEvent(Backend.VisibilityEvent);
  }


  private unsafe void OnMinimize(Lib.WindowHandle* handle, bool minimized)
  {
    Interlocked.Exchange(ref AtomicIsVisible, !minimized);

    Backend.VisibilityUserEvent.IsVisible = !minimized;
    PostEvent(Backend.VisibilityUserEvent);
  }

  private unsafe void OnMaximize(Lib.WindowHandle* handle, bool maximized)
  {
  }

  private unsafe void OnRedraw(Lib.WindowHandle* handle)
  {
    PostEvent(Backend.RedrawEvent);
    Glfw.PostEmptyEvent();
  }


  private unsafe void OnClosing(Lib.WindowHandle* handle)
  {
    Backend.ClosingUserEvent.Close = true;
    PostEvent(Backend.ClosingUserEvent);

    if (!Backend.ClosingUserEvent.Close)
    {
      Glfw.SetWindowShouldClose(handle, false);
      return;
    }
    Glfw.PostEmptyEvent();

    Interlocked.Exchange(ref AtomicShouldClose, true);
  }

  private unsafe void OnFocused(Lib.WindowHandle* handle, bool isFocused)
  {
    Interlocked.Exchange(ref AtomicIsFocused, isFocused);

    Backend.FocusedEvent.IsFocused = isFocused;
    PostEvent(Backend.FocusedEvent);
  }

  private unsafe void OnMoved(Lib.WindowHandle* handle, int x, int y)
  {
    SetAtomicPosition((x, y));

    Backend.MovedEvent.Position = (x, y);
    PostEvent(Backend.MovedEvent);
  }

  private unsafe void OnResized(Lib.WindowHandle* handle, int width, int height)
  {
    if (width <= 0 && height <= 0)
    {
      return;
    }
    SetAtomicSize((width, height));

    Backend.ResizedEvent.Size = (width, height);
    PostEvent(Backend.ResizedEvent);
  }


  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private void PostEvent(WindowEventArgs args)
  {
    var e = Event;
    e?.Invoke(args);
  }
}
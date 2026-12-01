using OpenUL.Devices;
using OpenUL.Devices.Events;
using Lib = Silk.NET.GLFW;

namespace OpenUL.Windowing.GLFW.Devices;

public sealed unsafe class GLFWMouse : IMouse
{
  private readonly Lib.Glfw Glfw;
  private readonly Lib.WindowHandle* Handle;
  private readonly bool[] ButtonStates = new bool[(int)MouseButton.Button8 + 1];

  private readonly Lib.GlfwCallbacks.CursorPosCallback CursorPosCallback;
  private readonly Lib.GlfwCallbacks.MouseButtonCallback MouseButtonCallback;
  private readonly Lib.GlfwCallbacks.ScrollCallback ScrollCallback;
  private readonly Lib.GlfwCallbacks.CursorEnterCallback CursorEnterCallback;

  private volatile bool isConnected = true;
  private volatile bool isInside;
  private volatile CursorMode cursorMode = CursorMode.Normal;
  private volatile bool rawMotion;
  private double posX;
  private double posY;
  private double deltaX;
  private double deltaY;

  internal GLFWMouse(Lib.Glfw glfw, Lib.WindowHandle* handle)
  {
    Glfw = glfw;
    Handle = handle;

    glfw.GetCursorPos(handle, out posX, out posY);

    CursorPosCallback = OnCursorPos;
    MouseButtonCallback = OnMouseButton;
    ScrollCallback = OnScroll;
    CursorEnterCallback = OnCursorEnter;

    glfw.SetCursorPosCallback(handle, CursorPosCallback);
    glfw.SetMouseButtonCallback(handle, MouseButtonCallback);
    glfw.SetScrollCallback(handle, ScrollCallback);
    glfw.SetCursorEnterCallback(handle, CursorEnterCallback);
  }

  public string Name => "GLFW Mouse";
  public bool IsConnected => isConnected;
  public (double X, double Y) Position => (posX, posY);
  public (double X, double Y) Delta => (deltaX, deltaY);
  public bool IsInside => isInside;

  public CursorMode CursorMode
  {
    get => cursorMode;
    set
    {
      if (!isConnected) return;
      cursorMode = value;
      Lib.CursorModeValue mode = value switch
      {
        CursorMode.Normal => Lib.CursorModeValue.CursorNormal,
        CursorMode.Hidden => Lib.CursorModeValue.CursorHidden,
        CursorMode.Locked => Lib.CursorModeValue.CursorDisabled,
        _ => throw new ArgumentOutOfRangeException(nameof(value)),
      };
      Glfw.SetInputMode(Handle, Lib.CursorStateAttribute.Cursor, mode);
    }
  }

  public bool RawMotion
  {
    get => rawMotion;
    set
    {
      if (!isConnected || !Glfw.RawMouseMotionSupported()) return;
      rawMotion = value;
      Glfw.SetInputMode(Handle, (Lib.StickyAttributes)0x00033005, value); // GLFW_RAW_MOUSE_MOTION
    }
  }

  public event PointerMoveEventHandler? Moved;
  public event PointerHoverEventHandler? HoverChanged;
  public event MouseButtonEventHandler? ButtonDown;
  public event MouseButtonEventHandler? ButtonUp;
  public event MouseScrollEventHandler? Scrolled;

  public bool IsButtonDown(MouseButton button)
  {
    int index = (int)button;
    return (uint)index < (uint)ButtonStates.Length && ButtonStates[index];
  }

  internal void Disconnect()
  {
    isConnected = false;
    isInside = false;
    Array.Clear(ButtonStates);
  }

  private void OnCursorPos(Lib.WindowHandle* window, double x, double y)
  {
    double dx = x - posX;
    double dy = y - posY;
    posX = x;
    posY = y;
    deltaX = dx;
    deltaY = dy;
    Moved?.Invoke(new(x, y, dx, dy));
  }

  private void OnMouseButton(Lib.WindowHandle* window, Lib.MouseButton glfwButton, Lib.InputAction action, Lib.KeyModifiers glfwMods)
  {
    MouseButton button = GLFWKeyMap.ToMouseButton(glfwButton);
    int index = (int)button;
    if ((uint)index >= (uint)ButtonStates.Length) return;

    KeyModifiers mods = GLFWKeyMap.ToModifiers(glfwMods);
    if (action == Lib.InputAction.Press)
    {
      ButtonStates[index] = true;
      ButtonDown?.Invoke(new(button, mods));
    }
    else if (action == Lib.InputAction.Release)
    {
      ButtonStates[index] = false;
      ButtonUp?.Invoke(new(button, mods));
    }
  }

  private void OnScroll(Lib.WindowHandle* window, double offsetX, double offsetY)
  {
    Scrolled?.Invoke(new(offsetX, offsetY));
  }

  private void OnCursorEnter(Lib.WindowHandle* window, bool entered)
  {
    isInside = entered;
    HoverChanged?.Invoke(new(entered));
  }
}

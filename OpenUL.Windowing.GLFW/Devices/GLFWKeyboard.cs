using System.Text;
using OpenUL.Devices;
using OpenUL.Devices.Events;
using Lib = Silk.NET.GLFW;

namespace OpenUL.Windowing.GLFW.Devices;

public sealed unsafe class GLFWKeyboard : IKeyboard
{
  private readonly bool[] KeyStates = new bool[(int)Key.Menu + 1];
  private readonly Lib.GlfwCallbacks.KeyCallback KeyCallback;
  private readonly Lib.GlfwCallbacks.CharCallback CharCallback;

  private volatile bool isConnected = true;
  private volatile KeyModifiers modifiers;

  internal GLFWKeyboard(Lib.Glfw glfw, Lib.WindowHandle* handle)
  {
    KeyCallback = OnKey;
    CharCallback = OnChar;

    glfw.SetKeyCallback(handle, KeyCallback);
    glfw.SetCharCallback(handle, CharCallback);
  }

  public string Name => "GLFW Keyboard";
  public bool IsConnected => isConnected;
  public KeyModifiers Modifiers => modifiers;

  public event KeyEventHandler? KeyDown;
  public event KeyEventHandler? KeyUp;
  public event KeyEventHandler? KeyRepeat;
  public event TextInputEventHandler? TextInput;

  public bool IsKeyDown(Key key)
  {
    int index = (int)key;
    return (uint)index < (uint)KeyStates.Length && KeyStates[index];
  }

  internal void Disconnect()
  {
    isConnected = false;
    Array.Clear(KeyStates);
    modifiers = KeyModifiers.None;
  }

  private void OnKey(Lib.WindowHandle* window, Lib.Keys glfwKey, int scanCode, Lib.InputAction action, Lib.KeyModifiers glfwMods)
  {
    Key key = GLFWKeyMap.ToKey(glfwKey);
    KeyModifiers mods = GLFWKeyMap.ToModifiers(glfwMods);
    modifiers = mods;

    int index = (int)key;
    switch (action)
    {
      case Lib.InputAction.Press:
        if ((uint)index < (uint)KeyStates.Length) KeyStates[index] = true;
        KeyDown?.Invoke(new(key, scanCode, mods, IsRepeat: false));
        break;
      case Lib.InputAction.Repeat:
        if ((uint)index < (uint)KeyStates.Length) KeyStates[index] = true;
        KeyRepeat?.Invoke(new(key, scanCode, mods, IsRepeat: true));
        break;
      case Lib.InputAction.Release:
        if ((uint)index < (uint)KeyStates.Length) KeyStates[index] = false;
        KeyUp?.Invoke(new(key, scanCode, mods, IsRepeat: false));
        break;
    }
  }

  private void OnChar(Lib.WindowHandle* window, uint codepoint)
  {
    if (Rune.TryCreate(codepoint, out Rune rune))
    {
      TextInput?.Invoke(new(rune));
    }
  }
}

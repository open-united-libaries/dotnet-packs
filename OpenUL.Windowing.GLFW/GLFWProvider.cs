using System.Runtime.CompilerServices;
using OpenUL.Windowing.Desktop;

namespace OpenUL.Windowing.GLFW;

public sealed class GLFWProvider : IWindowingBackendProvider<GLFWWindow, DesktopWindowProps>
{
  private GLFWProvider() { }
  public static GLFWWindowingBackend Backend => GLFWWindowingBackend.Instance;
  static IWindowingBackend<GLFWWindow, DesktopWindowProps> IWindowingBackendProvider<GLFWWindow, DesktopWindowProps>.Backend
    => GLFWWindowingBackend.Instance;
}
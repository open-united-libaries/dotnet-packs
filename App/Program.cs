
using OpenUL.Windowing;
using OpenUL.Windowing.GLFW;
using OpenUL.Windowing.Platform;

using var backend = WindowingBackend.Select(GLFWProvider.Backend);
var window1 = Window.OpenDesktop<GLFWProvider>("title", 800, 600);
var window2 = backend.OpenWindow(new("title2", 800, 600));
window1.Show();
window2.Show();

var win32 = window1.Handle.TryGet<Win32WindowHandle>();
var x11 = window1.Handle.TryGet<X11WindowHandle>();
var wayland = window1.Handle.TryGet<WaylandWindowHandle>();
Console.WriteLine(win32);
Console.WriteLine(x11);
Console.WriteLine(wayland);

while (backend.OpenCount > 0)
{
  Window.PollEvents<GLFWProvider>();
  window1.UpdateClient();
  window2.UpdateClient();
}
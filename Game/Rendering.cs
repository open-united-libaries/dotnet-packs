using OpenUL.Windowing;

namespace Game;

public static class Rendering
{
  public static void Run(IWindow window)
  {
    while (window.Update())
    {
      if (window.IsVisible)
      {
        //Console.WriteLine(window.Size);
      }
    }
  }
}
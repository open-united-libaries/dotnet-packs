using OpenULAN.Utility.Collections;

namespace Game;

internal static class Program3
{
  public static void Mains()
  {
    Catalogue<string> strings = [];
    var key = strings.Add("0");
    var ke1 = strings.Add("1");
    var ke2 = strings.Add("2");
    var ke3 = strings.Add("3");
    var ke4 = strings.Add("4");
    var ke5 = strings.Add("5");

    Console.WriteLine(strings.Count);
    Console.WriteLine(strings[ke3]);

  }
}
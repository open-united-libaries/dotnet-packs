using System.Numerics;

namespace OpenULAN.Mathematics;

public static class Algorithm
{
  public static T GreatestCommonDenominator<T>(T a, T b)
    where T : INumber<T>
  {
    a = T.Abs(a);
    b = T.Abs(b);
    while (b != T.Zero)
    {
      (a, b) = (b, a % b);
    }
    return a;
  }

  public static T LeastCommonMultiple<T>(T a, T b)
    where T : INumber<T>
  {
    return a / GreatestCommonDenominator(a, b) * b;
  }
}
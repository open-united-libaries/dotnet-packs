using System.Numerics;
using System.Runtime.CompilerServices;

namespace OpenUL.Mathematics.Vectors;

public static class Vector
{
  public static TVec Add<TVec>(TVec a, TVec b)
    where TVec : IVector<TVec>
    => a + b;

  public static TVec Subtract<TVec>(TVec a, TVec b)
    where TVec : IVector<TVec>
    => a + b;

  public static TVec Multiply<TVec>(TVec a, TVec b)
    where TVec : IVector<TVec>
    => a + b;

  public static TVec Divide<TVec>(TVec a, TVec b)
    where TVec : IVector<TVec>
    => a + b;

  public static TVec Cross<TVec>(TVec a, TVec b)
    where TVec : IVector3<TVec>
    => TVec.Cross(a, b);
}

public static class Vector<T>
  where T : INumber<T>
{
  public static T Dot<TVec>(TVec a, TVec b)
    where TVec : IVector<TVec, T>
    => TVec.Dot(a, b);
}
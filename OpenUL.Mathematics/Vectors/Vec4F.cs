using System.Numerics;
using System.Runtime.InteropServices;

namespace OpenUL.Mathematics.Vectors;

using Elem = float;
using Vec = Vec4F;

[StructLayout(LayoutKind.Explicit)]
public record struct Vec4F : IVector4<Vec, Elem>, IVectorLength<Vec, Elem>
{
  [FieldOffset(0)]
  private Vector4 Vector;

  [FieldOffset(sizeof(Elem) * 0)]
  public Elem X;
  [FieldOffset(sizeof(Elem) * 1)]
  public Elem Y;
  [FieldOffset(sizeof(Elem) * 2)]
  public Elem Z;
  [FieldOffset(sizeof(Elem) * 3)]
  public Elem W;

  public Vec4F(Elem x, Elem y, Elem z, Elem w)
  {
    Vector = new(x, y, z, w);
  }

  public Elem this[int index]
  {
    readonly get => Vector[index];
    set => Vector[index] = value;
  }

  public readonly Elem LengthSquared => Vector.LengthSquared();

  Elem IVector2<Vec, Elem>.X { readonly get => X; set => X = value; }
  Elem IVector2<Vec, Elem>.Y { readonly get => Y; set => Y = value; }
  Elem IVector3<Vec, Elem>.Z { readonly get => Z; set => Z = value; }
  Elem IVector4<Vec, Elem>.W { readonly get => W; set => W = value; }

  public static Elem Dot(Vec a, Vec b)
  {
    return Vector4.Dot(a.Vector, b.Vector);
  }

  public static Vec Cross(Vec a, Vec b)
  {
    return new Vec() with { Vector = Vector4.Cross(a.Vector, b.Vector) };
  }

  public static Vec operator +(Vec value)
  {
    return value;
  }

  public static Vec operator +(Vec left, Vec right)
  {
    return new Vec() with { Vector = left.Vector + right.Vector };
  }

  public static Vec operator -(Vec value)
  {
    return new Vec() with { Vector = -value.Vector };
  }

  public static Vec operator -(Vec left, Vec right)
  {
    return new Vec() with { Vector = left.Vector - right.Vector };
  }

  public static Vec operator *(Vec left, Vec right)
  {
    return new Vec() with { Vector = left.Vector * right.Vector };
  }

  public static Vec operator /(Vec left, Vec right)
  {
    return new Vec() with { Vector = left.Vector / right.Vector };
  }
}
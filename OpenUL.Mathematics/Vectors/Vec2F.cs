using System.Numerics;
using System.Runtime.InteropServices;

namespace OpenUL.Mathematics.Vectors;

using Elem = float;
using Vec = Vec2F;

[StructLayout(LayoutKind.Explicit)]
public record struct Vec2F : IVector2<Vec, Elem>, IVectorLength<Vec, Elem>, IVectorCross<Vec, Vec3F>
{
  [FieldOffset(0)]
  private Vector2 Vector;

  [FieldOffset(sizeof(Elem) * 0)]
  public Elem X;
  [FieldOffset(sizeof(Elem) * 1)]
  public Elem Y;

  public Vec2F(Elem x, Elem y)
  {
    Vector = new(x, y);
  }


  public Elem this[int index]
  {
    readonly get => Vector[index];
    set => Vector[index] = value;
  }

  public readonly Elem LengthSquared => Vector.LengthSquared();

  Elem IVector2<Vec, Elem>.X { readonly get => X; set => X = value; }
  Elem IVector2<Vec, Elem>.Y { readonly get => Y; set => Y = value; }

  public static Elem Dot(Vec a, Vec b)
  {
    return Vector2.Dot(a.Vector, b.Vector);
  }

  public static Vec3F Cross(Vec a, Vec b)
  {
    return new(0, 0, Vector2.Cross(a.Vector, b.Vector));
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
using System.Numerics;
using System.Runtime.InteropServices;

namespace OpenUL.Mathematics.Vectors;

using Elem = float;
using Vec = Vec3F;

[StructLayout(LayoutKind.Explicit)]
public record struct Vec3F : IVector3<Vec, Elem>, IVectorLength<Vec, Elem>, IVectorCross<Vec, Vec>
{
  [FieldOffset(0)]
  private Vector3 Vector;

  [FieldOffset(sizeof(Elem) * 0)]
  public Elem X;
  [FieldOffset(sizeof(Elem) * 1)]
  public Elem Y;
  [FieldOffset(sizeof(Elem) * 2)]
  public Elem Z;

  public Vec3F(Elem x, Elem y, Elem z)
  {
    Vector = new(x, y, z);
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

  public static Elem Dot(Vec a, Vec b)
  {
    return Vector3.Dot(a.Vector, b.Vector);
  }

  public static Vec Cross(Vec a, Vec b)
  {
    return new Vec() with { Vector = Vector3.Cross(a.Vector, b.Vector) };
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
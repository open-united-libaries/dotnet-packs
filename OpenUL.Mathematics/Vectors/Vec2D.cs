using System.Numerics;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace OpenUL.Mathematics.Vectors;

using Elem = double;
using Vec = Vec2D;

[StructLayout(LayoutKind.Explicit)]
public record struct Vec2D : IVector2<Vec, Elem>, IVectorLength<Vec, Elem>, IVectorCross<Vec, Vec3_4D>
{
  [FieldOffset(0)]
  private Vector128<Elem> Vector;

  [FieldOffset(sizeof(Elem) * 0)]
  public Elem X;
  [FieldOffset(sizeof(Elem) * 1)]
  public Elem Y;

  public Vec2D(Elem x, Elem y)
  {
    Vector = Vector128.Create(x, y);
  }

  public Elem this[int index]
  {
    readonly get => Vector[index];
    set => Vector = Vector.WithElement(index, value);
  }

  public readonly Elem LengthSquared
  {
    get
    {
      var m = this * this;
      return m.X + m.Y;
    }
  }

  Elem IVector2<Vec, Elem>.X { readonly get => X; set => X = value; }
  Elem IVector2<Vec, Elem>.Y { readonly get => Y; set => Y = value; }

  public static Elem Dot(Vec a, Vec b)
  {
    return Vector128.Dot(a.Vector, b.Vector);
  }


  public static Vec3_4D Cross(Vec a, Vec b)
  {
    b.Vector = Vector128.Shuffle(b.Vector, Vector128.Create(1, 0));
    a *= b;
    return new(0, 0, a.X - a.Y);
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
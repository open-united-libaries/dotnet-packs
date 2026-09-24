using System.Numerics;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

namespace OpenUL.Mathematics.Vectors;

using Elem = double;
using Vec = Vec3_4D;

[StructLayout(LayoutKind.Explicit)]
public record struct Vec3_4D : IVector3<Vec, Elem>, IVectorLength<Vec, Elem>
{
  [FieldOffset(0)]
  private Vector256<double> Vector;

  [FieldOffset(sizeof(Elem) * 0)]
  public Elem X;
  [FieldOffset(sizeof(Elem) * 1)]
  public Elem Y;
  [FieldOffset(sizeof(Elem) * 2)]
  public Elem Z;

  public Vec3_4D(Elem x, Elem y, Elem z)
  {
    Vector = Vector256.Create(x, y, z, 0);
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
      return m.X + m.Y + m.Z;
    }
  }

  Elem IVector2<Vec, Elem>.X { readonly get => X; set => X = value; }
  Elem IVector2<Vec, Elem>.Y { readonly get => Y; set => Y = value; }
  Elem IVector3<Vec, Elem>.Z { readonly get => Z; set => Z = value; }

  public static Elem Dot(Vec a, Vec b)
  {
    return Vector256.Dot(a.Vector, b.Vector);
  }

  public static Vec Cross(Vec a, Vec b)
  {
    if (Avx2.IsSupported)
    {
      const byte Yzxw = 0b11_00_10_01;
      const byte Zxyw = 0b11_01_00_10;

      var a1 = Avx2.Permute4x64(a.Vector, Yzxw);
      var b1 = Avx2.Permute4x64(b.Vector, Zxyw);
      var a2 = Avx2.Permute4x64(a.Vector, Zxyw);
      var b2 = Avx2.Permute4x64(b.Vector, Yzxw);

      return new Vec() with { Vector = a1 * b1 - a2 * b2 };
    }

    return new(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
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
using System.Numerics;
using System.Runtime.CompilerServices;
using OpenUL.Mathematics.Vectors;

namespace OpenUL.Mathematics.Matrices;

/// <summary>
/// Row-major 3x3 single-precision matrix backed by SIMD Vector3 rows.
/// Useful for rotation matrices, normal transforms, and inertia tensors.
/// </summary>
public struct Mat3x3F
{
  public Vector3 Row0;
  public Vector3 Row1;
  public Vector3 Row2;

  public static Mat3x3F Identity => new Mat3x3F(Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ);

  public Mat3x3F(Vector3 row0, Vector3 row1, Vector3 row2)
  {
    Row0 = row0;
    Row1 = row1;
    Row2 = row2;
  }

  public static Mat3x3F CreateDiagonal(float x, float y, float z)
  {
    return new Mat3x3F(new Vector3(x, 0f, 0f), new Vector3(0f, y, 0f), new Vector3(0f, 0f, z));
  }

  public static Mat3x3F CreateFromQuaternion(Quaternion q)
  {
    Matrix4x4 m = Matrix4x4.CreateFromQuaternion(q);
    Vector3 r0 = new Vector3(m.M11, m.M12, m.M13);
    Vector3 r1 = new Vector3(m.M21, m.M22, m.M23);
    Vector3 r2 = new Vector3(m.M31, m.M32, m.M33);
    return new Mat3x3F(r0, r1, r2);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public readonly Vec3F Transform(Vec3F v)
  {
    Vector3 sv = v;
    Vector3 result = Row0 * sv.X + Row1 * sv.Y + Row2 * sv.Z;
    return result;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public readonly Mat3x3F Transpose()
  {
    Vector3 c0 = new Vector3(Row0.X, Row1.X, Row2.X);
    Vector3 c1 = new Vector3(Row0.Y, Row1.Y, Row2.Y);
    Vector3 c2 = new Vector3(Row0.Z, Row1.Z, Row2.Z);
    return new Mat3x3F(c0, c1, c2);
  }

  public readonly float Determinant()
  {
    return Vector3.Dot(Row0, Vector3.Cross(Row1, Row2));
  }

  public readonly bool TryInvert(out Mat3x3F inverse)
  {
    Vector3 c0 = Vector3.Cross(Row1, Row2);
    float det = Vector3.Dot(Row0, c0);
    if (MathF.Abs(det) < 1e-12f)
    {
      inverse = Identity;
      return false;
    }

    float invDet = 1.0f / det;
    Vector3 c1 = Vector3.Cross(Row2, Row0);
    Vector3 c2 = Vector3.Cross(Row0, Row1);

    Vector3 r0 = new Vector3(c0.X, c1.X, c2.X) * invDet;
    Vector3 r1 = new Vector3(c0.Y, c1.Y, c2.Y) * invDet;
    Vector3 r2 = new Vector3(c0.Z, c1.Z, c2.Z) * invDet;
    inverse = new Mat3x3F(r0, r1, r2);
    return true;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Mat3x3F operator *(Mat3x3F a, Mat3x3F b)
  {
    Vector3 r0 = b.Row0 * a.Row0.X + b.Row1 * a.Row0.Y + b.Row2 * a.Row0.Z;
    Vector3 r1 = b.Row0 * a.Row1.X + b.Row1 * a.Row1.Y + b.Row2 * a.Row1.Z;
    Vector3 r2 = b.Row0 * a.Row2.X + b.Row1 * a.Row2.Y + b.Row2 * a.Row2.Z;
    return new Mat3x3F(r0, r1, r2);
  }
}

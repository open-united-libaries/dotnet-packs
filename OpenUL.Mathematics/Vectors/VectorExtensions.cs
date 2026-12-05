using System.Numerics;
using System.Runtime.CompilerServices;

namespace OpenUL.Mathematics.Vectors;

public static class VectorExtensions
{
  private const double DoubleEpsilonSq = 1e-30;
  private const float FloatEpsilonSq = 1e-12f;

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static double Dot(Vec3D a, Vec3D b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static double LengthSquared(this Vec3D v) => Dot(v, v);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static double Length(this Vec3D v) => Math.Sqrt(Dot(v, v));

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vec3D Normalized(this Vec3D v)
  {
    double lenSq = Dot(v, v);
    if (lenSq <= DoubleEpsilonSq)
    {
      return Vec3D.Zero;
    }
    return v * (1.0 / Math.Sqrt(lenSq));
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static double DistanceSquared(Vec3D a, Vec3D b) => (a - b).LengthSquared();

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static double Distance(Vec3D a, Vec3D b) => (a - b).Length();

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vec3D Lerp(Vec3D a, Vec3D b, double t)
  {
    return new Vec3D(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t, a.Z + (b.Z - a.Z) * t);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector3 ToRelativeVector3(this Vec3D v, Vec3D origin)
  {
    Vec3D delta = v - origin;
    return new Vector3((float)delta.X, (float)delta.Y, (float)delta.Z);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vec3F ToRelativeVec3F(this Vec3D v, Vec3D origin)
  {
    Vec3D delta = v - origin;
    return new Vec3F((float)delta.X, (float)delta.Y, (float)delta.Z);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector3 ToVector3(this Vec3D v) => new Vector3((float)v.X, (float)v.Y, (float)v.Z);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vec3F ToVec3F(this Vec3D v) => new Vec3F((float)v.X, (float)v.Y, (float)v.Z);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vec3D ToVec3D(this Vector3 v) => new Vec3D(v.X, v.Y, v.Z);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vec3D ToVec3D(this Vec3F v) => new Vec3D(v.X, v.Y, v.Z);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static float Dot(Vec3F a, Vec3F b) => Vector3.Dot(a, b);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static float LengthSquared(this Vec3F v) => Vector3.Dot(v, v);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static float Length(this Vec3F v) => MathF.Sqrt(Vector3.Dot(v, v));

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vec3F Normalized(this Vec3F v)
  {
    float lenSq = Vector3.Dot(v, v);
    if (lenSq <= FloatEpsilonSq)
    {
      return Vec3F.Zero;
    }
    return v * (1.0f / MathF.Sqrt(lenSq));
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vec3F Min(Vec3F a, Vec3F b) => Vector3.Min(a, b);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vec3F Max(Vec3F a, Vec3F b) => Vector3.Max(a, b);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vec3F Clamp(Vec3F value, Vec3F min, Vec3F max) => Vector3.Clamp(value, min, max);
}

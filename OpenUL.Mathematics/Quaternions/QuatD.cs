using System.Numerics;
using System.Runtime.CompilerServices;
using OpenUL.Mathematics.Vectors;

namespace OpenUL.Mathematics;

public readonly record struct QuatD(double X, double Y, double Z, double W)
{
  private const double EpsilonSq = 1e-30;
  private const double SlerpDotThreshold = 0.9995;

  public static readonly QuatD Identity = new(0.0, 0.0, 0.0, 1.0);

  public double LengthSquared => X * X + Y * Y + Z * Z + W * W;
  public double Length => Math.Sqrt(LengthSquared);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public QuatD Normalized()
  {
    double lenSq = LengthSquared;
    if (lenSq <= EpsilonSq)
    {
      return Identity;
    }
    double inv = 1.0 / Math.Sqrt(lenSq);
    return new QuatD(X * inv, Y * inv, Z * inv, W * inv);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public QuatD Conjugate() => new QuatD(-X, -Y, -Z, W);

  public static QuatD FromAxisAngle(Vec3D axis, double angleRadians)
  {
    Vec3D n = axis.Normalized();
    double half = angleRadians * 0.5;
    double s = Math.Sin(half);
    double c = Math.Cos(half);
    return new QuatD(n.X * s, n.Y * s, n.Z * s, c);
  }

  public static QuatD FromYawPitchRoll(double yaw, double pitch, double roll)
  {
    double hy = yaw * 0.5;
    double hp = pitch * 0.5;
    double hr = roll * 0.5;

    double sy = Math.Sin(hy);
    double cy = Math.Cos(hy);
    double sp = Math.Sin(hp);
    double cp = Math.Cos(hp);
    double sr = Math.Sin(hr);
    double cr = Math.Cos(hr);

    double x = cy * sp * cr + sy * cp * sr;
    double y = sy * cp * cr - cy * sp * sr;
    double z = cy * cp * sr - sy * sp * cr;
    double w = cy * cp * cr + sy * sp * sr;
    return new QuatD(x, y, z, w);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public Vec3D Transform(Vec3D v)
  {
    Vec3D qv = new Vec3D(X, Y, Z);
    Vec3D t = 2.0 * Vec3D.Cross(qv, v);
    return v + W * t + Vec3D.Cross(qv, t);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public Vec3D InverseTransform(Vec3D v) => Conjugate().Transform(v);

  public static QuatD Slerp(QuatD a, QuatD b, double t)
  {
    double dot = a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;
    if (dot < 0.0)
    {
      b = new QuatD(-b.X, -b.Y, -b.Z, -b.W);
      dot = -dot;
    }

    if (dot > SlerpDotThreshold)
    {
      double lx = a.X + (b.X - a.X) * t;
      double ly = a.Y + (b.Y - a.Y) * t;
      double lz = a.Z + (b.Z - a.Z) * t;
      double lw = a.W + (b.W - a.W) * t;
      return new QuatD(lx, ly, lz, lw).Normalized();
    }

    double theta0 = Math.Acos(Math.Clamp(dot, -1.0, 1.0));
    double sinTheta0 = Math.Sin(theta0);
    double theta = theta0 * t;
    double s0 = Math.Sin(theta0 - theta) / sinTheta0;
    double s1 = Math.Sin(theta) / sinTheta0;

    double rx = a.X * s0 + b.X * s1;
    double ry = a.Y * s0 + b.Y * s1;
    double rz = a.Z * s0 + b.Z * s1;
    double rw = a.W * s0 + b.W * s1;
    return new QuatD(rx, ry, rz, rw);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public Quaternion ToQuaternion() => new Quaternion((float)X, (float)Y, (float)Z, (float)W);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static QuatD FromQuaternion(Quaternion q) => new QuatD(q.X, q.Y, q.Z, q.W);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static QuatD operator *(QuatD a, QuatD b)
  {
    double x = a.W * b.X + a.X * b.W + a.Y * b.Z - a.Z * b.Y;
    double y = a.W * b.Y - a.X * b.Z + a.Y * b.W + a.Z * b.X;
    double z = a.W * b.Z + a.X * b.Y - a.Y * b.X + a.Z * b.W;
    double w = a.W * b.W - a.X * b.X - a.Y * b.Y - a.Z * b.Z;
    return new QuatD(x, y, z, w);
  }
}

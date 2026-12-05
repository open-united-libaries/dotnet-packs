using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using OpenUL.Mathematics.Vectors;

namespace OpenUL.Mathematics.Matrices;

/// <summary>
/// SIMD-accelerated 4x4 single-precision matrix wrapping System.Numerics.Matrix4x4
/// with direct OpenUL Vec3F interop.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct Mat4x4F
{
  public Matrix4x4 Raw;

  public static Mat4x4F Identity => new Mat4x4F(Matrix4x4.Identity);

  public Mat4x4F(Matrix4x4 raw)
  {
    Raw = raw;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Mat4x4F CreateTranslation(Vec3F position) => new Mat4x4F(Matrix4x4.CreateTranslation(position));

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Mat4x4F CreateScale(Vec3F scale) => new Mat4x4F(Matrix4x4.CreateScale(scale));

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Mat4x4F CreateFromQuaternion(Quaternion rotation) => new Mat4x4F(Matrix4x4.CreateFromQuaternion(rotation));

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Mat4x4F CreateLookAt(Vec3F cameraPosition, Vec3F cameraTarget, Vec3F up)
  {
    return new Mat4x4F(Matrix4x4.CreateLookAt(cameraPosition, cameraTarget, up));
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Mat4x4F CreatePerspectiveFieldOfView(float fovRadians, float aspectRatio, float nearPlane, float farPlane)
  {
    return new Mat4x4F(Matrix4x4.CreatePerspectiveFieldOfView(fovRadians, aspectRatio, nearPlane, farPlane));
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Mat4x4F CreateOrthographicOffCenter(float left, float right, float bottom, float top, float zNear, float zFar)
  {
    return new Mat4x4F(Matrix4x4.CreateOrthographicOffCenter(left, right, bottom, top, zNear, zFar));
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public readonly Vec3F TransformPoint(Vec3F point) => Vector3.Transform(point, Raw);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public readonly Vec3F TransformDirection(Vec3F direction) => Vector3.TransformNormal(direction, Raw);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public readonly Mat4x4F Transpose() => new Mat4x4F(Matrix4x4.Transpose(Raw));

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public readonly bool TryInvert(out Mat4x4F inverse)
  {
    bool ok = Matrix4x4.Invert(Raw, out Matrix4x4 inv);
    inverse = new Mat4x4F(inv);
    return ok;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Mat4x4F operator *(Mat4x4F a, Mat4x4F b) => new Mat4x4F(a.Raw * b.Raw);

  public static implicit operator Matrix4x4(Mat4x4F value) => value.Raw;
  public static implicit operator Mat4x4F(Matrix4x4 value) => new Mat4x4F(value);
}

using System.Numerics;
using System.Runtime.InteropServices;

namespace RenderTest;

[StructLayout(LayoutKind.Sequential)]
public readonly record struct Vertex(Vector3 Position, Vector3 Normal, Vector2 UV);

public static class CubeMesh
{
  public static readonly Vertex[] Vertices =
  [
    // Front (+Z)
    new(new(-0.5f, -0.5f,  0.5f), new(0, 0,  1), new(0, 1)),
    new(new( 0.5f, -0.5f,  0.5f), new(0, 0,  1), new(1, 1)),
    new(new( 0.5f,  0.5f,  0.5f), new(0, 0,  1), new(1, 0)),
    new(new(-0.5f,  0.5f,  0.5f), new(0, 0,  1), new(0, 0)),

    // Back (-Z)
    new(new( 0.5f, -0.5f, -0.5f), new(0, 0, -1), new(0, 1)),
    new(new(-0.5f, -0.5f, -0.5f), new(0, 0, -1), new(1, 1)),
    new(new(-0.5f,  0.5f, -0.5f), new(0, 0, -1), new(1, 0)),
    new(new( 0.5f,  0.5f, -0.5f), new(0, 0, -1), new(0, 0)),

    // Right (+X)
    new(new( 0.5f, -0.5f,  0.5f), new( 1, 0, 0), new(0, 1)),
    new(new( 0.5f, -0.5f, -0.5f), new( 1, 0, 0), new(1, 1)),
    new(new( 0.5f,  0.5f, -0.5f), new( 1, 0, 0), new(1, 0)),
    new(new( 0.5f,  0.5f,  0.5f), new( 1, 0, 0), new(0, 0)),

    // Left (-X)
    new(new(-0.5f, -0.5f, -0.5f), new(-1, 0, 0), new(0, 1)),
    new(new(-0.5f, -0.5f,  0.5f), new(-1, 0, 0), new(1, 1)),
    new(new(-0.5f,  0.5f,  0.5f), new(-1, 0, 0), new(1, 0)),
    new(new(-0.5f,  0.5f, -0.5f), new(-1, 0, 0), new(0, 0)),

    // Top (+Y)
    new(new(-0.5f,  0.5f,  0.5f), new(0,  1, 0), new(0, 1)),
    new(new( 0.5f,  0.5f,  0.5f), new(0,  1, 0), new(1, 1)),
    new(new( 0.5f,  0.5f, -0.5f), new(0,  1, 0), new(1, 0)),
    new(new(-0.5f,  0.5f, -0.5f), new(0,  1, 0), new(0, 0)),

    // Bottom (-Y)
    new(new(-0.5f, -0.5f, -0.5f), new(0, -1, 0), new(0, 1)),
    new(new( 0.5f, -0.5f, -0.5f), new(0, -1, 0), new(1, 1)),
    new(new( 0.5f, -0.5f,  0.5f), new(0, -1, 0), new(1, 0)),
    new(new(-0.5f, -0.5f,  0.5f), new(0, -1, 0), new(0, 0)),
  ];

  public static readonly ushort[] Indices =
  [
    0,  1,  2,  2,  3,  0, // Front
    4,  5,  6,  6,  7,  4, // Back
    8,  9,  10, 10, 11, 8, // Right
    12, 13, 14, 14, 15, 12, // Left
    16, 17, 18, 18, 19, 16, // Top
    20, 21, 22, 22, 23, 20, // Bottom
  ];
}

using System.Numerics;

namespace OpenUL.Mathematics.Vectors;

public interface IVector4<TSelf> : IVector3<TSelf>
  where TSelf : IVector4<TSelf>;

public interface IVector4<TSelf, TElem> : IVector4<TSelf>, IVector3<TSelf, TElem>
  where TSelf : IVector4<TSelf, TElem>
  where TElem : INumber<TElem>
{
  public TElem W { get; set; }
}
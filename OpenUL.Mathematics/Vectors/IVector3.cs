using System.Numerics;

namespace OpenUL.Mathematics.Vectors;

public interface IVector3<TSelf> : IVector2<TSelf>
  where TSelf : IVector3<TSelf>;

public interface IVector3<TSelf, TElem> : IVector3<TSelf>, IVector2<TSelf, TElem>
  where TSelf : IVector3<TSelf, TElem>
  where TElem : INumber<TElem>
{
  public TElem Z { get; set; }
}
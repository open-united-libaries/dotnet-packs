using System.Numerics;

namespace OpenUL.Mathematics.Vectors;

public interface IVector2<TSelf> : IVector<TSelf>
  where TSelf : IVector2<TSelf>;

public interface IVector2<TSelf, TElem> : IVector2<TSelf>, IVector<TSelf, TElem>
  where TSelf : IVector2<TSelf, TElem>
  where TElem : INumber<TElem>
{
  public TElem X { get; set; }
  public TElem Y { get; set; }
}
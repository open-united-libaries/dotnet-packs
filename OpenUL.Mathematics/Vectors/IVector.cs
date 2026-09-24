using System.Numerics;

namespace OpenUL.Mathematics.Vectors;

public interface IVector<TSelf>
: IAdditionOperators<TSelf, TSelf, TSelf>,
  ISubtractionOperators<TSelf, TSelf, TSelf>,
  IMultiplyOperators<TSelf, TSelf, TSelf>,
  IDivisionOperators<TSelf, TSelf, TSelf>,
  IUnaryPlusOperators<TSelf, TSelf>,
  IUnaryNegationOperators<TSelf, TSelf>,
  IEquatable<TSelf>
  where TSelf : IVector<TSelf>;

public interface IVector<TSelf, TElem> : IVector<TSelf>
  where TSelf : IVector<TSelf, TElem>
  where TElem : INumber<TElem>
{
  TElem LengthSquared { get; }
  TElem this[int index] { get; set; }

  static abstract TElem Dot(TSelf a, TSelf b);
}

public interface IVectorLength<TSelf, TElem> : IVector<TSelf, TElem>
  where TSelf : IVector<TSelf, TElem>
  where TElem : INumber<TElem>, IRootFunctions<TElem>
{
  TElem Length => TElem.Sqrt(LengthSquared);
}

public interface IVectorCross<TSelf, TResult> : IVector<TSelf>
  where TSelf : IVector<TSelf>
  where TResult : IVector<TResult>
{
  static abstract TResult Cross(TSelf left, TSelf right);
}


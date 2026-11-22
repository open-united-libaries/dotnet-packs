using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using OpenUL.Mathematics;

namespace OpenUL.Utility.Unsafe;

unsafe public readonly struct Ptr<T> : IComparable<Ptr<T>>, IEquatable<Ptr<T>>, IFormattable, IParsable<Ptr<T>>, ISpanFormattable, ISpanParsable<Ptr<T>>, IUtf8SpanFormattable, IUtf8SpanParsable<Ptr<T>>, IAdditionOperators<Ptr<T>, Ptr<T>, Ptr<T>>, IAdditiveIdentity<Ptr<T>, Ptr<T>>, IBinaryInteger<Ptr<T>>, IBinaryNumber<Ptr<T>>, IBitwiseOperators<Ptr<T>, Ptr<T>, Ptr<T>>, IComparisonOperators<Ptr<T>, Ptr<T>, bool>, IEqualityOperators<Ptr<T>, Ptr<T>, bool>, IDecrementOperators<Ptr<T>>, IDivisionOperators<Ptr<T>, Ptr<T>, Ptr<T>>, IIncrementOperators<Ptr<T>>, IModulusOperators<Ptr<T>, Ptr<T>, Ptr<T>>, IMultiplicativeIdentity<Ptr<T>, Ptr<T>>, IMultiplyOperators<Ptr<T>, Ptr<T>, Ptr<T>>, INumber<Ptr<T>>, INumberBase<Ptr<T>>, ISubtractionOperators<Ptr<T>, Ptr<T>, Ptr<T>>, IUnaryPlusOperators<Ptr<T>, Ptr<T>>, IShiftOperators<Ptr<T>, int, Ptr<T>>, IMinMaxValue<Ptr<T>>, IUnsignedNumber<Ptr<T>>
where T : unmanaged
{
  private readonly T* Adress;
  private Ptr(T* adress)
  {
    Adress = adress;
  }

  public Ptr(ref T obj)
  {
    Adress = (T*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj);
  }

  public override bool Equals([NotNullWhen(true)] object? obj)
  {
    if (obj is not Ptr<T> ptr)
    {
      return false;
    }
    return Equals(ptr);
  }

  public override int GetHashCode()
    => ((nuint)this).GetHashCode();

  public static implicit operator Ptr<T>(T* adress)
    => new(adress);

  public static implicit operator Ptr<T>(nint adress)
    => new((T*)adress);

  public static implicit operator Ptr<T>(nuint adress)
    => new((T*)adress);

  public static implicit operator T*(Ptr<T> ptr)
    => ptr.Adress;

  public static implicit operator nint(Ptr<T> ptr)
    => (nint)ptr.Adress;

  public static implicit operator nuint(Ptr<T> ptr)
    => (nuint)ptr.Adress;

  public static Ptr<T> operator +(Ptr<T> left, Ptr<T> right)
    => (nuint)left + (nuint)right;

  public static Ptr<T> operator &(Ptr<T> left, Ptr<T> right)
    => (nuint)left & (nuint)right;

  public static Ptr<T> operator |(Ptr<T> left, Ptr<T> right)
    => (nuint)left | (nuint)right;

  public static Ptr<T> operator ^(Ptr<T> left, Ptr<T> right)
    => (nuint)left ^ (nuint)right;

  public static Ptr<T> operator ~(Ptr<T> value)
    => ~(nuint)value;

  public static bool operator >(Ptr<T> left, Ptr<T> right)
    => (nuint)left > (nuint)right;

  public static bool operator >=(Ptr<T> left, Ptr<T> right)
    => (nuint)left >= (nuint)right;

  public static bool operator <(Ptr<T> left, Ptr<T> right)
    => (nuint)left < (nuint)right;

  public static bool operator <=(Ptr<T> left, Ptr<T> right)
    => (nuint)left <= (nuint)right;

  public static Ptr<T> operator %(Ptr<T> left, Ptr<T> right)
    => (nuint)left % (nuint)right;

  public static Ptr<T> operator --(Ptr<T> value)
    => (nuint)value - 1;

  public static Ptr<T> operator /(Ptr<T> left, Ptr<T> right)
    => (nuint)left / (nuint)right;

  public static bool operator ==(Ptr<T> left, Ptr<T> right)
    => (nuint)left == (nuint)right;

  public static bool operator !=(Ptr<T> left, Ptr<T> right)
    => (nuint)left != (nuint)right;

  public static Ptr<T> operator ++(Ptr<T> value)
    => (nuint)value + 1;

  public static Ptr<T> operator *(Ptr<T> left, Ptr<T> right)
    => (nuint)left * (nuint)right;

  public static Ptr<T> operator -(Ptr<T> left, Ptr<T> right)
    => (nuint)left - (nuint)right;

  public static Ptr<T> operator +(Ptr<T> value)
    => (nuint)value;

  public static Ptr<T> operator <<(Ptr<T> value, int shiftAmount)
    => (nuint)value << shiftAmount;

  public static Ptr<T> operator >>(Ptr<T> value, int shiftAmount)
    => (nuint)value >> shiftAmount;

  public static Ptr<T> operator >>>(Ptr<T> value, int shiftAmount)
    => (nuint)value >>> shiftAmount;

  public static Ptr<T> operator -(Ptr<T> value)
    => unchecked(0 - (nuint)value);

  public ref T Value
  {
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    get => ref *Adress;
  }

  public static Ptr<T> AdditiveIdentity => (nuint)0;
  public static Ptr<T> One => (nuint)1;
  public static int Radix => 2;
  public static Ptr<T> Zero => (nuint)0;
  public static Ptr<T> MultiplicativeIdentity => (nuint)1;
  public static Ptr<T> MaxValue => nuint.MaxValue;
  public static Ptr<T> MinValue => nuint.MinValue;


  public T this[int index] => *(Adress + index);

  public Ptr<TResult> As<TResult>()
  where TResult : unmanaged
    => new((TResult*)Adress);

  public int CompareTo(Ptr<T> other)
    => ((nuint)this).CompareTo(other);

  public bool Equals(Ptr<T> other)
    => ((nuint)this).Equals(other);

  public string ToString(string? format, IFormatProvider? formatProvider)
    => ((nuint)this).ToString(format, formatProvider);

  public static Ptr<T> Parse(string s, IFormatProvider? provider)
    => nuint.Parse(s, provider);

  public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out Ptr<T> result)
  {
    var b = nuint.TryParse(s, provider, out var r);
    result = r;
    return b;
  }

  public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    => ((nuint)this).TryFormat(destination, out charsWritten, format, provider);

  public static Ptr<T> Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
    => nuint.Parse(s, provider);

  public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out Ptr<T> result)
  {
    var b = nuint.TryParse(s, provider, out var r);
    result = r;
    return b;
  }


  public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    => ((nuint)this).TryFormat(utf8Destination, out bytesWritten, format, provider);

  public static Ptr<T> Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider)
    => nuint.Parse(utf8Text, provider);

  public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, [MaybeNullWhen(false)] out Ptr<T> result)
  {
    var b = nuint.TryParse(utf8Text, provider, out var r);
    result = r;
    return b;
  }


  int IBinaryInteger<Ptr<T>>.GetByteCount()
    => sizeof(nuint);

  int IBinaryInteger<Ptr<T>>.GetShortestBitLength()
    => GetShortestBitLength((nuint)this);
  private static int GetShortestBitLength<TX>(TX value)
  where TX : IBinaryInteger<TX>
    => value.GetShortestBitLength();

  public static Ptr<T> PopCount(Ptr<T> value)
    => nuint.PopCount(value);

  public static Ptr<T> TrailingZeroCount(Ptr<T> value)
    => nuint.TrailingZeroCount(value);


  public static bool TryReadBigEndian(ReadOnlySpan<byte> source, bool isUnsigned, out Ptr<T> value)
  {
    var b = TryReadBigEndian<nuint>(source, isUnsigned, out var v);
    value = v;
    return b;
  }
  private static bool TryReadBigEndian<TX>(ReadOnlySpan<byte> source, bool isUnsigned, out TX value)
  where TX : IBinaryInteger<TX>
    => TX.TryReadBigEndian(source, isUnsigned, out value);


  public static bool TryReadLittleEndian(ReadOnlySpan<byte> source, bool isUnsigned, out Ptr<T> value)
  {
    var b = TryReadLittleEndian<nuint>(source, isUnsigned, out var v);
    value = v;
    return b;
  }
  private static bool TryReadLittleEndian<TX>(ReadOnlySpan<byte> source, bool isUnsigned, out TX value)
  where TX : IBinaryInteger<TX>
    => TX.TryReadLittleEndian(source, isUnsigned, out value);


  public bool TryWriteBigEndian(Span<byte> destination, out int bytesWritten)
    => TryWriteBigEndian<nuint>(this, destination, out bytesWritten);
  private static bool TryWriteBigEndian<TX>(TX value, Span<byte> destination, out int bytesWritten)
  where TX : IBinaryInteger<TX>
    => value.TryWriteBigEndian(destination, out bytesWritten);


  public bool TryWriteLittleEndian(Span<byte> destination, out int bytesWritten)
    => TryWriteLittleEndian<nuint>(this, destination, out bytesWritten);
  private static bool TryWriteLittleEndian<TX>(TX value, Span<byte> destination, out int bytesWritten)
  where TX : IBinaryInteger<TX>
    => value.TryWriteLittleEndian(destination, out bytesWritten);

  public static bool IsPow2(Ptr<T> value)
    => nuint.IsPow2(value);

  public static Ptr<T> Log2(Ptr<T> value)
    => nuint.Log2(value);

  public int CompareTo(object? obj)
    => ((nuint)this).CompareTo(obj);

  static Ptr<T> INumberBase<Ptr<T>>.Abs(Ptr<T> value)
    => value;

  public static bool IsCanonical(Ptr<T> value)
    => Number.IsCanonical<nuint>(value);

  public static bool IsComplexNumber(Ptr<T> value) => false;

  public static bool IsEvenInteger(Ptr<T> value)
    => nuint.IsEvenInteger(value);

  public static bool IsFinite(Ptr<T> value) => true;
  public static bool IsImaginaryNumber(Ptr<T> value) => false;
  public static bool IsInfinity(Ptr<T> value) => false;
  public static bool IsInteger(Ptr<T> value) => true;
  public static bool IsNaN(Ptr<T> value) => false;
  public static bool IsNegative(Ptr<T> value) => false;
  public static bool IsNegativeInfinity(Ptr<T> value) => false;

  public static bool IsNormal(Ptr<T> value)
    => Number.IsNormal<nuint>(value);

  public static bool IsOddInteger(Ptr<T> value)
    => nuint.IsOddInteger(value);

  public static bool IsPositive(Ptr<T> value) => true;

  public static bool IsPositiveInfinity(Ptr<T> value) => false;

  public static bool IsRealNumber(Ptr<T> value) => true;

  public static bool IsSubnormal(Ptr<T> value)
    => Number.IsSubnormal<nuint>(value);

  public static bool IsZero(Ptr<T> value) => value == (nuint)0;

  public static Ptr<T> MaxMagnitude(Ptr<T> x, Ptr<T> y)
    => Number.MaxMagnitude<nuint>(x, y);

  public static Ptr<T> MaxMagnitudeNumber(Ptr<T> x, Ptr<T> y)
    => Number.MaxMagnitudeNumber<nuint>(x, y);

  public static Ptr<T> MinMagnitude(Ptr<T> x, Ptr<T> y)
    => Number.MinMagnitude<nuint>(x, y);

  public static Ptr<T> MinMagnitudeNumber(Ptr<T> x, Ptr<T> y)
    => Number.MinMagnitudeNumber<nuint>(x, y);

  public static Ptr<T> Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider)
    => nuint.Parse(s, provider);

  public static Ptr<T> Parse(string s, NumberStyles style, IFormatProvider? provider)
    => nuint.Parse(s, provider);

  static bool INumberBase<Ptr<T>>.TryConvertFromChecked<TOther>(TOther value, [MaybeNullWhen(false)] out Ptr<T> result)
  {
    result = nuint.CreateChecked(value);
    return true;
  }

  static bool INumberBase<Ptr<T>>.TryConvertFromSaturating<TOther>(TOther value, [MaybeNullWhen(false)] out Ptr<T> result)
  {
    result = nuint.CreateSaturating(value);
    return true;
  }

  static bool INumberBase<Ptr<T>>.TryConvertFromTruncating<TOther>(TOther value, [MaybeNullWhen(false)] out Ptr<T> result)
  {
    result = nuint.CreateTruncating(value);
    return true;
  }

  static bool INumberBase<Ptr<T>>.TryConvertToChecked<TOther>(Ptr<T> value, [MaybeNullWhen(false)] out TOther result)
  {
    result = TOther.CreateChecked((nuint)value);
    return true;
  }

  static bool INumberBase<Ptr<T>>.TryConvertToSaturating<TOther>(Ptr<T> value, [MaybeNullWhen(false)] out TOther result)
  {
    result = TOther.CreateSaturating((nuint)value);
    return true;
  }

  static bool INumberBase<Ptr<T>>.TryConvertToTruncating<TOther>(Ptr<T> value, [MaybeNullWhen(false)] out TOther result)
  {
    result = TOther.CreateTruncating((nuint)value);
    return true;
  }

  public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, [MaybeNullWhen(false)] out Ptr<T> result)
  {
    var b = nuint.TryParse(s, style, provider, out var v);
    result = v;
    return b;
  }

  public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, [MaybeNullWhen(false)] out Ptr<T> result)
  {
    var b = nuint.TryParse(s, style, provider, out var v);
    result = v;
    return b;
  }
}
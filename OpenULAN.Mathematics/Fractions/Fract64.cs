using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;

namespace OpenULAN.Mathematics.Fractions;

public readonly struct Fract64 : INumber<Fract64>
{
  public readonly int Numerator;
  public readonly uint Denominator;
  public Fract64(int numerator, int denominator)
  {
    if (denominator == 0)
    {
      throw new DivideByZeroException("Denominator cannot be zero");
    }
    if (denominator < 0)
    {
      Numerator = -numerator;
      Denominator = (uint)-denominator;
    }
  }

  public Fract64(int upper, uint lower)
  {
    if (lower == 0)
    {
      throw new DivideByZeroException("Denominator cannot be zero");
    }
    Numerator = upper;
    Denominator = lower;
  }


  public Fract64 Reduce()
  {
    uint gcd = Algorithm.GreatestCommonDenominator((uint)Numerator, Denominator);
    var num = Numerator / (int)gcd;
    var den = Denominator / gcd;
    return new(num, den);
  }

  public double ToDouble() => (double)Numerator / (double)Denominator;
  public float ToSingle() => (float)Numerator / (float)Denominator;

  public int CompareTo(object? obj)
  {
    throw new NotImplementedException();
  }

  public int CompareTo(Fract64 other)
  {
    throw new NotImplementedException();
  }

  public static Fract64 Abs(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsCanonical(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsComplexNumber(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsEvenInteger(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsFinite(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsImaginaryNumber(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsInfinity(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsInteger(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsNaN(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsNegative(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsNegativeInfinity(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsNormal(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsOddInteger(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsPositive(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsPositiveInfinity(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsRealNumber(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsSubnormal(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static bool IsZero(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static Fract64 MaxMagnitude(Fract64 x, Fract64 y)
  {
    throw new NotImplementedException();
  }

  public static Fract64 MaxMagnitudeNumber(Fract64 x, Fract64 y)
  {
    throw new NotImplementedException();
  }

  public static Fract64 MinMagnitude(Fract64 x, Fract64 y)
  {
    throw new NotImplementedException();
  }

  public static Fract64 MinMagnitudeNumber(Fract64 x, Fract64 y)
  {
    throw new NotImplementedException();
  }

  public static Fract64 Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider)
  {
    throw new NotImplementedException();
  }

  public static Fract64 Parse(string s, NumberStyles style, IFormatProvider? provider)
  {
    throw new NotImplementedException();
  }

  public static bool TryConvertFromChecked<TOther>(TOther value, [MaybeNullWhen(false)] out Fract64 result) where TOther : INumberBase<TOther>
  {
    throw new NotImplementedException();
  }

  public static bool TryConvertFromSaturating<TOther>(TOther value, [MaybeNullWhen(false)] out Fract64 result) where TOther : INumberBase<TOther>
  {
    throw new NotImplementedException();
  }

  public static bool TryConvertFromTruncating<TOther>(TOther value, [MaybeNullWhen(false)] out Fract64 result) where TOther : INumberBase<TOther>
  {
    throw new NotImplementedException();
  }

  public static bool TryConvertToChecked<TOther>(Fract64 value, [MaybeNullWhen(false)] out TOther result) where TOther : INumberBase<TOther>
  {
    throw new NotImplementedException();
  }

  public static bool TryConvertToSaturating<TOther>(Fract64 value, [MaybeNullWhen(false)] out TOther result) where TOther : INumberBase<TOther>
  {
    throw new NotImplementedException();
  }

  public static bool TryConvertToTruncating<TOther>(Fract64 value, [MaybeNullWhen(false)] out TOther result) where TOther : INumberBase<TOther>
  {
    throw new NotImplementedException();
  }

  public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, [MaybeNullWhen(false)] out Fract64 result)
  {
    throw new NotImplementedException();
  }

  public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, [MaybeNullWhen(false)] out Fract64 result)
  {
    throw new NotImplementedException();
  }

  public bool Equals(Fract64 other)
  {
    throw new NotImplementedException();
  }

  public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
  {
    throw new NotImplementedException();
  }

  public string ToString(string? format, IFormatProvider? formatProvider)
  {
    throw new NotImplementedException();
  }

  public static Fract64 Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
  {
    throw new NotImplementedException();
  }

  public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out Fract64 result)
  {
    throw new NotImplementedException();
  }

  public static Fract64 Parse(string s, IFormatProvider? provider)
  {
    throw new NotImplementedException();
  }

  public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out Fract64 result)
  {
    throw new NotImplementedException();
  }

  public static implicit operator Fract64(int num)
    => new(num, 1);

  public static bool operator >(Fract64 left, Fract64 right)
  {
    throw new NotImplementedException();
  }

  public static bool operator >=(Fract64 left, Fract64 right)
  {
    throw new NotImplementedException();
  }

  public static bool operator <(Fract64 left, Fract64 right)
  {
    throw new NotImplementedException();
  }

  public static bool operator <=(Fract64 left, Fract64 right)
  {
    if (left.Denominator == right.Denominator)
    {
      return left.Numerator <= right.Numerator;
    }

    uint g = Algorithm.GreatestCommonDenominator(left.Denominator, right.Denominator);
    return g * right.Denominator * left.Numerator <= g * left.Denominator * right.Numerator;
  }

  public static Fract64 operator %(Fract64 left, Fract64 right)
  {
    if (left.Denominator == right.Denominator)
    {
      return new(left.Numerator % right.Numerator, left.Denominator);
    }

    uint lcm = Algorithm.LeastCommonMultiple(left.Denominator, right.Denominator);
    return new((int)(lcm / left.Denominator) * left.Numerator % (int)(lcm / right.Denominator) * right.Numerator, lcm);
  }

  public static Fract64 operator +(Fract64 left, Fract64 right)
  {
    if (left.Denominator == right.Denominator)
    {
      return new(left.Numerator + right.Numerator, left.Denominator);
    }

    uint lcm = Algorithm.LeastCommonMultiple(left.Denominator, right.Denominator);
    return new((int)(lcm / left.Denominator) * left.Numerator + (int)(lcm / right.Denominator) * right.Numerator, lcm);
  }

  public static Fract64 operator --(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static Fract64 operator /(Fract64 left, Fract64 right)
  {
    throw new NotImplementedException();
  }

  public static bool operator ==(Fract64 left, Fract64 right)
  {
    throw new NotImplementedException();
  }

  public static bool operator !=(Fract64 left, Fract64 right)
  {
    throw new NotImplementedException();
  }

  public static Fract64 operator ++(Fract64 value)
  {
    throw new NotImplementedException();
  }

  public static Fract64 operator *(Fract64 left, Fract64 right)
  {
    throw new NotImplementedException();

  }

  public static Fract64 operator -(Fract64 left, Fract64 right)
  {
    throw new NotImplementedException();

  }

  public static Fract64 operator -(Fract64 value)
  {
    return new(-value.Numerator, value.Denominator);
  }

  public static Fract64 operator +(Fract64 value)
  {
    return value;
  }

  public static readonly Fract64 One = new(1, 1);
  public static readonly Fract64 Zero = new(0, 1);
  public static readonly Fract64 AdditiveIdentity = Zero;
  public static readonly Fract64 MultiplicativeIdentity = One;
  public static readonly int Radix;

  static Fract64 INumberBase<Fract64>.One => One;
  static int INumberBase<Fract64>.Radix => Radix;
  static Fract64 INumberBase<Fract64>.Zero => Zero;
  static Fract64 IAdditiveIdentity<Fract64, Fract64>.AdditiveIdentity => AdditiveIdentity;
  static Fract64 IMultiplicativeIdentity<Fract64, Fract64>.MultiplicativeIdentity => MultiplicativeIdentity;
}
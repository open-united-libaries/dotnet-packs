using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;

namespace OpenUL.Mathematics;

public static class Number
{
  public static T Abs<T>(T value) where T : INumberBase<T> => T.Abs(value);
  public static int Sign<T>(T value) where T : INumber<T> => T.Sign(value);
  public static T CopySign<T>(T value, T sign) where T : INumber<T> => T.CopySign(value, sign);
  public static T Clamp<T>(T value, T min, T max) where T : INumber<T> => T.Clamp(value, min, max);


  public static T Max<T>(T x, T y) where T : INumber<T> => T.Max(x, y);
  public static T MaxNumber<T>(T x, T y) where T : INumber<T> => T.MaxNumber(x, y);
  public static T MaxMagnitude<T>(T x, T y) where T : INumberBase<T> => T.MaxMagnitude(x, y);
  public static T MaxMagnitudeNumber<T>(T x, T y) where T : INumberBase<T> => T.MaxMagnitudeNumber(x, y);
  public static T Min<T>(T x, T y) where T : INumber<T> => T.Min(x, y);
  public static T MinNumber<T>(T x, T y) where T : INumber<T> => T.MinNumber(x, y);
  public static T MinMagnitude<T>(T x, T y) where T : INumberBase<T> => T.MinMagnitude(x, y);
  public static T MinMagnitudeNumber<T>(T x, T y) where T : INumberBase<T> => T.MinMagnitudeNumber(x, y);


  public static bool IsCanonical<T>(T value) where T : INumberBase<T> => T.IsCanonical(value);
  public static bool IsComplexNumber<T>(T value) where T : INumberBase<T> => T.IsComplexNumber(value);
  public static bool IsEvenInteger<T>(T value) where T : INumberBase<T> => T.IsEvenInteger(value);
  public static bool IsFinite<T>(T value) where T : INumberBase<T> => T.IsFinite(value);
  public static bool IsImaginaryNumber<T>(T value) where T : INumberBase<T> => T.IsImaginaryNumber(value);
  public static bool IsInfinity<T>(T value) where T : INumberBase<T> => T.IsInfinity(value);
  public static bool IsInteger<T>(T value) where T : INumberBase<T> => T.IsInteger(value);
  public static bool IsNaN<T>(T value) where T : INumberBase<T> => T.IsNaN(value);
  public static bool IsNegative<T>(T value) where T : INumberBase<T> => T.IsNegative(value);
  public static bool IsNegativeInfinity<T>(T value) where T : INumberBase<T> => T.IsNegativeInfinity(value);
  public static bool IsNormal<T>(T value) where T : INumberBase<T> => T.IsNormal(value);
  public static bool IsOddInteger<T>(T value) where T : INumberBase<T> => T.IsOddInteger(value);
  public static bool IsPositive<T>(T value) where T : INumberBase<T> => T.IsPositive(value);
  public static bool IsPositiveInfinity<T>(T value) where T : INumberBase<T> => T.IsPositiveInfinity(value);
  public static bool IsRealNumber<T>(T value) where T : INumberBase<T> => T.IsRealNumber(value);
  public static bool IsSubnormal<T>(T value) where T : INumberBase<T> => T.IsSubnormal(value);
  public static bool IsZero<T>(T value) where T : INumberBase<T> => T.IsZero(value);


  public static TTo CreateChecked<TFrom, TTo>(TFrom value)
    where TFrom : INumberBase<TFrom>
    where TTo : INumberBase<TTo>
    => TTo.CreateChecked(value);

  public static TTo CreateSaturating<TFrom, TTo>(TFrom value)
    where TFrom : INumberBase<TFrom>
    where TTo : INumberBase<TTo>
    => TTo.CreateSaturating(value);

  public static TTo CreateTruncating<TFrom, TTo>(TFrom value)
    where TFrom : INumberBase<TFrom>
    where TTo : INumberBase<TTo>
    => TTo.CreateTruncating(value);


  public static T Parse<T>(string s, IFormatProvider? provider) where T : INumberBase<T>
    => T.Parse(s, provider);

  public static T Parse<T>(string s, NumberStyles style, IFormatProvider? provider) where T : INumberBase<T>
    => T.Parse(s, style, provider);

  public static T Parse<T>(ReadOnlySpan<char> s, IFormatProvider? provider) where T : INumberBase<T>
    => T.Parse(s, provider);

  public static T Parse<T>(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider) where T : INumberBase<T>
    => T.Parse(s, style, provider);

  public static bool TryParse<T>([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out T result)
    where T : INumberBase<T>
    => T.TryParse(s, provider, out result);

  public static bool TryParse<T>(string? s, NumberStyles style, IFormatProvider? provider, [MaybeNullWhen(false)] out T result)
    where T : INumberBase<T>
    => T.TryParse(s, style, provider, out result);

  public static bool TryParse<T>(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out T result)
    where T : INumberBase<T>
    => T.TryParse(s, provider, out result);

  public static bool TryParse<T>(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, [MaybeNullWhen(false)] out T result)
    where T : INumberBase<T>
    => T.TryParse(s, style, provider, out result);
}
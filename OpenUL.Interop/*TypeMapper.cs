using System;
using System.Collections.Generic;
using System.Linq;
using CppAst;

namespace OpenUL.Interop;

internal enum Conv
{
  None,
  Bool,
  Utf8
}

// Raw    = blittable type used in the DllImport signature
// Public = type exposed on the generated wrapper
internal readonly struct Mapped
{
  public readonly string Raw;      // blittable type in the DllImport signature
  public readonly string Public;   // type exposed on the wrapper
  public readonly Conv Conv;

  public Mapped(string raw, string pub, Conv conv)
  {
    Raw = raw; Public = pub; Conv = conv;
  }

  public static Mapped Same(string t) => new Mapped(t, t, Conv.None);
}

internal sealed class ImportedType
{
  public string CppName { get; }
  public string ManagedName { get; }
  public bool IsOpaque { get; }

  public ImportedType(string cppName, string managedName, bool isOpaque)
  {
    CppName = cppName; ManagedName = managedName; IsOpaque = isOpaque;
  }
}

internal sealed class ImportIndex
{
  private readonly Dictionary<string, ImportedType> _types = new();
  public void Add(ImportedType t) => _types[t.CppName] = t;
  public bool TryGet(string cppName, out ImportedType t) => _types.TryGetValue(cppName, out t!);
}

internal sealed class UnsupportedTypeException(string message) : Exception(message);

internal sealed class TypeMapper(ImportIndex index)
{
  private static readonly Dictionary<string, string> WellKnownTypedefs = new()
  {
    ["size_t"] = "nuint",
    ["ssize_t"] = "nint",
    ["ptrdiff_t"] = "nint",
    ["intptr_t"] = "nint",
    ["uintptr_t"] = "nuint",
  };

  public Mapped Map(CppType type) => type switch
  {
    CppQualifiedType q => Map(q.ElementType),
    CppTypedef td => WellKnownTypedefs.TryGetValue(td.Name, out var wk)
      ? Mapped.Same(wk)
      : Map(td.ElementType),
    CppPrimitiveType p => MapPrimitive(p.Kind),
    CppEnum e => index.TryGet(e.Name, out var imp)
      ? Mapped.Same(imp.ManagedName)
      : Map(e.IntegerType),            // ABI-safe fallback
    CppClass c => index.TryGet(c.Name, out var ci)
      ? Mapped.Same(ci.ManagedName)
      : throw new UnsupportedTypeException($"'{c.Name}' is used by value but is not a [CppImport] type"),
    CppPointerType p => MapPointer(p.ElementType),
    CppReferenceType r => MapPointer(r.ElementType),
    CppArrayType a => MapPointer(a.ElementType),         // parameter decay
    CppFunctionType f => MapFunctionPointer(f),
    _ => throw new UnsupportedTypeException($"unsupported type '{type.GetDisplayName()}'"),
  };

  private Mapped MapPointer(CppType element)
  {
    if (IsConstChar(element))
      return new Mapped("byte*", "string?", Conv.Utf8);

    var inner = Unwrap(element);

    if (inner is CppFunctionType fn)
      return MapFunctionPointer(fn);

    if (inner is CppClass c)
    {
      if (index.TryGet(c.Name, out var imp))
        return Mapped.Same(imp.IsOpaque ? imp.ManagedName : imp.ManagedName + "*");
      return Mapped.Same("void*");                     // foreign opaque struct
    }

    return Mapped.Same(Map(element).Raw + "*");
  }

  private Mapped MapFunctionPointer(CppFunctionType f)
  {
    var parts = f.Parameters.Select(p => Map(p.Type).Raw).Append(Map(f.ReturnType).Raw);
    return Mapped.Same($"delegate* unmanaged[Cdecl]<{string.Join(", ", parts)}>");
  }

  private static Mapped MapPrimitive(CppPrimitiveKind k) => k switch
  {
    CppPrimitiveKind.Void => Mapped.Same("void"),
    CppPrimitiveKind.Bool => new Mapped("byte", "bool", Conv.Bool),
    CppPrimitiveKind.Char or CppPrimitiveKind.UnsignedChar => Mapped.Same("byte"),
    CppPrimitiveKind.Short => Mapped.Same("short"),
    CppPrimitiveKind.UnsignedShort => Mapped.Same("ushort"),
    CppPrimitiveKind.Int => Mapped.Same("int"),
    CppPrimitiveKind.UnsignedInt => Mapped.Same("uint"),
    CppPrimitiveKind.LongLong => Mapped.Same("long"),
    CppPrimitiveKind.UnsignedLongLong => Mapped.Same("ulong"),
    CppPrimitiveKind.Float => Mapped.Same("float"),
    CppPrimitiveKind.Double => Mapped.Same("double"),
    _ => throw new UnsupportedTypeException($"primitive '{k}' has no portable C# equivalent"),
  };

  public static CppType Unwrap(CppType t)
  {
    while (true)
    {
      switch (t)
      {
        case CppQualifiedType q: t = q.ElementType; break;
        case CppTypedef d: t = d.ElementType; break;
        default: return t;
      }
    }
  }

  private static bool IsConstChar(CppType t)
  {
    bool isConst = false;
    while (true)
    {
      switch (t)
      {
        case CppQualifiedType q:
          isConst |= q.Qualifier == CppTypeQualifier.Const;
          t = q.ElementType; break;
        case CppTypedef d: t = d.ElementType; break;
        case CppPrimitiveType { Kind: CppPrimitiveKind.Char }: return isConst;
        default: return false;
      }
    }
  }

  /// <summary>True if t is T* / T& where T is the named class.</summary>
  public static bool PointsTo(CppType t, string cppName) => Unwrap(t) switch
  {
    CppPointerType p => Unwrap(p.ElementType) is CppClass c && c.Name == cppName,
    CppReferenceType r => Unwrap(r.ElementType) is CppClass c && c.Name == cppName,
    _ => false,
  };
}
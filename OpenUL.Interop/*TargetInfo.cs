using System;
using Microsoft.CodeAnalysis;

namespace OpenUL.Interop;

internal sealed class TargetInfo : IEquatable<TargetInfo>
{
  public string Namespace { get; }      // "" for the global namespace
  public string Name { get; }
  public bool IsStaticClass { get; }
  public string Header { get; }
  public string Library { get; }
  public string CppName { get; }
  public string? Prefix { get; }        // null = default
  public string SourceFile { get; }     // declaring file, to resolve relative header paths

  public string FullName => "global::" + (Namespace.Length > 0 ? Namespace + "." : "") + Name;

  public TargetInfo(
    string ns, string name,
    bool isStatic, string header,
    string library, string cppName,
    string? prefix, string sourceFile
  )
  {
    Namespace = ns; Name = name; IsStaticClass = isStatic; Header = header;
    Library = library; CppName = cppName; Prefix = prefix; SourceFile = sourceFile;
  }

  public static TargetInfo From(GeneratorAttributeSyntaxContext ctx)
  {
    var sym = (INamedTypeSymbol)ctx.TargetSymbol;
    var attr = ctx.Attributes[0];

    string header = (string)attr.ConstructorArguments[0].Value!;
    string library = (string)attr.ConstructorArguments[1].Value!;
    string? cppName = null, prefix = null;

    foreach (var kv in attr.NamedArguments)
    {
      switch (kv.Key)
      {
        case "CppName": cppName = kv.Value.Value as string; break;
        case "Prefix": prefix = kv.Value.Value as string; break;
      }
    }

    return new TargetInfo(
      sym.ContainingNamespace.IsGlobalNamespace ? "" : sym.ContainingNamespace.ToDisplayString(),
      sym.Name,
      sym.IsStatic,
      header,
      library,
      cppName ?? sym.Name,
      prefix,
      ctx.TargetNode.SyntaxTree.FilePath
    );
  }

  public bool Equals(TargetInfo? o)
    => o is not null
      && Namespace == o.Namespace
      && Name == o.Name
      && IsStaticClass == o.IsStaticClass
      && Header == o.Header
      && Library == o.Library
      && CppName == o.CppName
      && Prefix == o.Prefix
      && SourceFile == o.SourceFile;

  public override bool Equals(object? obj) => Equals(obj as TargetInfo);

  public override int GetHashCode()
  {
    unchecked
    {
      int h = 17;
      ReadOnlySpan<string?> strings = [Namespace, Name, Header, Library, CppName, Prefix, SourceFile];
      foreach (var s in strings)
      {
        h = h * 31 + (s?.GetHashCode() ?? 0);
      }
      return h * 31 + (IsStaticClass ? 1 : 0);
    }
  }
}
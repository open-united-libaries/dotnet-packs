namespace OpenUL.Interop;

[AttributeUsage(AttributeTargets.Struct | AttributeTargets.Class)]
internal sealed class CppImportAttribute(string header, string library) : Attribute
{
  public string Header { get; } = header;
  public string Library { get; } = library;
  public string? CppName { get; set; }   // defaults to the C# type name
  public string? Prefix { get; set; }    // defaults to "{CppName}_" for structs
}
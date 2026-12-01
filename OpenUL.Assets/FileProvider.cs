using System.ComponentModel;
using Microsoft.Win32.SafeHandles;

namespace OpenUL.Assets;

public class FileProvider : IAssetProvider<string>
{
  public string RootPath { get; set; }
  public FileProvider(string? rootPath = null)
  {
    RootPath = rootPath ?? string.Empty;
  }

  public void Dispose() { }
  public ValueTask DisposeAsync() => ValueTask.CompletedTask;


  public Stream Get(string lookup, StreamLookupMode mode)
  {
    var fileMode = mode switch
    {
      StreamLookupMode.Find => FileMode.Open,
      StreamLookupMode.Create => FileMode.Create,
      StreamLookupMode.FindOrCreate => FileMode.OpenOrCreate,
      _ => throw new InvalidEnumArgumentException(nameof(mode), (int)mode, typeof(StreamLookupMode)),
    };
    return new FileStream(Path.Combine(RootPath, lookup), fileMode);
  }
}
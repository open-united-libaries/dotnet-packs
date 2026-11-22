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

  public void Dispose()
  {
    DisposeStreams();
  }
  public ValueTask DisposeAsync()
  {
    return DisposeStreamsAsync();
  }


  private readonly List<Stream> OpenStreams = new();
  public Stream OwnedStream(string lookup, StreamLookupMode mode)
  {
    var stream = DetachedStream(lookup, mode);
    OpenStreams.Add(stream);
    return stream;
  }
  public Stream DetachedStream(string lookup, StreamLookupMode mode)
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

  public void DisposeStreams()
  {
    for (int i = 0; i < OpenStreams.Count; i++)
    {
      OpenStreams[i].Dispose();
    }
    OpenStreams.Clear();
  }
  public ValueTask DisposeStreamsAsync()
  {
    var tasks = new Task[OpenStreams.Count];
    for (int i = 0; i < OpenStreams.Count; i++)
    {
      tasks[i] = OpenStreams[i].DisposeAsync().AsTask();
    }
    OpenStreams.Clear();
    return new(Task.WhenAll(tasks));
  }
}
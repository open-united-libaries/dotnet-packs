using System.Text;

namespace OpenUL.Assets;

public sealed class Text
: IAssetLoader<string>,
  IAssetLoader<string, Encoding?>,
  IAssetSaver<ReadOnlySpan<char>>,
  IAssetSaver<ReadOnlySpan<char>, Encoding?>,
  IAssetLoaderAsync<string>,
  IAssetLoaderAsync<string, Encoding?>,
  IAssetSaverAsync<string>,
  IAssetSaverAsync<string, Encoding?>
{
  public static string Load(Stream stream)
    => Load(stream, null);

  public static string Load(Stream stream, Encoding? options)
  {
    using var reader = new StreamReader(stream, options, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
    return reader.ReadToEnd();
    // long length = stream.Length - stream.Position;

    // string.Create((int)stream.Length, (Stream: stream, Encoding: options), (span, state) =>
    // {
    //   var decoder = state.Encoding.GetDecoder();
    //   int pos = 0;
    //   int b;
    //   while ((b = state.Stream.ReadByte()) >= 0)
    //   {
    //     byte c = (byte)b;
    //     pos += decoder.GetChars(new ReadOnlySpan<byte>(in c), span.Slice(pos), flush: false);
    //   }

    //   decoder.GetChars([], span.Slice(pos), flush: true);
    // });
  }

  public static void Save(Stream stream, ReadOnlySpan<char> asset)
    => Save(stream, asset, null);

  public static void Save(Stream stream, ReadOnlySpan<char> asset, Encoding? options)
  {
    using var writer = new StreamWriter(stream, options, leaveOpen: true);
    writer.Write(asset);
  }

  public static Task<string> LoadAsync(Stream stream)
  => LoadAsync(stream, null);

  public static Task<string> LoadAsync(Stream stream, Encoding? options)
  {
    using var reader = new StreamReader(stream, options, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
    return reader.ReadToEndAsync();
  }

  public static Task SaveAsync(Stream stream, string asset)
    => SaveAsync(stream, asset, null);

  public static Task SaveAsync(Stream stream, string asset, Encoding? options)
  {
    using var writer = new StreamWriter(stream, options, leaveOpen: true);
    return writer.WriteAsync(asset);
  }
}
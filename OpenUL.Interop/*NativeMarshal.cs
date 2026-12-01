namespace OpenUL.Interop;

internal static class NativeMarshal
{
  public static byte[]? ToUtf8Z(string? s)
  {
    if (s is null) return null;
    var buf = new byte[System.Text.Encoding.UTF8.GetByteCount(s) + 1];
    System.Text.Encoding.UTF8.GetBytes(s, 0, s.Length, buf, 0);
    return buf;
  }
}
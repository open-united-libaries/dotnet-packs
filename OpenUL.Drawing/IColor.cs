namespace OpenUL.Drawing;

public interface IColor<T>
{
  T this[int channel] { get; set; }
  int GetChannelCount();
}

public interface IColor<TSelf, T> : IColor<T>
where TSelf : IColor<TSelf, T>
{
  static abstract TSelf Create(ReadOnlySpan<T> channels);
}
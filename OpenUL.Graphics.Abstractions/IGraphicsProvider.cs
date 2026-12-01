namespace OpenUL.Graphics;

public interface IGraphicsProvider
{
  static abstract IGraphicsBackend Backend { get; }
}
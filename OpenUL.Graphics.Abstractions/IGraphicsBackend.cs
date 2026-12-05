namespace OpenUL.Graphics;

public interface IGraphicsBackend
{
  bool IsSupported { get; }
  string Name { get; }

  IGraphicsDevice CreateDevice(GraphicsDeviceOptions options = default);
}

namespace OpenUL.Graphics;

public interface IBindGroupLayout : IDisposable
{
  IBindGroup CreateBindGroup(BindGroupEntry[] entries);
}

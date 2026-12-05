namespace OpenUL.Graphics;

public readonly record struct TextureDesc(int Width, int Height, TextureFormat Format, TextureUsage Usage, int MipLevels = 1);

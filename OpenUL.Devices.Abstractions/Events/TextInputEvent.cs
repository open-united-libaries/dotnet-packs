using System.Text;

namespace OpenUL.Devices.Events;

public readonly record struct TextInputEventArgs(Rune Character);

public delegate void TextInputEventHandler(TextInputEventArgs args);

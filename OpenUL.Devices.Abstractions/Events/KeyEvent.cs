namespace OpenUL.Devices.Events;

public readonly record struct KeyEventArgs(Key Key, int ScanCode, KeyModifiers Modifiers, bool IsRepeat);

public delegate void KeyEventHandler(KeyEventArgs args);

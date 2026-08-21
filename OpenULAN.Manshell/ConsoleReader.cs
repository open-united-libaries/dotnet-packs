using System.Text;

namespace OpenULAN.Manshell;

internal static class ConsoleReader
{
  private enum ScopeKind
  {
    None,
    Type,
    Array,
    String,
  }

  public static string ReadColoredLine()
  {

    var input = new StringBuilder();
    int cursor = 0;

    // Tracks the terminal's true cursor position for logical index `screenCursor`.
    // Re-synced from Console.CursorLeft/Top after every raw write instead of being
    // predicted, so real wrapping/scrolling (which the terminal already handles
    // correctly on its own) is simply observed rather than modeled.
    int screenLeft = Console.CursorLeft;
    int screenTop = Console.CursorTop;
    int screenCursor = 0;

    var history = CommandHistory.All;
    int historyIndex = history.Count;
    string draft = "";

    void MoveTo(int targetIndex)
    {
      int delta = targetIndex - screenCursor;
      if (delta == 0)
      {
        return;
      }

      int width = int.Max(Console.BufferWidth, 1);
      int total = screenLeft + delta;
      int newLeft = ((total % width) + width) % width;
      int newTop = screenTop + (total - newLeft) / width;
      newTop = int.Clamp(newTop, 0, Console.BufferHeight - 1);

      try
      {
        Console.SetCursorPosition(newLeft, newTop);
      }
      catch (ArgumentOutOfRangeException)
      {
        return;
      }

      screenLeft = newLeft;
      screenTop = newTop;
      screenCursor = targetIndex;
    }

    void WriteFrom(int fromIndex, int clearTrailing)
    {
      MoveTo(fromIndex);
      for (int i = fromIndex; i < input.Length; i++)
      {
        Console.ForegroundColor = GetColor(input.ToString(0, i), input[i]);
        Console.Write(input[i]);
      }
      for (int i = 0; i < clearTrailing; i++)
      {
        Console.Write(' ');
      }

      screenLeft = Console.CursorLeft;
      screenTop = Console.CursorTop;
      screenCursor = input.Length + clearTrailing;

      MoveTo(cursor);
    }

    void ReplaceInput(string text)
    {
      int oldLength = input.Length;
      input.Clear();
      input.Append(text);
      cursor = input.Length;
      WriteFrom(0, int.Max(0, oldLength - input.Length));
    }

    while (true)
    {
      var key = Console.ReadKey(intercept: true);

      if (key.Key == ConsoleKey.Enter)
      {
        break;
      }

      if (key.Key == ConsoleKey.LeftArrow)
      {
        if (cursor > 0)
        {
          cursor--;
          MoveTo(cursor);
        }
        continue;
      }

      if (key.Key == ConsoleKey.RightArrow)
      {
        if (cursor < input.Length)
        {
          cursor++;
          MoveTo(cursor);
        }
        continue;
      }

      if (key.Key == ConsoleKey.Home)
      {
        cursor = 0;
        MoveTo(cursor);
        continue;
      }

      if (key.Key == ConsoleKey.End)
      {
        cursor = input.Length;
        MoveTo(cursor);
        continue;
      }

      if (key.Key == ConsoleKey.UpArrow)
      {
        if (history.Count == 0)
        {
          continue;
        }
        if (historyIndex == history.Count)
        {
          draft = input.ToString();
        }
        if (historyIndex > 0)
        {
          historyIndex--;
          ReplaceInput(history[historyIndex]);
        }
        continue;
      }

      if (key.Key == ConsoleKey.DownArrow)
      {
        if (historyIndex >= history.Count)
        {
          continue;
        }
        historyIndex++;
        ReplaceInput(historyIndex == history.Count ? draft : history[historyIndex]);
        continue;
      }

      if (key.Key == ConsoleKey.LeftArrow && key.Modifiers.HasFlag(ConsoleModifiers.Control))
      {
        int start = FindWordStart(input, cursor);
        if (start < cursor)
        {
          cursor = start;
          MoveTo(cursor);
        }
        continue;
      }

      if (key.Key == ConsoleKey.RightArrow && key.Modifiers.HasFlag(ConsoleModifiers.Control))
      {
        int end = FindWordEnd(input, cursor);
        if (end > cursor)
        {
          cursor = end;
          MoveTo(cursor);
        }
        continue;
      }

      if (key.Key == ConsoleKey.Backspace && key.Modifiers.HasFlag(ConsoleModifiers.Control))
      {
        int start = FindWordStart(input, cursor);
        if (start < cursor)
        {
          int removed = cursor - start;
          input.Remove(start, removed);
          cursor = start;
          WriteFrom(cursor, removed);
        }
        continue;
      }

      if (key.Key == ConsoleKey.Delete && key.Modifiers.HasFlag(ConsoleModifiers.Control))
      {
        int end = FindWordEnd(input, cursor);
        if (end > cursor)
        {
          int removed = end - cursor;
          input.Remove(cursor, removed);
          WriteFrom(cursor, removed);
        }
        continue;
      }

      if (key.Key == ConsoleKey.Delete)
      {
        if (cursor < input.Length)
        {
          input.Remove(cursor, 1);
          WriteFrom(cursor, 1);
        }
        continue;
      }

      if (key.Key == ConsoleKey.Backspace)
      {
        if (cursor == 0)
        {
          continue;
        }
        input.Remove(cursor - 1, 1);
        cursor--;
        WriteFrom(cursor, 1);
        continue;
      }

      if (char.IsControl(key.KeyChar))
      {
        continue;
      }

      input.Insert(cursor, key.KeyChar);
      cursor++;
      WriteFrom(cursor - 1, 0);
    }

    Console.ResetColor();
    Console.WriteLine();

    var line = input.ToString();
    CommandHistory.Add(line);
    return line;
  }

  // Word-boundary helpers for Ctrl+Backspace / Ctrl+Delete: skip whitespace adjacent to
  // the cursor, then consume one contiguous run of the same character class (word chars
  // vs. symbol chars), so deletion stops at the next symbol/whitespace boundary.
  private static int FindWordStart(StringBuilder input, int cursor)
  {
    int start = cursor;
    while (start > 0 && char.IsWhiteSpace(input[start - 1]))
    {
      start--;
    }
    if (start > 0)
    {
      bool word = IsWordChar(input[start - 1]);
      while (start > 0 && !char.IsWhiteSpace(input[start - 1]) && IsWordChar(input[start - 1]) == word)
      {
        start--;
      }
    }
    return start;
  }

  private static int FindWordEnd(StringBuilder input, int cursor)
  {
    int end = cursor;
    int n = input.Length;
    while (end < n && char.IsWhiteSpace(input[end]))
    {
      end++;
    }
    if (end < n)
    {
      bool word = IsWordChar(input[end]);
      while (end < n && !char.IsWhiteSpace(input[end]) && IsWordChar(input[end]) == word)
      {
        end++;
      }
    }
    return end;
  }

  private static bool IsWordChar(char c) => char.IsLetterOrDigit(c) || c == '_';

  private static ConsoleColor GetColor(ReadOnlySpan<char> typedSoFar, char c)
  {
    if (c is Syntax.TypeStart or Syntax.TypeEnd or Syntax.ArrayStart or Syntax.ArrayEnd)
    {
      return ConsoleColor.DarkGray;
    }

    if (char.IsNumber(c))
    {
      return ConsoleColor.Green;
    }

    if (c is Syntax.StringDelimiter)
    {
      return ConsoleColor.Red;
    }

    var (bracket, argIndex, inToken) = ScanState(typedSoFar);

    if (bracket == ScopeKind.Type)
    {
      return ConsoleColor.DarkGreen;
    }

    if (bracket == ScopeKind.String)
    {
      return ConsoleColor.DarkRed;
    }

    int effectiveArgIndex = inToken ? argIndex : argIndex + 1;
    return effectiveArgIndex == 0 ? ConsoleColor.DarkBlue : ConsoleColor.White;
  }

  // Walks the already-typed text using the same token/separator rules as Parser
  // so the live coloring of the next keystroke matches how the line will parse.
  private static (ScopeKind Bracket, int ArgIndex, bool InToken) ScanState(ReadOnlySpan<char> text)
  {
    ScopeKind scope = ScopeKind.None;
    int depth = 0;
    int argIndex = -1;
    bool inToken = false;

    foreach (char c in text)
    {
      if (scope == ScopeKind.None)
      {
        if (c == Syntax.End)
        {
          argIndex = -1;
          inToken = false;
          continue;
        }
        if (c == ' ')
        {
          inToken = false;
          continue;
        }
        if (!inToken)
        {
          argIndex++;
          inToken = true;
        }
        switch (c)
        {
          case Syntax.TypeStart:
            scope = ScopeKind.Type;
            depth = 1;
            break;

          case Syntax.ArrayStart:
            scope = ScopeKind.Array;
            depth = 1;
            break;

          case Syntax.StringDelimiter:
            scope = ScopeKind.String;
            depth = 1;
            break;
        }
        continue;
      }

      char startCh = scope switch
      {
        ScopeKind.Type => Syntax.TypeStart,
        ScopeKind.Array => Syntax.ArrayStart,
        ScopeKind.String => Syntax.StringDelimiter,
        _ => '\0',
      };
      char endCh = scope switch
      {
        ScopeKind.Type => Syntax.TypeEnd,
        ScopeKind.Array => Syntax.ArrayEnd,
        ScopeKind.String => Syntax.StringDelimiter,
        _ => '\0',
      };

      if (c == startCh && startCh != endCh)
      {
        depth++;
      }
      else if (c == endCh)
      {
        depth--;
        if (depth == 0)
        {
          scope = ScopeKind.None;
          inToken = false;
        }
      }
    }

    return (scope, argIndex, inToken);
  }
}

public static class Ansi
{
    public const string Esc = "\x1b";
    public const string Reset = "\x1b[0m";

    // Text Styles
    public static AnsiText Bold(this string text) => AnsiText.FromStyle(text, 1);
    public static AnsiText Dim(this string text) => AnsiText.FromStyle(text, 2);
    public static AnsiText Italic(this string text) => AnsiText.FromStyle(text, 3);
    public static AnsiText Underline(this string text) => AnsiText.FromStyle(text, 4);
    public static AnsiText Blink(this string text) => AnsiText.FromStyle(text, 5);
    public static AnsiText RapidBlink(this string text) => AnsiText.FromStyle(text, 6);
    public static AnsiText Invert(this string text) => AnsiText.FromStyle(text, 7);
    public static AnsiText Hidden(this string text) => AnsiText.FromStyle(text, 8);
    public static AnsiText Strikethrough(this string text) => AnsiText.FromStyle(text, 9);
    public static AnsiText DoubleUnderline(this string text) => AnsiText.FromStyle(text, 21);
    public static AnsiText Overline(this string text) => AnsiText.FromStyle(text, 53);

    // Standard Foreground Colors
    public static AnsiText Black(this string text) => AnsiText.FromStyle(text, 30);
    public static AnsiText Red(this string text) => AnsiText.FromStyle(text, 31);
    public static AnsiText Green(this string text) => AnsiText.FromStyle(text, 32);
    public static AnsiText Yellow(this string text) => AnsiText.FromStyle(text, 33);
    public static AnsiText Blue(this string text) => AnsiText.FromStyle(text, 34);
    public static AnsiText Magenta(this string text) => AnsiText.FromStyle(text, 35);
    public static AnsiText Cyan(this string text) => AnsiText.FromStyle(text, 36);
    public static AnsiText White(this string text) => AnsiText.FromStyle(text, 37);

    // Bright Foreground Colors
    public static AnsiText BrightBlack(this string text) => AnsiText.FromStyle(text, 90);
    public static AnsiText BrightRed(this string text) => AnsiText.FromStyle(text, 91);
    public static AnsiText BrightGreen(this string text) => AnsiText.FromStyle(text, 92);
    public static AnsiText BrightYellow(this string text) => AnsiText.FromStyle(text, 93);
    public static AnsiText BrightBlue(this string text) => AnsiText.FromStyle(text, 94);
    public static AnsiText BrightMagenta(this string text) => AnsiText.FromStyle(text, 95);
    public static AnsiText BrightCyan(this string text) => AnsiText.FromStyle(text, 96);
    public static AnsiText BrightWhite(this string text) => AnsiText.FromStyle(text, 97);

    // Standard Background Colors
    public static AnsiText BgBlack(this string text) => AnsiText.FromStyle(text, 40);
    public static AnsiText BgRed(this string text) => AnsiText.FromStyle(text, 41);
    public static AnsiText BgGreen(this string text) => AnsiText.FromStyle(text, 42);
    public static AnsiText BgYellow(this string text) => AnsiText.FromStyle(text, 43);
    public static AnsiText BgBlue(this string text) => AnsiText.FromStyle(text, 44);
    public static AnsiText BgMagenta(this string text) => AnsiText.FromStyle(text, 45);
    public static AnsiText BgCyan(this string text) => AnsiText.FromStyle(text, 46);
    public static AnsiText BgWhite(this string text) => AnsiText.FromStyle(text, 47);

    // Bright Background Colors
    public static AnsiText BgBrightBlack(this string text) => AnsiText.FromStyle(text, 100);
    public static AnsiText BgBrightRed(this string text) => AnsiText.FromStyle(text, 101);
    public static AnsiText BgBrightGreen(this string text) => AnsiText.FromStyle(text, 102);
    public static AnsiText BgBrightYellow(this string text) => AnsiText.FromStyle(text, 103);
    public static AnsiText BgBrightBlue(this string text) => AnsiText.FromStyle(text, 104);
    public static AnsiText BgBrightMagenta(this string text) => AnsiText.FromStyle(text, 105);
    public static AnsiText BgBrightCyan(this string text) => AnsiText.FromStyle(text, 106);
    public static AnsiText BgBrightWhite(this string text) => AnsiText.FromStyle(text, 107);

    // TrueColor
    public static AnsiText Rgb(this string text, byte r, byte g, byte b) =>
        AnsiText.FromSequence(text, $"\x1b[38;2;{r};{g};{b}m");

    public static AnsiText BgRgb(this string text, byte r, byte g, byte b) =>
        AnsiText.FromSequence(text, $"\x1b[48;2;{r};{g};{b}m");

    // 256 Colors
    public static AnsiText Color256(this string text, byte code) =>
        AnsiText.FromSequence(text, $"\x1b[38;5;{code}m");

    public static AnsiText BgColor256(this string text, byte code) =>
        AnsiText.FromSequence(text, $"\x1b[48;5;{code}m");


    // Cursor Visibility
    public const string HideCursor = "\x1b[?25l";
    public const string ShowCursor = "\x1b[?25h";

    // Cursor Movement
    public static string CursorUp(int lines = 1) => $"\x1b[{lines}A";
    public static string CursorDown(int lines = 1) => $"\x1b[{lines}B";
    public static string CursorRight(int columns = 1) => $"\x1b[{columns}C";
    public static string CursorLeft(int columns = 1) => $"\x1b[{columns}D";

    public static string CursorTo(int row, int column) =>
        $"\x1b[{row};{column}H";

    public static string CursorToColumn(int column) =>
        $"\x1b[{column}G";

    public const string CursorHome = "\x1b[H";
    public const string CursorNextLine = "\x1b[E";
    public const string CursorPreviousLine = "\x1b[F";

    public const string SaveCursor = "\x1b[s";
    public const string RestoreCursor = "\x1b[u";

    // Erasing & Clearing
    public const string EraseLine = "\x1b[2K";
    public const string ClearLine = "\x1b[2K\r";
    public const string ClearToLineEnd = "\x1b[0K";
    public const string ClearToLineStart = "\x1b[1K";

    public const string ClearPrevLine = "\x1b[1A\x1b[2K\r";

    public const string ClearScreen = "\x1b[2J\x1b[H";
    public const string ClearToScreenEnd = "\x1b[0J";
    public const string ClearToScreenStart = "\x1b[1J";

    // Alternate Screen Buffer
    public const string EnterAltScreen = "\x1b[?1049h";
    public const string ExitAltScreen = "\x1b[?1049l";

    // Mouse Input
    public const string EnableMouse = "\x1b[?1000h";
    public const string DisableMouse = "\x1b[?1000l";

    public const string EnableMouseSgr = "\x1b[?1006h";
    public const string DisableMouseSgr = "\x1b[?1006l";

    public const string EnableMouseButtonMotion = "\x1b[?1002h";
    public const string DisableMouseButtonMotion = "\x1b[?1002l";

    public const string EnableMouseAnyMotion = "\x1b[?1003h";
    public const string DisableMouseAnyMotion = "\x1b[?1003l";

    // Terminal Input
    public const string EnableBracketedPaste = "\x1b[?2004h";
    public const string DisableBracketedPaste = "\x1b[?2004l";

    public const string EnableFocusReporting = "\x1b[?1004h";
    public const string DisableFocusReporting = "\x1b[?1004l";

    // Line Wrapping
    public const string EnableLineWrap = "\x1b[?7h";
    public const string DisableLineWrap = "\x1b[?7l";

    // Scrolling Region
    public static string SetScrollRegion(int top, int bottom) =>
        $"\x1b[{top};{bottom}r";

    public const string ResetScrollRegion = "\x1b[r";

    // Terminal Utilities
    public const string Bell = "\a";

    public static string SetTitle(string title) =>
        $"\x1b]0;{title}\x07";
}

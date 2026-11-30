public static class Ansi
{
    public const string Reset = "\x1b[0m";

    // Styles
    public static string Bold(this string text) => $"\x1b[1m{text}{Reset}";
    public static string Dim(this string text) => $"\x1b[2m{text}{Reset}";
    public static string Italic(this string text) => $"\x1b[3m{text}{Reset}";
    public static string Underline(this string text) => $"\x1b[4m{text}{Reset}";

    // Standard Foreground Colors
    public static string Black(this string text) => $"\x1b[30m{text}{Reset}";
    public static string Red(this string text) => $"\x1b[31m{text}{Reset}";
    public static string Green(this string text) => $"\x1b[32m{text}{Reset}";
    public static string Yellow(this string text) => $"\x1b[33m{text}{Reset}";
    public static string Blue(this string text) => $"\x1b[34m{text}{Reset}";
    public static string Magenta(this string text) => $"\x1b[35m{text}{Reset}";
    public static string Cyan(this string text) => $"\x1b[36m{text}{Reset}";
    public static string White(this string text) => $"\x1b[37m{text}{Reset}";

    // Bright Foreground Colors
    public static string BrightBlack(this string text) => $"\x1b[90m{text}{Reset}";
    public static string BrightRed(this string text) => $"\x1b[91m{text}{Reset}";
    public static string BrightGreen(this string text) => $"\x1b[92m{text}{Reset}";
    public static string BrightYellow(this string text) => $"\x1b[93m{text}{Reset}";
    public static string BrightBlue(this string text) => $"\x1b[94m{text}{Reset}";
    public static string BrightMagenta(this string text) => $"\x1b[95m{text}{Reset}";
    public static string BrightCyan(this string text) => $"\x1b[96m{text}{Reset}";
    public static string BrightWhite(this string text) => $"\x1b[97m{text}{Reset}";

    // Standard Background Colors
    public static string BgBlack(this string text) => $"\x1b[40m{text}{Reset}";
    public static string BgRed(this string text) => $"\x1b[41m{text}{Reset}";
    public static string BgGreen(this string text) => $"\x1b[42m{text}{Reset}";
    public static string BgYellow(this string text) => $"\x1b[43m{text}{Reset}";
    public static string BgBlue(this string text) => $"\x1b[44m{text}{Reset}";
    public static string BgMagenta(this string text) => $"\x1b[45m{text}{Reset}";
    public static string BgCyan(this string text) => $"\x1b[46m{text}{Reset}";
    public static string BgWhite(this string text) => $"\x1b[47m{text}{Reset}";

    // Bright Background Colors
    public static string BgBrightBlack(this string text) => $"\x1b[100m{text}{Reset}";
    public static string BgBrightRed(this string text) => $"\x1b[101m{text}{Reset}";
    public static string BgBrightGreen(this string text) => $"\x1b[102m{text}{Reset}";
    public static string BgBrightYellow(this string text) => $"\x1b[103m{text}{Reset}";
    public static string BgBrightBlue(this string text) => $"\x1b[104m{text}{Reset}";
    public static string BgBrightMagenta(this string text) => $"\x1b[105m{text}{Reset}";
    public static string BgBrightCyan(this string text) => $"\x1b[106m{text}{Reset}";
    public static string BgBrightWhite(this string text) => $"\x1b[107m{text}{Reset}";

    // TrueColor (24-bit RGB)
    public static string Rgb(this string text, byte r, byte g, byte b) => $"\x1b[38;2;{r};{g};{b}m{text}{Reset}";
    public static string BgRgb(this string text, byte r, byte g, byte b) => $"\x1b[48;2;{r};{g};{b}m{text}{Reset}";

    // Additional Text Styles
    public static string Invert(this string text) => $"\x1b[7m{text}{Reset}";
    public static string Hidden(this string text) => $"\x1b[8m{text}{Reset}";
    public static string Strikethrough(this string text) => $"\x1b[9m{text}{Reset}";

    // 256-Color Palette (0-255)
    public static string Color256(this string text, byte code) => $"\x1b[38;5;{code}m{text}{Reset}";
    public static string BgColor256(this string text, byte code) => $"\x1b[48;5;{code}m{text}{Reset}";

    // Cursor Visibility (Great for progress bars & games)
    public const string HideCursor = "\x1b[?25l";
    public const string ShowCursor = "\x1b[?25h";

    // Cursor Movement
    public static string CursorUp(int lines = 1) => $"\x1b[{lines}A";
    public static string CursorDown(int lines = 1) => $"\x1b[{lines}B";
    public static string CursorRight(int cols = 1) => $"\x1b[{cols}C";
    public static string CursorLeft(int cols = 1) => $"\x1b[{cols}D";
    public static string CursorTo(int row, int col) => $"\x1b[{row};{col}H"; // 1-based index
    public const string SaveCursor = "\x1b[s";
    public const string RestoreCursor = "\x1b[u";

    // Erasing & Clearing
    public const string ClearLine = "\x1b[2K\r";
    public const string ClearToLineEnd = "\x1b[0K";
    public const string ClearToLineStart = "\x1b[1K";
    public const string ClearPrevLine = "\x1b[1A\x1b[2K\r";
    public const string ClearScreen = "\x1b[2J\x1b[H"; // Clears screen & moves cursor to top-left
    public const string ClearToScreenEnd = "\x1b[0J";

    // Alternate Screen Buffer (Used by tools like Vim/htop to preserve terminal history)
    public const string EnterAltScreen = "\x1b[?1049h";
    public const string ExitAltScreen = "\x1b[?1049l";

}
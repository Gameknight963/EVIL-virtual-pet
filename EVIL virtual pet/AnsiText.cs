public sealed class AnsiText
{
    private readonly string _text;
    private readonly string _styles;

    internal AnsiText(string text, string styles = "")
    {
        _text = text ?? throw new ArgumentNullException(nameof(text));
        _styles = styles;
    }

    private AnsiText AddStyle(int code)
    {
        return AddSequence($"\x1b[{code}m");
    }

    private AnsiText AddSequence(string sequence)
    {
        return new AnsiText(_text, _styles + sequence);
    }

    internal static AnsiText FromStyle(string text, int code)
    {
        return new AnsiText(text).AddStyle(code);
    }

    internal static AnsiText FromSequence(string text, string sequence)
    {
        return new AnsiText(text).AddSequence(sequence);
    }

    // Text Styles
    public AnsiText Bold() => AddStyle(1);
    public AnsiText Dim() => AddStyle(2);
    public AnsiText Italic() => AddStyle(3);
    public AnsiText Underline() => AddStyle(4);
    public AnsiText Blink() => AddStyle(5);
    public AnsiText RapidBlink() => AddStyle(6);
    public AnsiText Invert() => AddStyle(7);
    public AnsiText Hidden() => AddStyle(8);
    public AnsiText Strikethrough() => AddStyle(9);
    public AnsiText DoubleUnderline() => AddStyle(21);
    public AnsiText Overline() => AddStyle(53);

    // Style Resets
    public AnsiText NormalIntensity() => AddStyle(22);
    public AnsiText NoItalic() => AddStyle(23);
    public AnsiText NoUnderline() => AddStyle(24);
    public AnsiText NoBlink() => AddStyle(25);
    public AnsiText NoInvert() => AddStyle(27);
    public AnsiText NoHidden() => AddStyle(28);
    public AnsiText NoStrikethrough() => AddStyle(29);

    // Standard Foreground Colors
    public AnsiText Black() => AddStyle(30);
    public AnsiText Red() => AddStyle(31);
    public AnsiText Green() => AddStyle(32);
    public AnsiText Yellow() => AddStyle(33);
    public AnsiText Blue() => AddStyle(34);
    public AnsiText Magenta() => AddStyle(35);
    public AnsiText Cyan() => AddStyle(36);
    public AnsiText White() => AddStyle(37);
    public AnsiText DefaultForeground() => AddStyle(39);

    // Bright Foreground Colors
    public AnsiText BrightBlack() => AddStyle(90);
    public AnsiText BrightRed() => AddStyle(91);
    public AnsiText BrightGreen() => AddStyle(92);
    public AnsiText BrightYellow() => AddStyle(93);
    public AnsiText BrightBlue() => AddStyle(94);
    public AnsiText BrightMagenta() => AddStyle(95);
    public AnsiText BrightCyan() => AddStyle(96);
    public AnsiText BrightWhite() => AddStyle(97);

    // Standard Background Colors
    public AnsiText BgBlack() => AddStyle(40);
    public AnsiText BgRed() => AddStyle(41);
    public AnsiText BgGreen() => AddStyle(42);
    public AnsiText BgYellow() => AddStyle(43);
    public AnsiText BgBlue() => AddStyle(44);
    public AnsiText BgMagenta() => AddStyle(45);
    public AnsiText BgCyan() => AddStyle(46);
    public AnsiText BgWhite() => AddStyle(47);
    public AnsiText DefaultBackground() => AddStyle(49);

    // Bright Background Colors
    public AnsiText BgBrightBlack() => AddStyle(100);
    public AnsiText BgBrightRed() => AddStyle(101);
    public AnsiText BgBrightGreen() => AddStyle(102);
    public AnsiText BgBrightYellow() => AddStyle(103);
    public AnsiText BgBrightBlue() => AddStyle(104);
    public AnsiText BgBrightMagenta() => AddStyle(105);
    public AnsiText BgBrightCyan() => AddStyle(106);
    public AnsiText BgBrightWhite() => AddStyle(107);

    // TrueColor (24-bit RGB)
    public AnsiText Rgb(byte r, byte g, byte b) =>
        AddSequence($"\x1b[38;2;{r};{g};{b}m");

    public AnsiText BgRgb(byte r, byte g, byte b) =>
        AddSequence($"\x1b[48;2;{r};{g};{b}m");

    // 256-Color Palette
    public AnsiText Color256(byte code) =>
        AddSequence($"\x1b[38;5;{code}m");

    public AnsiText BgColor256(byte code) =>
        AddSequence($"\x1b[48;5;{code}m");

    public override string ToString()
    {
        return _styles.Length == 0
            ? _text
            : $"{_styles}{_text}{Ansi.Reset}";
    }

    public static implicit operator string(AnsiText text)
    {
        return text.ToString();
    }
}

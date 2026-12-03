
public sealed class QuickTimeEventOptions
{
    // Text
    public string Title { get; set; } =
        "A suspiciously muscular goose is charging at you.";

    public string Instruction { get; set; } =
        "QUICK! PRESS [{KEY}] TO PARRY!";

    public string SuccessMessage { get; set; } =
        "INCREDIBLE! YOU PARRIED THE GOOSE!";

    public string WrongKeyMessage { get; set; } =
        "WRONG BUTTON! YOU PRESSED [{PRESSED}].";

    public string TimeoutMessage { get; set; } =
        "TOO SLOW. THE GOOSE OWNS YOUR HOUSE NOW.";

    // Input
    public IReadOnlyList<ConsoleKey> AllowedKeys { get; set; } =
        [
            ConsoleKey.Spacebar,
            ConsoleKey.W,
            ConsoleKey.A,
            ConsoleKey.S,
            ConsoleKey.D,
            ConsoleKey.LeftArrow,
            ConsoleKey.RightArrow
        ];

    // Null means choose a random key.
    public ConsoleKey? TargetKey { get; set; }

    // Whether an incorrect key immediately ends the event.
    public bool FailOnWrongKey { get; set; } = true;

    // Timing
    public TimeSpan TimeLimit { get; set; } =
        TimeSpan.FromSeconds(2.5);

    public int RefreshIntervalMilliseconds { get; set; } = 20;

    // Appearance
    public bool ShowProgressBar { get; set; } = true;
    public int ProgressBarWidth { get; set; } = 25;
    public bool HideCursor { get; set; } = true;

    public bool ClearBufferedInput { get; set; } = true;

    // Allows custom key names.
    public Func<ConsoleKey, string> KeyFormatter { get; set; } =
        key => key switch
        {
            ConsoleKey.Spacebar => "SPACE",
            ConsoleKey.LeftArrow => "LEFT",
            ConsoleKey.RightArrow => "RIGHT",
            ConsoleKey.UpArrow => "UP",
            ConsoleKey.DownArrow => "DOWN",
            _ => key.ToString().ToUpperInvariant()
        };

    // Styling
    public Func<string, AnsiText> TitleStyle { get; set; } =
        text => text.BrightYellow().Bold();

    public Func<string, AnsiText> InstructionStyle { get; set; } =
        text => text.BrightCyan().Bold();

    public Func<string, AnsiText> SuccessStyle { get; set; } =
        text => text.BrightGreen().Bold();

    public Func<string, AnsiText> WrongKeyStyle { get; set; } =
        text => text.Red().Bold();

    public Func<string, AnsiText> TimeoutStyle { get; set; } =
        text => text.BrightRed().Bold();

    public Func<string, AnsiText> ProgressStyle { get; set; } =
        text => text.Green();

    public Func<string, AnsiText> EmptyProgressStyle { get; set; } =
        text => text.Dim();

    public Func<string, AnsiText> TimeStyle { get; set; } =
        text => text.BrightWhite().Bold();
}
public sealed class QuickTimeEventOptions
{
    // Messages (can be ANSI-styled strings)
    public string Title { get; set; } =
        "A suspicious goose is CHARGING at you."
            .BrightYellow().Bold();

    public string Instruction { get; set; } =
        "QUICK! PRESS [{KEY}] TO PARRY!"
            .BrightCyan().Bold();

    public string SuccessMessage { get; set; } =
        "INCREDIBLE! YOU PARRIED THE GOOSE!"
            .BrightGreen().Bold();

    public string WrongKeyMessage { get; set; } =
        "WRONG BUTTON! YOU PRESSED [{PRESSED}]."
            .Red().Bold();

    public string TimeoutMessage { get; set; } =
        "TOO SLOW. THE GOOSE OWNS YOUR HOUSE NOW."
            .BrightRed().Bold();

    // Input
    public IReadOnlyList<ConsoleKey> AllowedKeys { get; set; } =
        new[]
        {
            ConsoleKey.Spacebar,
            ConsoleKey.W,
            ConsoleKey.A,
            ConsoleKey.S,
            ConsoleKey.D,
            ConsoleKey.LeftArrow,
            ConsoleKey.RightArrow
        };

    public ConsoleKey? TargetKey { get; set; }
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

    // Input Formatting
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
}
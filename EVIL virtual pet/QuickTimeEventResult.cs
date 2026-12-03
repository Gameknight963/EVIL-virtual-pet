
public enum QuickTimeEventOutcome
{
    Success,
    WrongKey,
    TimedOut
}

public sealed class QuickTimeEventResult
{
    public QuickTimeEventOutcome Outcome { get; }
    public ConsoleKey TargetKey { get; }
    public ConsoleKey? PressedKey { get; }
    public TimeSpan Elapsed { get; }

    public bool Succeeded =>
        Outcome == QuickTimeEventOutcome.Success;

    internal QuickTimeEventResult(
        QuickTimeEventOutcome outcome,
        ConsoleKey targetKey,
        ConsoleKey? pressedKey,
        TimeSpan elapsed)
    {
        Outcome = outcome;
        TargetKey = targetKey;
        PressedKey = pressedKey;
        Elapsed = elapsed;
    }
}
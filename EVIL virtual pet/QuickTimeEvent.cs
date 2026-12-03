using System.Diagnostics;

public static class QuickTimeEvent
{
    public static QuickTimeEventResult Run(
        QuickTimeEventOptions? options = null)
    {
        options ??= new QuickTimeEventOptions();

        ValidateOptions(options);

        if (Console.IsInputRedirected)
        {
            throw new InvalidOperationException(
                "QuickTimeEvent requires an interactive console.");
        }

        Random random = new Random();

        ConsoleKey targetKey = options.TargetKey ??
            options.AllowedKeys[random.Next(options.AllowedKeys.Count)];

        string keyName = options.KeyFormatter(targetKey);

        if (options.ClearBufferedInput)
        {
            while (Console.KeyAvailable)
            {
                Console.ReadKey(true);
            }
        }

        if (options.HideCursor)
        {
            Console.Write(Ansi.HideCursor);
        }

        try
        {
            // Display the event introduction.
            Console.WriteLine(options.TitleStyle(options.Title).ToString());

            string instruction = FormatMessage(
                options.Instruction,
                keyName,
                string.Empty);

            Console.WriteLine(
                options.InstructionStyle(instruction).ToString());

            // Start the timer.
            Stopwatch stopwatch = Stopwatch.StartNew();

            Console.WriteLine(BuildProgress(options, TimeSpan.Zero));
            Console.WriteLine();

            TimeSpan nextRefresh = TimeSpan.Zero;

            while (stopwatch.Elapsed < options.TimeLimit)
            {
                TimeSpan elapsed = stopwatch.Elapsed;

                // Check for keyboard input.
                if (Console.KeyAvailable)
                {
                    ConsoleKey pressedKey = Console.ReadKey(true).Key;

                    if (pressedKey == targetKey)
                    {
                        WriteFinalStatus(
                            options.SuccessStyle(options.SuccessMessage).ToString());

                        return CreateResult(
                            QuickTimeEventOutcome.Success,
                            targetKey,
                            pressedKey,
                            stopwatch.Elapsed);
                    }

                    if (options.FailOnWrongKey)
                    {
                        string message = FormatMessage(
                            options.WrongKeyMessage,
                            keyName,
                            options.KeyFormatter(pressedKey));

                        WriteFinalStatus(
                            options.WrongKeyStyle(message).ToString());

                        return CreateResult(
                            QuickTimeEventOutcome.WrongKey,
                            targetKey,
                            pressedKey,
                            stopwatch.Elapsed);
                    }

                    // Incorrect input doesn't end the event.
                    string wrongMessage = FormatMessage(
                        options.WrongKeyMessage,
                        keyName,
                        options.KeyFormatter(pressedKey));

                    WriteStatus(
                        options.WrongKeyStyle(wrongMessage).ToString());
                }

                // Refresh the progress display.
                elapsed = stopwatch.Elapsed;

                if (elapsed >= nextRefresh)
                {
                    TimeSpan remaining = options.TimeLimit - elapsed;

                    string progress = BuildProgress(options, remaining);

                    UpdateProgress(progress);

                    nextRefresh = elapsed +
                        TimeSpan.FromMilliseconds(
                            options.RefreshIntervalMilliseconds);
                }

                Thread.Sleep(Math.Min(
                    options.RefreshIntervalMilliseconds,
                    10));
            }

            WriteFinalStatus(
                options.TimeoutStyle(options.TimeoutMessage).ToString());

            return CreateResult(
                QuickTimeEventOutcome.TimedOut,
                targetKey,
                null,
                stopwatch.Elapsed);
        }
        finally
        {
            if (options.HideCursor)
            {
                Console.Write(Ansi.ShowCursor);
            }
        }
    }

    private static string BuildProgress(
        QuickTimeEventOptions options,
        TimeSpan remaining)
    {
        if (remaining < TimeSpan.Zero)
            remaining = TimeSpan.Zero;

        string time = options.TimeStyle(
            $"{remaining.TotalSeconds:0.0}s").ToString();

        if (!options.ShowProgressBar)
            return time;

        double percentage =
            remaining.TotalMilliseconds /
            options.TimeLimit.TotalMilliseconds;

        int filled = (int)Math.Ceiling(
            percentage * options.ProgressBarWidth);

        filled = Math.Clamp(filled, 0, options.ProgressBarWidth);

        string filledBar = options.ProgressStyle(
            new string('█', filled)).ToString();

        string emptyBar = options.EmptyProgressStyle(
            new string('░', options.ProgressBarWidth - filled)).ToString();

        return $"[{filledBar}{emptyBar}] {time}";
    }

    private static void UpdateProgress(string progress)
    {
        // Move up to the progress bar, redraw it,
        // then return to the status line.
        Console.Write(
            Ansi.CursorUp() +
            Ansi.ClearLine +
            progress +
            Ansi.CursorDown() +
            Ansi.CursorToColumn(1));
    }

    private static void WriteStatus(string message)
    {
        Console.Write(Ansi.ClearLine + message);
    }

    private static void WriteFinalStatus(string message)
    {
        Console.Write(Ansi.ClearLine);
        Console.WriteLine(message);
    }

    private static string FormatMessage(
        string message,
        string key,
        string pressed)
    {
        return message
            .Replace("{KEY}", key, StringComparison.Ordinal)
            .Replace("{PRESSED}", pressed, StringComparison.Ordinal);
    }

    private static QuickTimeEventResult CreateResult(
        QuickTimeEventOutcome outcome,
        ConsoleKey targetKey,
        ConsoleKey? pressedKey,
        TimeSpan elapsed)
    {
        return new QuickTimeEventResult(
            outcome,
            targetKey,
            pressedKey,
            elapsed);
    }

    private static void ValidateOptions(QuickTimeEventOptions options)
    {
        if (options.TimeLimit <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(options.TimeLimit));

        if (options.RefreshIntervalMilliseconds < 1)
            throw new ArgumentOutOfRangeException(
                nameof(options.RefreshIntervalMilliseconds));

        if (options.ProgressBarWidth < 1)
            throw new ArgumentOutOfRangeException(nameof(options.ProgressBarWidth));

        if (options.AllowedKeys == null || options.AllowedKeys.Count == 0)
        {
            if (options.TargetKey == null)
            {
                throw new ArgumentException(
                    "At least one allowed key must be specified.");
            }
        }

        if (options.KeyFormatter == null)
            throw new ArgumentException("KeyFormatter cannot be null.");
    }
}

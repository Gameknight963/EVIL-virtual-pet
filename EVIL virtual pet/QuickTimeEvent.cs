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

        // Select the target key.
        ConsoleKey targetKey = options.TargetKey ??
            options.AllowedKeys[Random.Shared.Next(options.AllowedKeys.Count)];

        string keyName = options.KeyFormatter(targetKey);

        // Clear any previously buffered input.
        if (options.ClearBufferedInput)
        {
            while (Console.KeyAvailable)
                Console.ReadKey(true);
        }

        // Hide the cursor.
        if (options.HideCursor)
            Console.Write(Ansi.HideCursor);

        try
        {
            // Display event introduction.
            Console.WriteLine(options.Title);

            string instruction = FormatMessage(
                options.Instruction,
                keyName,
                string.Empty);

            Console.WriteLine(instruction);

            // Initialize progress display.
            Console.WriteLine(BuildProgress(options, options.TimeLimit));

            Stopwatch stopwatch = Stopwatch.StartNew();

            TimeSpan nextRefresh = TimeSpan.Zero;

            while (stopwatch.Elapsed < options.TimeLimit)
            {
                TimeSpan elapsed = stopwatch.Elapsed;

                // Check keyboard input.
                if (Console.KeyAvailable)
                {
                    ConsoleKey pressedKey = Console.ReadKey(true).Key;

                    // Correct key.
                    if (pressedKey == targetKey)
                    {
                        WriteFinalStatus(options.SuccessMessage);

                        return CreateResult(
                            QuickTimeEventOutcome.Success,
                            targetKey,
                            pressedKey,
                            stopwatch.Elapsed);
                    }

                    // Incorrect key.
                    if (options.FailOnWrongKey)
                    {
                        string message = FormatMessage(
                            options.WrongKeyMessage,
                            keyName,
                            options.KeyFormatter(pressedKey));

                        WriteFinalStatus(message);

                        return CreateResult(
                            QuickTimeEventOutcome.WrongKey,
                            targetKey,
                            pressedKey,
                            stopwatch.Elapsed);
                    }

                    // Continue the event, but display feedback.
                    string feedback = FormatMessage(
                        options.WrongKeyMessage,
                        keyName,
                        options.KeyFormatter(pressedKey));

                    WriteStatus(feedback);
                }

                elapsed = stopwatch.Elapsed;

                // Update progress display.
                if (elapsed >= nextRefresh)
                {
                    TimeSpan remaining = options.TimeLimit - elapsed;

                    UpdateProgress(BuildProgress(options, remaining));

                    nextRefresh = elapsed +
                        TimeSpan.FromMilliseconds(
                            options.RefreshIntervalMilliseconds);
                }

                Thread.Sleep(Math.Min(
                    options.RefreshIntervalMilliseconds,
                    10));
            }

            // Time expired.
            UpdateProgress(BuildProgress(options, TimeSpan.Zero));

            WriteFinalStatus(options.TimeoutMessage);

            return CreateResult(
                QuickTimeEventOutcome.TimedOut,
                targetKey,
                null,
                stopwatch.Elapsed);
        }
        finally
        {
            // Always restore cursor visibility.
            if (options.HideCursor)
                Console.Write(Ansi.ShowCursor);
        }
    }

    // Builds the countdown and progress bar.
    private static string BuildProgress(
        QuickTimeEventOptions options,
        TimeSpan remaining)
    {
        if (remaining < TimeSpan.Zero)
            remaining = TimeSpan.Zero;

        string time = $"{remaining.TotalSeconds:0.0}s"
            .BrightWhite().Bold();

        if (!options.ShowProgressBar)
            return time;

        double percentage =
            (double)remaining.Ticks / options.TimeLimit.Ticks;

        int filled = (int)Math.Ceiling(
            percentage * options.ProgressBarWidth);

        filled = Math.Clamp(filled, 0, options.ProgressBarWidth);

        string filledBar = new string('█', filled).Green();

        string emptyBar = new string(
            '░',
            options.ProgressBarWidth - filled).Dim();

        return $"[{filledBar}{emptyBar}] {time}";
    }

    // Redraws the progress line without moving the display.
    private static void UpdateProgress(string progress)
    {
        Console.Write(
            Ansi.CursorUp() +
            Ansi.ClearLine +
            progress +
            Ansi.CursorDown() +
            Ansi.CursorToColumn(1));
    }

    // Displays feedback on the line below the progress bar.
    private static void WriteStatus(string message)
    {
        Console.Write(Ansi.ClearLine + message);
    }

    // Displays the final result.
    private static void WriteFinalStatus(string message)
    {
        Console.Write(Ansi.ClearLine + message);
        Console.WriteLine();
    }

    // Replaces message placeholders.
    private static string FormatMessage(
        string message,
        string key,
        string pressed)
    {
        return message
            .Replace("{KEY}", key, StringComparison.Ordinal)
            .Replace("{PRESSED}", pressed, StringComparison.Ordinal);
    }

    // Creates the result object.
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

    // Validates event configuration.
    private static void ValidateOptions(QuickTimeEventOptions options)
    {
        if (options.TimeLimit <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(options.TimeLimit));
        }

        if (options.RefreshIntervalMilliseconds < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(options.RefreshIntervalMilliseconds));
        }

        if (options.ProgressBarWidth < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(options.ProgressBarWidth));
        }

        if (options.TargetKey == null &&
            (options.AllowedKeys == null || options.AllowedKeys.Count == 0))
        {
            throw new ArgumentException(
                "At least one allowed key must be specified.");
        }

        if (options.KeyFormatter == null)
        {
            throw new ArgumentException(
                "KeyFormatter cannot be null.");
        }
    }
}

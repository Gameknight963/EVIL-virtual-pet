using System.Diagnostics;

string name = "<no name>";
int reputation = 100;
bool goodPerson = false;
bool forever = false;

static void Type(string text, int delayMs = 10)
{
    for (int i = 0; i < text.Length; i++)
    {
        // Detect the start of an ANSI escape sequence
        if (text[i] == '\x1b' && i + 1 < text.Length && text[i + 1] == '[')
        {
            int start = i;
            i += 2; // Skip '\x1b['
            while (i < text.Length && (text[i] < '@' || text[i] > '~'))
            {
                i++;
            }

            Console.Write(text.AsSpan(start, i - start + 1));
            continue;
        }

        Console.Write(text[i]);
        Thread.Sleep(delayMs);
    }
}
static void TypeLine(string text, int delayMs = 10)
{
    Type($"{text}\n", delayMs);
}

/// <summary>
/// Prompts the user with the given options and returns the index selected (1-indexed).
/// </summary>
static int Decision(params string[] options)
{
    int i = 0;
    foreach (string option in options)
    {
        i++;
        Console.WriteLine($"{i}. {option}");
    }
    for (;;)
    {
        Console.Write($"Pick a number from 1-{i}: ");
        if (int.TryParse(Console.ReadLine(), out int result) && result <= i)
        {
            Console.WriteLine();
            return result;
        }
        Console.Write("Invalid input. ");
    }
}

static bool YesNoQuery(string query, bool type = false)
{
    for (;;)
    {
        if (type) Type(query); else Console.Write(query);

        string input = Console.ReadLine()!;
        if (input.ToLowerInvariant() is "" or "y" or "yes")
        {
            return true;
        }
        if (input.ToLowerInvariant() is "n" or "no")
        {
            return false;
        }
    }
}

int days = 1;

if (args.Length > 0) throw new Exception("stop using arguments");
TypeLine("EVIL virtual pet: you must survive 7 days");
for (days = 2; days < 8; days++)
{
    TypeLine($"Day {days}");
    switch (days)
    {
        case 1:
        {
            Console.Write("You must name your EVIL pet: ");
            name = Console.ReadLine()!;
            string[] targets = { "shit", "fuck", "bitch", "stupid", "dumb", "retard", };
            if (targets.Any(t => name.Contains(t, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("death".Red().Bold());
                Thread.Sleep(1000);
                for (int i = 0; i< 1000; i++)
                {
                    Console.WriteLine("00000000000000000000000000000000000000000".Red().Bold());
                }
                throw new InvalidDataException();
            }
            Console.Write("\n\n");
            Thread.Sleep(1000);
            TypeLine($"{name} demands you take him for a walk");
            int choice = Decision(
                "Take him for a walk",
                "Take it for a walk",
                "Don't talk to me like that");
            Thread.Sleep(1000);
            reputation += choice switch
            {
                1 => +24,
                2 => -25,
                3 => -50,
                _ => throw new UnreachableException()
            };
            Console.Write("If you made the wrong choice, you'll know later.".Red());
            Thread.Sleep(200);
            Console.WriteLine("\r                                                   \r");
            Thread.Sleep(1000);
            bool yes = YesNoQuery("See repuation? (y/n) ");
            if (yes) Console.WriteLine($"{reputation}".Blue());
            else Console.WriteLine("Better not to know anyway.");
            Thread.Sleep(1000);

            break;
        }
        case 2:
        {
            bool yes = YesNoQuery("Do you think you're a good person? (y/n) ".Yellow(), true);
            Thread.Sleep(2000);
            if (yes)
            {
                goodPerson = YesNoQuery("Are you sure (y/n) ".Yellow(), true);
                Thread.Sleep(3000);
            }
            Type($"Will you stay with your {name}...  ");
            Thread.Sleep(300);
            Type("forever?".Red());
            Thread.Sleep(300);
            forever = YesNoQuery(" (y/n)".Yellow(), true);
            Thread.Sleep(4000);

            Type("You passed the test! ".Green(), 100);
            Thread.Sleep(500);
            TypeLine("It was just a game anyway.\n");
            Thread.Sleep(500);
            TypeLine($"Feed your {name}?");
            int choice = Decision("Yes", "No", "Build Waterslide Right Now Because I Like Waterslides");
            Thread.Sleep(500);
            if (choice == 3)
            {
                if (!goodPerson)
                {
                    TypeLine("Waterslide Ending! It is happily ever after.".Blue());
                    Environment.Exit(0);
                }
                else
                {
                    Thread.Sleep(3000);
                    for (int i = 0; i < 1000; i++)
                    {
                        Console.WriteLine(Random.Shared.GetString(['0', '1'], 16).Red());
                    }
                }
            }
            if (choice == 2)
            {
                TypeLine($"That's mean, why would you not feed your innocent {name}");
                reputation += goodPerson ? -2492402 : -25;
            }
            if (choice == 1)
            {
                TypeLine("Good answer.");
            }
            break;
        }
        case 3:
        {
            TypeLine($"Huh There Is A Closet In This Room Surely I Wouldn't Need To Hide From My Beloved {name.ToUpper()} Though.");
            Thread.Sleep(1000);
            TypeLine($"What will you do with {name} today?");
            int choice = Decision("Play with it", "Feed", "Assimilation", "Ignore");
            Thread.Sleep(1000);
            switch (choice)
            {
                case 1:
                {
                    Type($"You play with your {name}. ");
                    reputation += 25;
                    Thread.Sleep(500);
                    TypeLine("Use spacebar for quick-time events");

                    QuickTimeEventOptions options = new()
                    {
                        Title = "A piano is falling out of the sky!",
                        Instruction = "PRESS [{KEY}] TO CATCH IT!",

                        SuccessMessage = "YOU CAUGHT IT, VERY COOL!",
                        WrongKeyMessage = "YOU PRESSED THE WRONG BUTTON!",
                        TimeoutMessage = "THE PIANO HAS WON.",

                        TimeLimit = TimeSpan.FromSeconds(4),
                        FailOnWrongKey = false,

                        ProgressBarWidth = 35,

                        TitleStyle = text => text.Magenta().Bold(),
                        InstructionStyle = text => text.BrightWhite().BgRed().Bold(),
                        SuccessStyle = text => text.Green().Bold(),
                        TimeoutStyle = text => text.BrightRed().Bold()
                    };

                    QuickTimeEventResult result = QuickTimeEvent.Run(options);
                    // Real Programmers aren't afraid to use exceptions for control flow.
                    if (result.Outcome == QuickTimeEventOutcome.TimedOut) throw new Exception();
                    break;
                }
                case 2:
                {
                    QuickTimeEventOptions options = new()
                    {
                        Title = $"{name.ToUpper()} IS HUNGRY",
                        Instruction = $"PRESS [{{KEY}}] TO FEED {name.ToUpper()}!",

                        SuccessMessage = "You did it, you get to live another day.",
                        WrongKeyMessage = "YOU PRESSED THE WRONG BUTTON!",
                        TimeoutMessage = "DEATH",

                        TimeLimit = TimeSpan.FromSeconds(4),
                        FailOnWrongKey = false,

                        ProgressBarWidth = 35,

                        TitleStyle = text => text.Magenta().Bold(),
                        InstructionStyle = text => text.BrightWhite().BgRed().Bold(),
                        SuccessStyle = text => text.Green().Bold(),
                        TimeoutStyle = text => text.Red().Bold()
                    };
                    QuickTimeEventResult result = QuickTimeEvent.Run(options);
                    if (result.Outcome == QuickTimeEventOutcome.TimedOut)
                    {
                        if (reputation > 50)
                            TypeLine($"Since your reputation of {reputation} is above 50, you live another day.");
                        else
                        {
                            TypeLine($"Since your reputation of {reputation} is below 50, you will DIE");
                            throw new Exception();
                        }
                    }
                    break;
                }
                case 3:
                {
                    Thread.Sleep(1000);
                    for (int i = 0; i < 50; i++)
                    {
                        Console.WriteLine("assimilation");
                        Console.WriteLine("let's assimilate");
                    }
                    throw new InvalidProgramException("evil");
                }
                case 4:
                {
                    reputation -= 25;
                    Console.WriteLine($"Your reputation is now {reputation}.");
                    break;
                }
            }
            break;
        }
    }
}
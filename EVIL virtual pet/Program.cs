using System.Diagnostics;
using System.Runtime.InteropServices;

const int STD_OUTPUT_HANDLE = -11;
const uint ENABLE_VIRTUAL_TERMINAL_PROCESSING = 0x0004;

[DllImport("kernel32.dll", SetLastError = true)]
static extern nint GetStdHandle(int nStdHandle);

[DllImport("kernel32.dll", SetLastError = true)]
static extern bool GetConsoleMode(nint hConsoleHandle, out uint lpMode);

[DllImport("kernel32.dll", SetLastError = true)]
static extern bool SetConsoleMode(nint hConsoleHandle, uint dwMode);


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

static bool GaslightYesNoQuery(string query, bool forcedAnswerIsYes, bool type = false)
{
    if (type) Type(query); else Console.Write(query);
    Console.ReadLine();
    string fakeInput = forcedAnswerIsYes ? "y" : "n";
    Console.WriteLine($"{Ansi.ClearPrevLine}{query}{fakeInput}");
    return forcedAnswerIsYes;
}

// ======================
// main starts here
// ======================

// ansi virtual processing fix for windows
if (OperatingSystem.IsWindows())
{
    IntPtr handle = GetStdHandle(STD_OUTPUT_HANDLE);

    if (GetConsoleMode(handle, out uint mode))
    {
        mode |= ENABLE_VIRTUAL_TERMINAL_PROCESSING;

        SetConsoleMode(handle, mode);
    }
}

if (args.Length > 0) throw new Exception("stop using arguments");
TypeLine("EVIL virtual pet: you must survive 7 days");
for (int days = 1; days < 8; days++)
{
    TypeLine($"Day {(days == 7 ? "??̴́?̴̧́͝?".BrightBlack() : days)}");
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
            forever = YesNoQuery(" (y/n) ".Yellow(), true);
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
                    TypeLine("Use the key indicated for quick-time events");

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
                    };

                    if (QuickTimeEvent.Run(options).Outcome == QuickTimeEventOutcome.TimedOut)
                    {
                        Thread.Sleep(500);
                        TypeLine("Dead End 1: Crushed by Piano".Red());
                        Environment.Exit(0);
                    }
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
                    };
                    QuickTimeEventResult result = QuickTimeEvent.Run(options);
                    if (result.Outcome == QuickTimeEventOutcome.TimedOut)
                    {
                        if (reputation > 50)
                            TypeLine($"Since your reputation of {reputation} is above 50, you live another day.");
                        else
                        {
                            TypeLine($"Since your reputation of {reputation} is below 50, you will DIE");
                            Thread.Sleep(500);
                            TypeLine("Dead End 2: Failed to Feed Pet".Red());
                            Environment.Exit(0);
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
                    Console.WriteLine();
                    Decision("No, I don't want to assimilate right now", "We can assimilate tomorrow");
                    // Real programmers aren't afraid to use exceptions for control flow.
                    if (!goodPerson) throw new InvalidProgramException("evil");
                    Thread.Sleep(500);
                    Type("Since you are a good person you resisted the voices. ");
                    Thread.Sleep(250);
                    reputation -= 25;
                    TypeLine("(-25 reputation).");
                    break;
                }
                case 4:
                {
                    reputation -= 25;
                    Console.WriteLine($"Your reputation is now {reputation.ToString().Blue()}.");
                    break;
                }
            }
            break;
        }
        case 4:
        {
            Type("There is a closet in this room. ");
            Thread.Sleep(500);
            TypeLine("Makes sense, it would be weird if it just disappeared.");
            Thread.Sleep(1000);

            TypeLine($"What will you do with {name} today?");
            List<string> options = new() { $"Play with {name}", $"Feed {name}", "Ignore" };
            while (true)
            {
                if (options.Count == 1)
                    TypeLine("That's odd, it feels like all my options just disappeared.");

                int choice = Decision(options.ToArray());
                if (options[choice - 1] == "Ignore") break;
                options.RemoveAt(choice - 1);
                Thread.Sleep(500);
            }
            TypeLine($"You choose to ignore {name}.");
            reputation -= 293242;
            Thread.Sleep(750);
            bool yes = GaslightYesNoQuery("See repuation? (y/n) ", true);
            Thread.Sleep(2000);
            Console.WriteLine($"{reputation}".Red());
            Thread.Sleep(1000);
            Type($"Looks like {name} is a little bit angry at you. ");
            Thread.Sleep(500);
            TypeLine("You should probably hide.".Red());
            int hide = Decision("Hide in closet", "Hide under table");
            Thread.Sleep(1000);
            if (hide == 2)
            {
                Type("I mean, what were you expecting? ");
                Thread.Sleep(500);
                TypeLine("It's a table. You're not exactly hidden.");
                Thread.Sleep(3000);
                TypeLine($"{name} still hasn't found you, somehow.");
                Thread.Sleep(6000);
                TypeLine("Might as well reflect on your actions.");
                Thread.Sleep(10000);
                string[] queries = new[]
                {
                    "Well, it's been a while. Come out? (y/n) ",
                    "Some time has passed. Come out? (y/n) ",
                    "It's been quite a while. Come out? (y/n) ",
                    "You can't stay here forever. Come out? (y/n) ",
                    "Really? Come out already. (y/n) ",
                };
                bool comeOut = false;
                foreach (string q in queries)
                {
                    comeOut = YesNoQuery(q);
                    if (comeOut) break;
                    Thread.Sleep(Random.Shared.Next(2000, 10000));
                }
                if (!comeOut) TypeLine("This is ridiculous, you come out from under the table anyway.");
                Thread.Sleep(250);
                GaslightYesNoQuery("Is something behind you? (y/n) ", true);
                QuickTimeEventOptions quick = new()
                {
                    Title = $"something is there".Blink(),
                    Instruction = "press [{KEY}] to avoid it".Green(),
                    TargetKey = ConsoleKey.RightArrow,
                    SuccessMessage = Ansi.ClearPrevLine,
                    WrongKeyMessage = "YOU PRESSED THE WRONG BUTTON!",
                    TimeoutMessage = "death".Red(),

                    TimeLimit = TimeSpan.FromSeconds(1),
                    FailOnWrongKey = true,
                    ProgressBarWidth = 35,
                };
                QuickTimeEventOptions repeat = new()
                {
                    Title = Ansi.ClearLine + Ansi.CursorUp(),
                    Instruction = "[{KEY}]".Green(),
                    SuccessMessage = Ansi.ClearLine + Ansi.CursorUp(),
                    WrongKeyMessage = "YOU PRESSED THE WRONG BUTTON!",
                    TimeoutMessage = "death".Red(),

                    TimeLimit = TimeSpan.FromSeconds(1),
                    FailOnWrongKey = true,
                    ProgressBarWidth = 35,
                };
                if (QuickTimeEvent.Run(quick).Outcome != QuickTimeEventOutcome.Success)
                {
                    Thread.Sleep(500);
                    TypeLine("Dead End 3: Maybe Hiding Under The Table Wasn't A Good Idea".Red());
                    Environment.Exit(0);
                }
                Thread.Sleep(1000);
                for (int i = 0; i < 7; i++)
                {
                    if (QuickTimeEvent.Run(repeat).Outcome != QuickTimeEventOutcome.Success)
                    {
                        Thread.Sleep(500);
                        TypeLine("Dead End 3: Maybe Hiding Under The Table Wasn't A Good Idea".Red());
                        Environment.Exit(0);
                    }
                }

                Thread.Sleep(250);
                TypeLine($"You look behind you to see {name} standing there innocently.");
                Thread.Sleep(250);
                TypeLine($"{name} couldn't have possibly done this, ri");
                Thread.Sleep(500);
                TypeLine("Dead End 4: He Couldn't Have Possibly Done This--".Red());
                Environment.Exit(0);
            }
            // Closet route
            TypeLine("You hide in the closet.");
            Thread.Sleep(5000);
            reputation += 293242;
            TypeLine($"It doesn't look like {name} is looking for you anymore.");
            if (Decision("Come out", "See your reputation") == 2)
            {
                Console.WriteLine(reputation);
                Thread.Sleep(200);
                Console.WriteLine("You should come out now.");
                TypeLine($"You wish you could have a place to hide {"forever".Italic()}.");
                Thread.Sleep(500);
                Decision("Come out");
            }
            Thread.Sleep(250);
            break;
        }
        case 5:
        {
            Type("Weird. ");
            Thread.Sleep(500);
            TypeLine($"{name} doesn't seem to be around.");
            Thread.Sleep(1000);
            bool yes = YesNoQuery($"Go look for {name}? (y/n) ");
            Thread.Sleep(500);
            if (!yes)
            {
                string[] messages = new[]
                {
                    "Perhaps he will come back on his own.",
                    "Some time has passed. But maybe he will be back soon.",
                    "Maybe, if you just keep waiting.",
                    "He can't be gone forever...",
                    "If you just keep waiting...",
                    "...",
                    "Maybe... maybe it's better this way."
                };
                foreach (string m in messages)
                {
                    TypeLine(m);
                    Thread.Sleep(Random.Shared.Next(2000, 5000));
                }
                TypeLine("End 1: Waiting");
                Environment.Exit(0);
            }
            TypeLine($"You decide to go look for {name}.");
            List<string> choices = new()
            {
                "In the closet",
                "Under the table",
                "In the fridge??",
                "In the basement",
                "On the... roof?",
                "In the bushes",
            };
            TypeLine($"Where will you look for {name}?");
            while (choices.Count > 0)
            {
                int selected = Decision(choices.ToArray());
                TypeLine($"{name} wasn't there. Try somewhere else.");
                choices.RemoveAt(selected - 1);
            }
            Thread.Sleep(1500);
            Type("You look behind you and... ");
            Thread.Sleep(250);
            TypeLine($"{name} is also not there.");
            Thread.Sleep(2000);
            TypeLine("Perhaps he will show up tomorrow.");
            Thread.Sleep(2000);
            break;
        }
        case 6:
        {
            CancellationTokenSource cts = new();

            reputation -= 222525;
            TypeLine($"You're waking up and out of the corner of your eye you see {name}! ");
            Thread.Sleep(500);
            Type($"But wait, where did {name} go?");
            Thread.Sleep(200);
            TypeLine("...", 750);
            TypeLine("It seems to have just disappeared? Perhaps you imagined it?");
            Thread.Sleep(1000);
            TypeLine("Perhaps you should check your reputation -- it could explain this odd behavior...");
            if (Decision("Yes, check it", "No") == 2)
            {
                Console.WriteLine("Scaredy cat");
                Console.WriteLine("Here you get another chance");
                if (Decision("Yes, check it", "No") == 2) Environment.Exit(0);
            }
            Type("Your reputation is: ");
            Thread.Sleep(1000);
            Console.WriteLine("feelingwatched".Red());
            Thread.Sleep(5);
            Console.Write(Ansi.ClearPrevLine);
            Console.WriteLine($"Your reputation is: {reputation}");
            Thread.Sleep(500);
            TypeLine($"{name} is probably angry that you abandoned it yesterday. You should hide...".Red());
            Thread.Sleep(250);
            int hide = Decision("Hide in closet", "Hide under table");
            Thread.Sleep(1000);
            if (hide == 2)
            {
                TypeLine("I thought we already established hiding under the table isn't a good idea.");
                Thread.Sleep(500);
                Decision("Hide in closet");
                Thread.Sleep(500);
            }
            TypeLine("You get in the closet.");
            Thread.Sleep(2000);
            Type("It seems qui- ");
            _ = Task.Run(() => Console.Shake(250, 2, 2));
            Thread.Sleep(500);
            TypeLine("You think you hear something pacing around.");

            Thread.Sleep(500);
            Console.Shake(250, 2, 2);
            Thread.Sleep(1000);
            Console.Shake(250, 2, 2);
            Thread.Sleep(500);

            TypeLine("Come out?");
            if (Decision("Yes", "No") == 1) goto comeOut;

            _ = Task.Run(() => Console.Shake(250, 2, 2));
            Thread.Sleep(500);
            TypeLine("It sounds like something heavy is... moving?");

            Console.Shake(250, 2, 2);
            Thread.Sleep(750);
            Console.Shake(250, 2, 2);
            Thread.Sleep(2750);

            TypeLine("Come out?");
            if (Decision("Yes", "No") == 1) goto comeOut;

            _ = Task.Run(() =>
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.Shake(100, 2, 4);
                    Thread.Sleep(150);
                }
            });
            Thread.Sleep(500);
            TypeLine("There's still some noises outside. Seems to be some sort of banging.");
            Thread.Sleep(4000);
            TypeLine("Come out?");
            if (Decision("Yes", "No") == 1) goto comeOut;

            _ = Task.Run(() =>
            {
                while (!cts.Token.IsCancellationRequested)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        Thread.Sleep(100);
                        Console.Shake(100, 2, 4);
                    }
                    Thread.Sleep(4000);
                }
            }, cts.Token);

            _ = Task.Run(() =>
            {
                while (!cts.Token.IsCancellationRequested)
                {
                    Console.Shake(250, 2, 2);
                    Thread.Sleep(Random.Shared.Next(150, 2000));
                    Console.Shake(250, 2, 2);
                    Thread.Sleep(Random.Shared.Next(150, 2750));
                }
            }, cts.Token);

            Thread.Sleep(4000);
            TypeLine("Come out?");
            Decision("No");

            Thread.Sleep(4000);
            Decision("No.");

            Thread.Sleep(3000);
            Decision(Enumerable.Repeat("I'm not going out.", 3).ToArray());

            Thread.Sleep(2000);
            Decision(Enumerable.Repeat("Not now, not ever.", 5).ToArray());

            Thread.Sleep(2000);
            Decision(Enumerable.Repeat("Never.", 10).ToArray());

            Thread.Sleep(2000);
            Console.WriteLine(Random.Shared.GetString(['0', ' '], 16).Red());
            Decision(Enumerable.Repeat("You can't make me.".BrightRed().ToString(), 10).ToArray());

            Thread.Sleep(2000);

            Decision(Enumerable.Repeat("Y̸̯̽ò̸̞ủ̶͉ ̴̡̏c̵̩̋a̷̹͛n̶̥͝'̵̘̑t̴̮̚ ̸̲́ḿ̷̱a̴̱͆k̷̥̎e̶̦̎ ̷͓͛m̶̻̉e̸̺͝.̴̳̎".Red().ToString(), 10).ToArray());
            for (int i = 0; i < 4000; i++)
            {
                Console.WriteLine(
                    new string("Y̸̯̽ò̸̞ủ̶͉ ̴̡̏c̵̩̋a̷̹͛n̶̥͝'̵̘̑t̴̮̚ ̸̲́ḿ̷̱a̴̱͆k̷̥̎e̶̦̎ ̷͓͛m̶̻̉e̸̺͝.̴̳̎".Select(c =>
                    Random.Shared.NextDouble() < (double)i / 3000 ? '0' : c).ToArray()).Red());
            }
            Console.WriteLine("End 2: 000000000000");
            Environment.Exit(1);

        comeOut:
            cts.Cancel();
            cts.Dispose();
            break;
        }
        case 7:
        {
            Thread.Sleep(1000);
            Type("You come out to see ".Blue()); TypeLine("...".Blue(), 500);
            Thread.Sleep(4000);
            Type("It's completely empty. In the distance is nothing but an inky void.", 20); TypeLine("...", 100);
            if (goodPerson)
            {
                Thread.Sleep(3000);
                TypeLine("good people don't end up here.".Magenta());
                Thread.Sleep(200);
                TypeLine("You could've sworn you heard a voice.");
                Thread.Sleep(500);
                if (Decision("What?", "Who are you?", "ignore it") != 3)
                {
                    Thread.Sleep(2000);
                    TypeLine("...there is no answer.");
                }
            }
            Thread.Sleep(2000);
            Console.WriteLine();
            Type("between the world, ".Magenta(), 30);
            Thread.Sleep(200);
            TypeLine("no flowers lie. ".Magenta(), 30);
            Thread.Sleep(400);
            TypeLine("now, the flower of pain blooms...".Red(), 30);
            Thread.Sleep(500);
            Type("and it shall soon turn into ", 30);
            Thread.Sleep(1000);
            TypeLine($"{name}.", 70);
            Thread.Sleep(2000);
            Console.WriteLine("true end: v̸̢̨̛̬̰̅̓̀̉̾̈́́͛̎͗ō̴̧̹̤̣̞̯̯̲̼̖̬̱̠͊̃̀̏̔͜͠i̷̧̢̨̞͇̠̭̰̹̩͇̝͈̰͙̎̾͋̈́͗̚͜͝ͅd̸͚̖̟̹͍̉̓̎͐͐̇͂̒̀̍̂̈̕̚͠͝b̵̤̒̊o̶̯̐̀͆̄͂r̵̙̩̦̻̪̰̝̤͈͗́͂͊̀͛͋̃̇̽͘͜n̷̢̢͔̙̹̺̬̈́̓̀́̂̓͊̑̅͐̄͋̉̌͑̚̕ę̷̤̰̈́̓̎̓͌̽̈͛̿͐");
            break;
        }
    }
}
using System.Globalization;

class Program
{
    static void InfoPanel()
    {
        const string helloUser = "Hello User";
        Console.WriteLine("\n============= INFO PANEL =============");
        Console.WriteLine($"{helloUser}");
        Console.WriteLine("\nTo use this Calculator you must follow every instruction each option gives you.");
        Console.WriteLine("\nEach calculation is precisely done or at least almost precisely...");
        Console.WriteLine("\nThe Smarter Calculator allows you to write the texts \"M, B, T, Qa etc...\"");
        Console.WriteLine("\nThe Default Calculator makes you write larger numbers, which can be pretty annoying for your situation...");
        Console.Write("And it is also very restricted and limited.");
        Console.WriteLine("\n========================================\n");
    }

    static void DefaultCalculator(double tickrateFS, double tickrateBT, double tickrateMS, double tickrateJF, double tickratePP, double newTickrate)
    {
        string[] timeSelection = { "seconds", "minutes", "hours" };
        string[] stats = { "FS", "BT", "MS", "JF", "PP" };

        Console.WriteLine("Which stat do you want to calculate? (FS, BT, MS, JF, PP):");
        string inputStat = Console.ReadLine()?.Trim().ToUpper() ?? "";

        if (inputStat == stats[0]) newTickrate = tickrateFS;
        else if (inputStat == stats[1]) newTickrate = tickrateBT;
        else if (inputStat == stats[2]) newTickrate = tickrateMS;
        else if (inputStat == stats[3]) newTickrate = tickrateJF;
        else if (inputStat == stats[4]) newTickrate = tickratePP;
        else
        {
            Console.WriteLine("Invalid stat selected!");
            return;
        }

        Console.WriteLine("How much are you gaining per tick on that stat?");
        // Substitui virgulas por pontos para evitar erros de formatação
        double rawGain = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);

        Console.WriteLine("Do you wish to calculate in Seconds, Minutes or Hours?");
        string inputTime = Console.ReadLine()?.Trim().ToLower() ?? "";

        double totalSeconds = 0;

        if (inputTime == timeSelection[0]) // seconds
        {
            Console.WriteLine("How many seconds do you want?");
            totalSeconds = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
        }
        else if (inputTime == timeSelection[1]) // minutes
        {
            Console.WriteLine("How many minutes do you want?");
            double minutes = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
            totalSeconds = minutes * 60;
        }
        else if (inputTime == timeSelection[2]) // hours
        {
            Console.WriteLine("How many hours do you want?");
            double hours = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
            totalSeconds = hours * 3600;
        }
        else
        {
            Console.WriteLine("Invalid time unit!");
            return;
        }

        double completedTicks = Math.Floor(totalSeconds / newTickrate);
        double totalStat = rawGain * completedTicks;

        Console.WriteLine($"In {totalSeconds} seconds ({completedTicks:N0} ticks), you will have earned {totalStat:N0} {inputStat}!");
    }
    static void Main(string[] args)
    {

        double tickrateFS = 0.72; // segundos de cada tick
        double tickrateBT = 1.25;
        double tickrateMS = 2.0;
        double tickrateJF = 1.5;
        double tickratePP = 1.5;
        double newTickrate = 0;

        int userOption;
        
        Console.WriteLine("======== SPTS Calculator ========");
        // List of the calculator Instructions
        Console.WriteLine("\n1 - Smarter Calculation");
        Console.WriteLine("2 - Default Calculation");
        Console.WriteLine("3 - Info Panel");
        Console.WriteLine("0 - Exit");
        Console.Write("\nOption: ");
        userOption = int.Parse(Console.ReadLine());

        // Switch com user option
        switch (userOption)
        {
            case 1:
                Console.WriteLine("Smart Calculator is under development");
                break;

            case 2:
                DefaultCalculator(tickrateFS, 
                    tickrateBT, 
                    tickrateMS, 
                    tickrateJF, 
                    tickratePP, 
                    newTickrate);
                break;

            case 3:
                InfoPanel();
                break;

            case 0:
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("Please insert the options avaiable");
                break;
        }

        Console.ReadLine(); // Programa não fechar.
    }
}
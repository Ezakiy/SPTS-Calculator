using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        string[] timeSelection = { "seconds", "minutes", "hours" };
        string[] stats = { "FS", "BT", "MS", "JF", "PP" };

        double tickrateFS = 0.72; // segundos de cada tick
        double tickrateBT = 1.25;  
        double tickrateMS = 2.0;
        double tickrateJF = 1.5;
        double tickratePP = 1.5;
        double newTickrate = 0;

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
}
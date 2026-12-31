using System.Globalization;
using System.Security.Cryptography.X509Certificates;

class Program
{
    const int statsSize = 5;
    const int illionSize = 9;
    const int arrayTimeSize = 3;
    // Read only Arrays
    static string[] stats = new string[statsSize] { "FS", "BT", "MS", "JF", "PP" };
    static double[] tickrates = new double[statsSize] { 0.72, 1.25, 2.0, 1.5, 1.5 }; // Seconds of each tick
    static string[] illionSeries = new string[illionSize] { "B", "T", "QA", "QI", "SX", "SP", "OC", "NO", "DC" };
    static double[] illionDouble = new double[illionSize] { 1e9, 1e12, 1e15, 1e18, 1e21, 1e24, 1e27, 1e30, 1e33 }; // Billion, Trillion etc... equations...

    static void InfoPanel()
    {
        const string helloUser = "Hello User";
        Console.WriteLine("\n============= INFO PANEL =============");
        Console.WriteLine($"{helloUser}");
        Console.WriteLine("\n# To use this Calculator you must follow every instruction each option gives you.");
        Console.WriteLine("\n# Each calculation is precisely done or at least almost precisely...");
        Console.WriteLine("\n# The Smarter Calculator allows you to write the texts \"M, B, T, Qa etc...\"");
        Console.WriteLine("\n## How much do you earn per tick? YOU SAY -> 7,839qa for example... Please keep in mind to double check what you wrote.");
        Console.WriteLine("\n### Time to Calculate? YOU SAY -> 1 hours (yes please do type \"seconds\", \"minutes\", \"hours\". Please keep in mind to double check what you wrote.");
        Console.WriteLine("\n# The Default Calculator makes you write larger numbers, which can be pretty annoying for your situation...");
        Console.Write("And it is also very restricted and limited.");
        Console.WriteLine("\n\n# The correct way to use the Default Calculator you may ask?");
        Console.WriteLine("## Imagine your number is (172.68T), you will want to write: 172,680,000,000,000 | Yes you do need to write all those zeros, counting them as billion, million, thousands and hundreds.");
        Console.WriteLine("\n========================================\n");
    }

    static void SmartCalculator()
    {
        // Array
        string[] timeUnits = new string[arrayTimeSize] { "seconds", "minutes", "hours" };

        // Variables:
        string statChosen, statEarned, rawStatEarned, timeUnitChosen, rawTimeUnitChosen, timeUnitFound;
        double illionDoubleFound, totalMultipliedStat = 0, totalStatGained, convertedRawStatEarned = 0, completedTicks = 0;
        int convertedRawTime, totalSeconds = 0, matchIllionDouble = 0, matchTimeUnit = 0, matchTickrate = 0, positionIllion = -1, positionTimeUnit = -1;

        Console.WriteLine("\n============== Smart Calculator ==============");
        Console.WriteLine(); // Blank space

        // Loop to show avaiable stats.
        foreach (string stat in stats)
        {
            Console.Write($"{stat} | ");
        }

        Console.WriteLine("\n\nWhich Stat are you training?");
        statChosen = Console.ReadLine()?.Trim().ToUpper() ?? "";

        Console.WriteLine("\nHow much do you earn per tick?");
        statEarned = Console.ReadLine()?.Trim().ToUpper() ?? ""; // Save what the user says.

        // Encontrar quanto tempo ele quer de "treino".
        Console.WriteLine("Time to Calculate?");
        timeUnitChosen = Console.ReadLine()?.Trim().ToLower() ?? "";

        // Find chosen stat
        for (int i = 0; i <= stats.Length - 1; i++)
        {
            matchTickrate++; // Guarda o elemento.
            if (statChosen == stats[i]) // Encontrado o elemento dos stats e tickrate
            {
                break;
            }
        }

        // Find illionSerie.
        for (int i = 0; i <= illionSeries.Length - 1; i++)
        {
            positionIllion = statEarned.IndexOf(illionSeries[i]);
            matchIllionDouble++;

            if (positionIllion != -1) // When he finds the illion then we leave the For Cicle.
            {
                break;
            }
        }

        // Find timeUnit
        for (int i = 0; i <= timeUnits.Length - 1; i++)
        {
            positionTimeUnit = timeUnitChosen.IndexOf(timeUnits[i]); // 3600seconds ---> it finds the word "seconds" in the first Cicle
            matchTimeUnit++;
            if (positionTimeUnit != -1)
            {
                break;
            }
        }

        // Guardas contra "não encontrado" (-1) para não rebentar no Substring ou fora do array
        if (positionIllion == -1 || matchIllionDouble - 1 >= illionDouble.Length)
        {
            Console.WriteLine("Invalid stat gain format!");
            return;
        }

        if (positionTimeUnit == -1 || matchTimeUnit - 1 >= timeUnits.Length)
        {
            Console.WriteLine("Invalid time unit format!");
            return;
        }

        if (matchTickrate - 1 >= tickrates.Length)
        {
            Console.WriteLine("Invalid stat selected!");
            return;
        }

        // We want to isolate the number of the statEarned to convert it.
        rawStatEarned = statEarned.Substring(0, positionIllion).Trim().Replace(',', '.');
        convertedRawStatEarned = double.Parse(rawStatEarned, CultureInfo.InvariantCulture); // Aceita "." ou "," conforme a cultura
        illionDoubleFound = illionDouble[matchIllionDouble - 1]; // Find the matching Scientific Number = illion Letter.
        string illionLetterFound = illionSeries[matchIllionDouble - 1].ToString();

        // Isolate the number from string and convert to int.
        rawTimeUnitChosen = timeUnitChosen.Substring(0, positionTimeUnit).Trim();
        convertedRawTime = int.Parse(rawTimeUnitChosen); // 3600, numero isolado.
        timeUnitFound = timeUnits[matchTimeUnit - 1]; // Finds the matching Time Unit. For EX: seconds

        // Convert RawTime into seconds. (from minutes to seconds and hours to seconds)
        if (timeUnitFound == timeUnits[0]) totalSeconds = convertedRawTime; // seconds
        else if (timeUnitFound == timeUnits[1]) totalSeconds = convertedRawTime * 60; // minutes
        else if (timeUnitFound == timeUnits[2]) totalSeconds = convertedRawTime * 3600; // hours
        else
        {
            Console.WriteLine("Please insert a time unit (seconds, minutes, hours): ");
            return;
        }

        totalMultipliedStat = convertedRawStatEarned * illionDoubleFound;

        completedTicks = Math.Floor(totalSeconds / tickrates[matchTickrate - 1]);
        totalStatGained = totalMultipliedStat * completedTicks;

        // Descobre a maior escala que totalStatGained já atingiu nos arrays
        int finalIndex = matchIllionDouble - 1;
        for (int i = finalIndex + 1; i < illionDouble.Length; i++)
        {
            if (totalStatGained >= illionDouble[i])
            {
                finalIndex = i;
            }
            else
            {
                break;
            }
        }

        illionLetterFound = illionSeries[finalIndex];
        double displayValue = totalStatGained / illionDouble[finalIndex];

        Console.WriteLine($"\nEarned {displayValue:N0}{illionLetterFound} (raw: {totalStatGained:N0}){illionLetterFound} in {totalSeconds} seconds.");
    }
    static void DefaultCalculator(double newTickrate)
    {
            
            string[] timeSelection = { "seconds", "minutes", "hours" };
           
            Console.WriteLine("\nWhich stat do you want to calculate? (FS, BT, MS, JF, PP):");
            string inputStat = Console.ReadLine()?.Trim().ToUpper() ?? "";

            if (inputStat == stats[0]) newTickrate = tickrates[0];
            else if (inputStat == stats[1]) newTickrate = tickrates[1];
            else if (inputStat == stats[2]) newTickrate = tickrates[2];
            else if (inputStat == stats[3]) newTickrate = tickrates[3];
            else if (inputStat == stats[4]) newTickrate = tickrates[4];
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
          
        double newTickrate = 0;
        int userOption;

        Console.WriteLine("=========== SPTS Calculator ===========");
        Console.WriteLine("\n====== PLEASE READ THE INFO PANEL BEFORE CALCULATING ======");
        do
        {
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
                    SmartCalculator();
                    break;

                case 2:
                    DefaultCalculator(newTickrate);
                    break;

                case 3:
                    InfoPanel();
                    break;

                case 0:
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("\nPlease insert the options avaiable");
                    break;
            }
        } while (userOption != 0); // se for 0 então o programa sai     
    }
}
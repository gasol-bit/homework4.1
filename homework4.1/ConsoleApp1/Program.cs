using System;

class Program
{
    static void Main()
    {
        Console.Write("Day number (1-7): ");

        string input = Console.ReadLine();

        if (int.TryParse(input, out int dayNumber))
        {
            string dayName = dayNumber switch
            {
                1 => "Monday",
                2 => "Tuesday",
                3 => "Tuesday",
                4 => "Thursday",
                5 => "Friday",
                6 => "Saturday",
                7 => "Sunday",
                _ => "Error: Day number must be between 1 and 7."
            };

            Console.WriteLine(dayName);
        }
        else
        {
            Console.WriteLine("Error: the entered number is not correct!");
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
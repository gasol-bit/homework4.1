using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter the first number: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Enter the second number: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Enter a mathematical operation (+, -, *, /): ");
        string operation = Console.ReadLine();

        int result;

        switch (operation)
        {
            case "+":
                result = a + b;
                Console.WriteLine($"Result: {result}");
                break;

            case "-":
                result = a - b;
                Console.WriteLine($"Result: {result}");
                break;

            case "*":
                result = a * b;
                Console.WriteLine($"Result: {result}");
                break;

            case "/":
                if (b == 0)
                {
                    Console.WriteLine("Error: You cannot divide by zero!");
                }
                else
                {
                    result = a / b;
                    Console.WriteLine($"Result: {result}");
                }
                break;

            default:
                Console.WriteLine("Error: unknown operation!.");
                break;
        }

       
        Console.ReadKey();
    }
}

namespace ECommerceDapperApp.Utilities;

public static class ConsoleHelper
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int result)) return result;
            Console.WriteLine("Invalid input. Please enter a valid number.");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal result)) return result;
            Console.WriteLine("Invalid input. Please enter a valid decimal number.");
        }
    }

    public static string ReadString(string prompt, bool allowEmpty = false)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Trim() ?? "";
            if (allowEmpty || !string.IsNullOrWhiteSpace(input)) return input;
            Console.WriteLine("Input cannot be empty.");
        }
    }
}
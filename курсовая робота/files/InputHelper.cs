namespace MusicManager.UI;

/// <summary>
/// Допоміжний клас для безпечного зчитування даних із консолі.
/// </summary>
public static class InputHelper
{
    public static string ReadString(string prompt, bool required = true)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine()?.Trim();
            if (!required && string.IsNullOrEmpty(value)) return string.Empty;
            if (!string.IsNullOrEmpty(value)) return value;
            PrintError("Значення не може бути порожнім. Спробуйте ще раз.");
        }
    }

    public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;
            PrintError($"Введіть ціле число від {min} до {max}.");
        }
    }

    public static int ReadDuration(string prompt)
    {
        while (true)
        {
            Console.Write(prompt + " (хв:сс, напр. 3:45): ");
            string? input = Console.ReadLine()?.Trim();
            if (input is not null)
            {
                var parts = input.Split(':');
                if (parts.Length == 2 && int.TryParse(parts[0], out int min) && int.TryParse(parts[1], out int sec) && min >= 0 && sec >= 0 && sec < 60)
                    return min * 60 + sec;
                if (int.TryParse(input, out int totalSec) && totalSec >= 0)
                    return totalSec;
            }
            PrintError("Невірний формат. Введіть тривалість як хв:сс (наприклад, 4:23).");
        }
    }

    public static bool ReadYesNo(string prompt)
    {
        Console.Write(prompt + " (т/н): ");
        string? ans = Console.ReadLine()?.Trim().ToLower();
        return ans is "т" or "так" or "y" or "yes";
    }

    public static Guid? ReadGuid(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Trim();
        if (Guid.TryParse(input, out Guid id)) return id;
        return null;
    }

    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("  ✗ " + message);
        Console.ResetColor();
    }

    public static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("  ✓ " + message);
        Console.ResetColor();
    }

    public static void PrintInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  " + message);
        Console.ResetColor();
    }

    public static void WaitForKey(string message = "Натисніть Enter для продовження...")
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\n" + message);
        Console.ResetColor();
        Console.ReadLine();
    }
}
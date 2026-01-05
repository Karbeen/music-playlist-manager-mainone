using System;

namespace MusicPlaylistManager;

public static class ConsoleUi
{
    public static void ClearAndHeader(string title)
    {
        Console.Clear();
        Title(title);
        Console.WriteLine();
    }

    public static void Title(string text)
    {
        var old = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(text);
        Console.ForegroundColor = old;
    }

    public static void Section(string text)
    {
        var old = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(text);
        Console.ForegroundColor = old;
    }

    public static void Success(string text)
    {
        var old = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(text);
        Console.ForegroundColor = old;
    }

    public static void Error(string text)
    {
        var old = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(text);
        Console.ForegroundColor = old;
    }

    public static void Info(string text)
    {
        var old = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine(text);
        Console.ForegroundColor = old;
    }

    public static void Pause(string message = "Press any key to continue...")
    {
        Console.WriteLine();
        Info(message);
        Console.ReadKey(true);
    }

    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write($"{prompt} ");
            var input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;

            Error($"Please enter a number between {min} and {max}.");
        }
    }

    public static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} ");
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Error("Input cannot be empty.");
        }
    }

    public static string Fit(string text, int width)
    {
        text ??= "";
        text = text.Trim();

        if (text.Length == width) return text;
        if (text.Length < width) return text.PadRight(width);

        // trim & add ellipsis
        if (width <= 3) return text.Substring(0, width);
        return text.Substring(0, width - 3) + "...";
    }
}

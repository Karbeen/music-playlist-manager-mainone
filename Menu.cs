using System;

namespace MusicPlaylistManager;

public static class Menu
{
    public static void Print()
    {
        Console.WriteLine();
        Console.WriteLine("=== Music Playlist Manager (Linked List) ===");
        Console.WriteLine("1  - Load placeholder dataset (10 songs)");
        Console.WriteLine("2  - Display playlist");
        Console.WriteLine("3  - Add song");
        Console.WriteLine("4  - Delete song by title");
        Console.WriteLine("5  - Delete song by position");
        Console.WriteLine("6  - Sort by artist");
        Console.WriteLine("7  - Sort by duration");
        Console.WriteLine("8  - Search by title");
        Console.WriteLine("9  - Shuffle playlist");
        Console.WriteLine("10 - Playback simulation");
        Console.WriteLine("0  - Exit");
    }


    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine();
            if (int.TryParse(s, out int val)) return val;
            Console.WriteLine("Please enter a valid number.");
        }
    }

    public static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
            Console.WriteLine("Input cannot be empty.");


        }
    }


}

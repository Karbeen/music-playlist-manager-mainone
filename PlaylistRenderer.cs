using System;
using System.Collections.Generic;

namespace MusicPlaylistManager;

public static class PlaylistRenderer
{
    public static void PrintHeader(int count)
    {
        Console.WriteLine($"Songs in playlist: {count}");
        Console.WriteLine();

        Console.WriteLine(
            $"{"Idx",3} | " +
            $"{"Title",-20} | " +
            $"{"Artist",-15} | " +
            $"{"Album",-15} | " +
            $"{"Dur",-5} | " +
            $"{"Genre",-10}"
        );

        Console.WriteLine(new string('-', 78));
    }

    public static void PrintRow(int index, Song song)
    {
        Console.WriteLine(
            $"{index,3} | " +
            $"{Truncate(song.Title, 20),-20} | " +
            $"{Truncate(song.Artist, 15),-15} | " +
            $"{Truncate(song.Album, 15),-15} | " +
            $"{Song.FormatDuration(song.DurationSeconds),5} | " +
            $"{Truncate(song.Genre, 10),-10}"
        );
    }

    public static void PrintAll(IEnumerable<Song> songs)
    {
        int index = 0;
        var list = new List<Song>(songs);

        PrintHeader(list.Count);

        foreach (var song in list)
        {
            PrintRow(index, song);
            index++;
        }
    }

    private static string Truncate(string value, int max)
    {
        if (value.Length <= max) return value;
        return value.Substring(0, max - 1) + "…";
    }
}

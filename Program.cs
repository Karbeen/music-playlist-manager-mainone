using System;

namespace MusicPlaylistManager;

class Program
{
    static void Main()
    {
        var playlist = new PlaylistLinkedList();
        var rng = new Random();
        bool running = true;

        while (running)
        {
            Console.Clear();
            Menu.Print();
            int choice = Menu.ReadInt("");

            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    playlist.Clear();
                    TestData.LoadPlaceholderData(playlist);
                    Console.WriteLine("Placeholder dataset loaded.");
                    break;

                case 2:
                    PlaylistRenderer.PrintAll(playlist.AsEnumerable());
                    break;

                case 3:
                    AddSongFlow(playlist);
                    break;

                case 4:
                    DeleteByTitleFlow(playlist);
                    break;

                case 5:
                    DeleteByPositionFlow(playlist);
                    break;

                case 6:
                    playlist.SortByArtist();
                    Console.WriteLine("Playlist sorted by artist.");
                    PlaylistRenderer.PrintAll(playlist.AsEnumerable());
                    break;

                case 7:
                    playlist.SortByDuration();
                    Console.WriteLine("Playlist sorted by duration.");
                    PlaylistRenderer.PrintAll(playlist.AsEnumerable());
                    break;

                case 8:
                    SearchByTitleFlow(playlist);
                    break;

                case 9:
                    playlist.Shuffle(rng);
                    Console.WriteLine("Playlist shuffled.");
                    PlaylistRenderer.PrintAll(playlist.AsEnumerable());
                    break;

                case 10:
                    PlaybackMenuFlow(playlist);
                    break;

                case 0:
                    running = false;
                    continue;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey(true);
        }
    }

    // ================= FLOW METHODS =================

    static void AddSongFlow(PlaylistLinkedList playlist)
    {
        Console.Write("Title: ");
        string title = Console.ReadLine() ?? "";

        Console.Write("Artist: ");
        string artist = Console.ReadLine() ?? "";

        Console.Write("Album: ");
        string album = Console.ReadLine() ?? "";

        Console.Write("Duration (seconds): ");
        int duration = int.TryParse(Console.ReadLine(), out int d) ? d : 0;

        Console.Write("Genre: ");
        string genre = Console.ReadLine() ?? "";

        playlist.AddLast(new Song(title, artist, album, duration, genre));
        Console.WriteLine("Song added successfully.");
    }

    static void DeleteByTitleFlow(PlaylistLinkedList playlist)
    {
        Console.Write("Enter title to delete: ");
        string title = Console.ReadLine() ?? "";

        bool removed = playlist.RemoveByTitle(title);
        Console.WriteLine(removed ? "Song removed." : "Song not found.");
    }

    static void DeleteByPositionFlow(PlaylistLinkedList playlist)
    {
        Console.Write("Enter index to delete: ");
        int index = int.TryParse(Console.ReadLine(), out int i) ? i : -1;

        bool removed = playlist.RemoveAt(index);
        Console.WriteLine(removed ? "Song removed." : "Invalid index.");
    }

    static void SearchByTitleFlow(PlaylistLinkedList playlist)
    {
        Console.Write("Enter title to search: ");
        string title = Console.ReadLine() ?? "";

        int index = playlist.FindIndexByTitle(title);
        Console.WriteLine(index >= 0
            ? $"Song found at index {index}."
            : "Song not found.");
    }

    // ================= PLAYBACK MENU =================

    static void PlaybackMenuFlow(PlaylistLinkedList playlist)
    {
        if (playlist.IsEmpty)
        {
            Console.WriteLine("Playlist is empty.");
            return;
        }

        var queue = new PlaybackQueue(playlist);
        bool inPlayback = true;

        while (inPlayback)
        {
            Console.WriteLine("\n=== Playback Controls ===");
            Console.WriteLine("1 - Play current song");
            Console.WriteLine("2 - Next song");
            Console.WriteLine("3 - Previous song");
            Console.WriteLine("4 - Toggle loop current song");
            Console.WriteLine("0 - Exit playback");
            Console.Write("Choose an option: ");

            int choice = int.TryParse(Console.ReadLine(), out int c) ? c : -1;

            switch (choice)
            {
                case 1:
                    queue.PlayCurrent();
                    break;

                case 2:
                    queue.Next();
                    break;

                case 3:
                    queue.Previous();
                    break;

                case 4:
                    queue.ToggleLoop();
                    break;

                case 0:
                    inPlayback = false;
                    break;

                default:
                    Console.WriteLine("Invalid playback option.");
                    break;
            }
        }
    }
}

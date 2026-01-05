namespace MusicPlaylistManager;

public static class TestData
{
    public static void LoadPlaceholderData(PlaylistLinkedList playlist)
    {
        playlist.Clear();

        playlist.AddLast(new Song(
            "Shape of You",
            "Ed Sheeran",
            "Divide",
            233,
            "Pop"
        ));

        playlist.AddLast(new Song(
            "Bohemian Rhapsody",
            "Queen",
            "A Night at the Opera",
            355,
            "Rock"
        ));

        playlist.AddLast(new Song(
            "Blinding Lights",
            "The Weeknd",
            "After Hours",
            200,
            "Synth-Pop"
        ));

        playlist.AddLast(new Song(
            "Rolling in the Deep",
            "Adele",
            "21",
            228,
            "Soul"
        ));

        playlist.AddLast(new Song(
            "Hotel California",
            "Eagles",
            "Hotel California",
            391,
            "Rock"
        ));

        playlist.AddLast(new Song(
            "Perfect",
            "Ed Sheeran",
            "Divide",
            263,
            "Pop"
        ));

        playlist.AddLast(new Song(
            "Levitating",
            "Dua Lipa",
            "Future Nostalgia",
            203,
            "Disco-Pop"
        ));

        playlist.AddLast(new Song(
            "Uptown Funk",
            "Mark Ronson ft. Bruno Mars",
            "Uptown Special",
            270,
            "Funk"
        ));

        playlist.AddLast(new Song(
            "Bad Guy",
            "Billie Eilish",
            "When We All Fall Asleep",
            194,
            "Electropop"
        ));

        playlist.AddLast(new Song(
            "Counting Stars",
            "OneRepublic",
            "Native",
            257,
            "Pop-Rock"
        ));
    }
}

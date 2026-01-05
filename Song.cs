namespace MusicPlaylistManager;

public class Song
{
    public string Title { get; }
    public string Artist { get; }
    public string Album { get; }
    public int DurationSeconds { get; }   // store as seconds (easy to sort)
    public string Genre { get; }

    public Song(string title, string artist, string album, int durationSeconds, string genre)
    {
        Title = title;
        Artist = artist;
        Album = album;
        DurationSeconds = durationSeconds;
        Genre = genre;
    }

    public override string ToString()
    {
        return $"{Title} | {Artist} | {Album} | {FormatDuration(DurationSeconds)} | {Genre}";
    }

    public static string FormatDuration(int seconds)
    {
        int mins = seconds / 60;
        int secs = seconds % 60;
        return $"{mins}:{secs:D2}";
    }
}

namespace MusicPlaylistManager;

class PlaybackQueue
{
    private readonly PlaylistLinkedList playlist;
    private int currentIndex = 0;
    private bool loopCurrent = false;

    public PlaybackQueue(PlaylistLinkedList playlist)
    {
        this.playlist = playlist;
    }

    public void PlayCurrent()
    {
        var song = playlist.GetAt(currentIndex);
        if (song != null)
            Console.WriteLine($"▶ Now playing: {song.Title} by {song.Artist}");
    }

    public void Next()
    {
        if (!loopCurrent)
            currentIndex = (currentIndex + 1) % playlist.Count;

        PlayCurrent();
    }

    public void Previous()
    {
        if (!loopCurrent)
            currentIndex = (currentIndex - 1 + playlist.Count) % playlist.Count;

        PlayCurrent();
    }

    public void ToggleLoop()
    {
        loopCurrent = !loopCurrent;
        Console.WriteLine(loopCurrent
            ? "Looping current song ON."
            : "Looping current song OFF.");
    }
}

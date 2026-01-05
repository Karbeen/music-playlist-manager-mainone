using System;

namespace MusicPlaylistManager;

public class PlaybackManager
{
    private readonly PlaylistLinkedList playlist;
    private int currentIndex;
    private bool loopCurrent;

    public PlaybackManager(PlaylistLinkedList playlist)
    {
        this.playlist = playlist;
        currentIndex = 0;
        loopCurrent = false;
    }

    public void ToggleLoopCurrent()
    {
        loopCurrent = !loopCurrent;
        Console.WriteLine(loopCurrent ? "Loop current: ON" : "Loop current: OFF");
    }

    public void PlayCurrent()
    {
        if (playlist.IsEmpty)
        {
            Console.WriteLine("Playlist is empty. Nothing to play.");
            return;
        }

        var song = playlist.GetAt(currentIndex);
        Console.WriteLine($"Now playing [{currentIndex}]: {song}");
    }

    public void Next()
    {
        if (playlist.IsEmpty)
        {
            Console.WriteLine("Playlist is empty.");
            return;
        }

        if (!loopCurrent)
        {
            currentIndex++;
            if (currentIndex >= playlist.Count) currentIndex = 0;
        }

        PlayCurrent();
    }

    public void Previous()
    {
        if (playlist.IsEmpty)
        {
            Console.WriteLine("Playlist is empty.");
            return;
        }

        if (!loopCurrent)
        {
            currentIndex--;
            if (currentIndex < 0) currentIndex = playlist.Count - 1;
        }

        PlayCurrent();
    }

    public void ResetToStart()
    {
        currentIndex = 0;
    }
}

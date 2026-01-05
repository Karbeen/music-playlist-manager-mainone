using System;

namespace MusicPlaylistManager;

public class PlaylistLinkedList
{
    private Node? head;

    public int Count { get; private set; }

    public bool IsEmpty => head == null;

    public void Clear()
    {
        head = null;
        Count = 0;
    }

    public void AddLast(Song song)
    {
        var newNode = new Node(song);

        if (head == null)
        {
            head = newNode;
            Count = 1;
            return;
        }

        Node current = head;
        while (current.Next != null)
            current = current.Next;

        current.Next = newNode;
        Count++;
    }

    public bool RemoveByTitle(string title)
    {
        if (head == null) return false;

        // if head matches
        if (string.Equals(head.Data.Title, title, StringComparison.OrdinalIgnoreCase))
        {
            head = head.Next;
            Count--;
            return true;
        }

        Node current = head;
        while (current.Next != null)
        {
            if (string.Equals(current.Next.Data.Title, title, StringComparison.OrdinalIgnoreCase))
            {
                current.Next = current.Next.Next; // relink (skip deleted node)
                Count--;
                return true;
            }

            current = current.Next;
        }

        return false;
    }

    public bool RemoveAt(int index)
    {
        if (index < 0 || index >= Count) return false;
        if (head == null) return false;

        if (index == 0)
        {
            head = head.Next;
            Count--;
            return true;
        }

        Node current = head;
        for (int i = 0; i < index - 1; i++)
            current = current.Next!;

        current.Next = current.Next!.Next;
        Count--;
        return true;
    }

    public int FindIndexByTitle(string title)
    {
        int idx = 0;
        Node? current = head;

        while (current != null)
        {
            if (string.Equals(current.Data.Title, title, StringComparison.OrdinalIgnoreCase))
                return idx;

            current = current.Next;
            idx++;
        }

        return -1;
    }

    public Song? GetAt(int index)
    {
        if (index < 0 || index >= Count) return null;

        Node? current = head;
        for (int i = 0; i < index; i++)
            current = current!.Next;

        return current?.Data;
    }

    public void DisplayAll()
    {
        if (head == null)
        {
            Console.WriteLine("Playlist is empty.");
            return;
        }

        Console.WriteLine("Index | Title | Artist | Album | Duration | Genre");
        Console.WriteLine("--------------------------------------------------");

        int idx = 0;
        Node? current = head;

        while (current != null)
        {
            Console.WriteLine($"{idx,5} | {current.Data}");
            current = current.Next;
            idx++;
        }
    }

    // ---------- Sorting (linked-list friendly insertion sort) ----------

    public void SortByArtist()
    {
        head = InsertionSort(head, CompareByArtistThenTitle);
    }

    public void SortByDuration()
    {
        head = InsertionSort(head, CompareByDurationThenTitle);
    }

    private static int CompareByArtistThenTitle(Song a, Song b)
    {
        int c = string.Compare(a.Artist, b.Artist, StringComparison.OrdinalIgnoreCase);
        if (c != 0) return c;
        return string.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase);
    }

    private static int CompareByDurationThenTitle(Song a, Song b)
    {
        int c = a.DurationSeconds.CompareTo(b.DurationSeconds);
        if (c != 0) return c;
        return string.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase);
    }

    private static Node? InsertionSort(Node? start, Func<Song, Song, int> compare)
    {
        Node? sorted = null;
        Node? current = start;

        while (current != null)
        {
            Node? next = current.Next;   // save next before relinking
            sorted = SortedInsert(sorted, current, compare);
            current = next;
        }

        return sorted;
    }

    private static Node? SortedInsert(Node? sorted, Node nodeToInsert, Func<Song, Song, int> compare)
    {
        nodeToInsert.Next = null;

        if (sorted == null || compare(nodeToInsert.Data, sorted.Data) <= 0)
        {
            nodeToInsert.Next = sorted;
            return nodeToInsert;
        }

        Node current = sorted;
        while (current.Next != null && compare(nodeToInsert.Data, current.Next.Data) > 0)
            current = current.Next;

        nodeToInsert.Next = current.Next;
        current.Next = nodeToInsert;
        return sorted;
    }

    // ---------- Shuffle (temporary list + rebuild) ----------

    public void Shuffle(Random rng)
    {
        if (Count <= 1) return;

        // copy into a normal list temporarily
        var arr = new System.Collections.Generic.List<Song>(Count);
        Node? current = head;
        while (current != null)
        {
            arr.Add(current.Data);
            current = current.Next;
        }

        // Fisher–Yates shuffle
        for (int i = arr.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (arr[i], arr[j]) = (arr[j], arr[i]);
        }

        // rebuild linked list
        Clear();
        foreach (var s in arr)
            AddLast(s);
    }




    public IEnumerable<Song> AsEnumerable()
    {
        Node? current = head;
        while (current != null)
        {
            yield return current.Data;
            current = current.Next;
        }
    }


}



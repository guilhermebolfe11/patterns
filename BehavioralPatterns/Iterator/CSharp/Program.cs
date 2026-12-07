var playlist = new Playlist();
playlist.Add("First song");
playlist.Add("Second song");
foreach (var song in playlist) Console.WriteLine(song);

class Playlist : IEnumerable<string>
{
    private readonly List<string> songs = new();
    public void Add(string song) => songs.Add(song);
    public IEnumerator<string> GetEnumerator()
    {
        foreach (var song in songs) yield return song;
    }
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

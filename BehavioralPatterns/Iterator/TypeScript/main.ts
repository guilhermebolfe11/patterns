export {};

class Playlist implements Iterable<string> {
  private readonly songs: string[] = [];
  add(song: string): void { this.songs.push(song); }
  *[Symbol.iterator](): IterableIterator<string> {
    for (const song of this.songs) yield song;
  }
}

const playlist = new Playlist();
playlist.add('First song');
playlist.add('Second song');
for (const song of playlist) console.log(song);

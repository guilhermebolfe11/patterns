package main

import "fmt"

type playlist struct{ songs []string }

func (p *playlist) add(song string)         { p.songs = append(p.songs, song) }
func (p *playlist) iterator() *songIterator { return &songIterator{songs: p.songs} }

type songIterator struct {
	songs []string
	index int
}

func (i *songIterator) next() (string, bool) {
	if i.index >= len(i.songs) {
		return "", false
	}
	song := i.songs[i.index]
	i.index++
	return song, true
}

func main() {
	p := &playlist{}
	p.add("First song")
	p.add("Second song")
	for i := p.iterator(); ; {
		song, ok := i.next()
		if !ok {
			break
		}
		fmt.Println(song)
	}
}

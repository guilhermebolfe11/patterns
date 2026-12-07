package main

import "fmt"

type playerState interface{ pressPlay(*player) }
type player struct{ state playerState }

func (p *player) pressPlay() { p.state.pressPlay(p) }

type stopped struct{}

func (stopped) pressPlay(p *player) { fmt.Println("Playing"); p.state = playing{} }

type playing struct{}

func (playing) pressPlay(p *player) { fmt.Println("Paused"); p.state = stopped{} }

func main() {
	p := &player{state: stopped{}}
	p.pressPlay()
	p.pressPlay()
	p.pressPlay()
}

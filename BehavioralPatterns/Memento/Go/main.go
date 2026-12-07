package main

import "fmt"

type snapshot struct{ text string }
type editor struct{ text string }

func (e *editor) write(text string)  { e.text = text }
func (e *editor) save() snapshot     { return snapshot{e.text} }
func (e *editor) restore(s snapshot) { e.text = s.text }

type history struct{ snapshots []snapshot }

func (h *history) save(s snapshot) { h.snapshots = append(h.snapshots, s) }
func (h *history) pop() (snapshot, bool) {
	if len(h.snapshots) == 0 {
		return snapshot{}, false
	}
	last := len(h.snapshots) - 1
	s := h.snapshots[last]
	h.snapshots = h.snapshots[:last]
	return s, true
}

func main() {
	e, h := &editor{}, &history{}
	e.write("First draft")
	h.save(e.save())
	e.write("Changed draft")
	fmt.Println(e.text)
	if s, ok := h.pop(); ok {
		e.restore(s)
	}
	fmt.Println(e.text)
}

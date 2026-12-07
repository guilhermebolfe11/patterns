package main

import "fmt"

type observer interface{ update(int) }
type weatherStation struct{ observers []observer }

func (s *weatherStation) subscribe(o observer) { s.observers = append(s.observers, o) }
func (s *weatherStation) unsubscribe(o observer) {
	for i, current := range s.observers {
		if current == o {
			s.observers = append(s.observers[:i], s.observers[i+1:]...)
			return
		}
	}
}
func (s *weatherStation) setTemperature(t int) {
	for _, o := range append([]observer(nil), s.observers...) {
		o.update(t)
	}
}

type display struct{ name string }

func (d *display) update(t int) { fmt.Printf("%s: %d°C\n", d.name, t) }

func main() {
	s := &weatherStation{}
	phone := &display{"Phone"}
	s.subscribe(phone)
	s.subscribe(&display{"Screen"})
	s.setTemperature(22)
	s.unsubscribe(phone)
	s.setTemperature(23)
}

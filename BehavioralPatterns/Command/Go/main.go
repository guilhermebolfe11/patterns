package main

import "fmt"

type command interface {
	execute()
	undo()
}
type light struct{}

func (light) on()  { fmt.Println("Light on") }
func (light) off() { fmt.Println("Light off") }

type switchOnCommand struct{ receiver *light }

func (c switchOnCommand) execute() { c.receiver.on() }
func (c switchOnCommand) undo()    { c.receiver.off() }

type remote struct{ last command }

func (r *remote) run(c command) { c.execute(); r.last = c }
func (r *remote) undo() {
	if r.last != nil {
		r.last.undo()
		r.last = nil
	}
}

func main() {
	r := &remote{}
	r.run(switchOnCommand{&light{}})
	r.undo()
}

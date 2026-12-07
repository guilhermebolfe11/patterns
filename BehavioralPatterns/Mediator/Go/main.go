package main

import "fmt"

type mediator interface{ send(*user, string) }
type chatRoom struct{ users []*user }

func (r *chatRoom) join(u *user) { r.users = append(r.users, u) }
func (r *chatRoom) send(sender *user, message string) {
	for _, u := range r.users {
		if u != sender {
			u.receive(sender.name, message)
		}
	}
}

type user struct {
	name string
	room mediator
}

func (u *user) send(message string) { u.room.send(u, message) }
func (u *user) receive(sender, message string) {
	fmt.Printf("%s received from %s: %s\n", u.name, sender, message)
}

func main() {
	room := &chatRoom{}
	alice := &user{"Alice", room}
	bob := &user{"Bob", room}
	room.join(alice)
	room.join(bob)
	alice.send("Hello!")
}

package main

import "fmt"

// Go uses composition: prepare owns the fixed algorithm and delegates its variable step.
type beverage interface{ brew() }

func prepare(b beverage) {
	fmt.Println("Boil water")
	b.brew()
	fmt.Println("Pour into cup")
}

type tea struct{}

func (tea) brew() { fmt.Println("Steep tea") }

type coffee struct{}

func (coffee) brew() { fmt.Println("Brew coffee") }

func main() {
	prepare(tea{})
	prepare(coffee{})
}

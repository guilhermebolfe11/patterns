package main

import "fmt"

type expression interface{ interpret() int }
type number int

func (n number) interpret() int { return int(n) }

type add struct{ left, right expression }

func (a add) interpret() int { return a.left.interpret() + a.right.interpret() }

func main() {
	var expr expression = add{number(3), add{number(4), number(5)}}
	fmt.Printf("3 + (4 + 5) = %d\n", expr.interpret())
}

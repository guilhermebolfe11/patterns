package main

import "fmt"

type handler interface{ handle(int) }

type approver struct {
	role  string
	limit int
	next  handler
}

func (a approver) handle(amount int) {
	if amount <= a.limit {
		fmt.Printf("%s approved %d\n", a.role, amount)
	} else if a.next != nil {
		a.next.handle(amount)
	} else {
		fmt.Printf("Expense %d requires further approval\n", amount)
	}
}

func main() {
	var chain handler = approver{"Team lead", 100, approver{"Manager", 1000, nil}}
	for _, amount := range []int{50, 500, 5000} {
		chain.handle(amount)
	}
}

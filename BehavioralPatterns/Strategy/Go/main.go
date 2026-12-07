package main

import "fmt"

type shippingStrategy interface{ cost(int) int }
type standardShipping struct{}

func (standardShipping) cost(weight int) int { return weight * 2 }

type expressShipping struct{}

func (expressShipping) cost(weight int) int { return weight * 4 }

type checkout struct{ strategy shippingStrategy }

func (c *checkout) shippingCost(weight int) int { return c.strategy.cost(weight) }

func main() {
	c := &checkout{strategy: standardShipping{}}
	fmt.Printf("Standard: %d\n", c.shippingCost(10))
	c.strategy = expressShipping{}
	fmt.Printf("Express: %d\n", c.shippingCost(10))
}

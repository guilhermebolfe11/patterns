package main

import (
	"fmt"
	"math"
)

type shape interface{ accept(shapeVisitor) }
type shapeVisitor interface {
	visitCircle(circle)
	visitRectangle(rectangle)
}
type circle struct{ radius float64 }

func (c circle) accept(v shapeVisitor) { v.visitCircle(c) }

type rectangle struct{ width, height float64 }

func (r rectangle) accept(v shapeVisitor) { v.visitRectangle(r) }

type areaVisitor struct{}

func (areaVisitor) visitCircle(c circle) {
	fmt.Printf("Circle area: %.2f\n", math.Pi*c.radius*c.radius)
}
func (areaVisitor) visitRectangle(r rectangle) {
	fmt.Printf("Rectangle area: %.2f\n", r.width*r.height)
}

func main() {
	shapes := []shape{circle{3}, rectangle{4, 5}}
	var visitor shapeVisitor = areaVisitor{}
	for _, s := range shapes {
		s.accept(visitor)
	}
}

export {};

interface Shape { accept(visitor: ShapeVisitor): void; }
interface ShapeVisitor { visitCircle(circle: Circle): void; visitRectangle(rectangle: Rectangle): void; }
class Circle implements Shape {
  constructor(readonly radius: number) {}
  accept(visitor: ShapeVisitor): void { visitor.visitCircle(this); }
}
class Rectangle implements Shape {
  constructor(readonly width: number, readonly height: number) {}
  accept(visitor: ShapeVisitor): void { visitor.visitRectangle(this); }
}
class AreaVisitor implements ShapeVisitor {
  visitCircle(circle: Circle): void { console.log(`Circle area: ${(Math.PI * circle.radius ** 2).toFixed(2)}`); }
  visitRectangle(rectangle: Rectangle): void { console.log(`Rectangle area: ${(rectangle.width * rectangle.height).toFixed(2)}`); }
}

const shapes: Shape[] = [new Circle(3), new Rectangle(4, 5)];
const visitor = new AreaVisitor();
for (const shape of shapes) shape.accept(visitor);

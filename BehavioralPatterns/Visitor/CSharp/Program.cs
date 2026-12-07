IShape[] shapes = { new Circle(3), new Rectangle(4, 5) };
var visitor = new AreaVisitor();
foreach (var shape in shapes) shape.Accept(visitor);

interface IShape { void Accept(IShapeVisitor visitor); }
interface IShapeVisitor
{
    void VisitCircle(Circle circle);
    void VisitRectangle(Rectangle rectangle);
}
class Circle(double radius) : IShape
{
    public double Radius { get; } = radius;
    public void Accept(IShapeVisitor visitor) => visitor.VisitCircle(this);
}
class Rectangle(double width, double height) : IShape
{
    public double Width { get; } = width;
    public double Height { get; } = height;
    public void Accept(IShapeVisitor visitor) => visitor.VisitRectangle(this);
}
class AreaVisitor : IShapeVisitor
{
    public void VisitCircle(Circle circle) => Console.WriteLine($"Circle area: {Math.PI * circle.Radius * circle.Radius:F2}");
    public void VisitRectangle(Rectangle rectangle) => Console.WriteLine($"Rectangle area: {rectangle.Width * rectangle.Height:F2}");
}

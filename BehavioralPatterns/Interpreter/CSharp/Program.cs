IExpression expression = new Add(new Number(3), new Add(new Number(4), new Number(5)));
Console.WriteLine($"3 + (4 + 5) = {expression.Interpret()}");

interface IExpression { int Interpret(); }
class Number(int value) : IExpression
{
    public int Interpret() => value;
}
class Add(IExpression left, IExpression right) : IExpression
{
    public int Interpret() => left.Interpret() + right.Interpret();
}

new Tea().Prepare();
new Coffee().Prepare();

abstract class Beverage
{
    public void Prepare()
    {
        Console.WriteLine("Boil water");
        Brew();
        Console.WriteLine("Pour into cup");
    }
    protected abstract void Brew();
}
class Tea : Beverage
{
    protected override void Brew() => Console.WriteLine("Steep tea");
}
class Coffee : Beverage
{
    protected override void Brew() => Console.WriteLine("Brew coffee");
}

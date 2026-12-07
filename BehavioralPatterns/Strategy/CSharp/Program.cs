var checkout = new Checkout(new StandardShipping());
Console.WriteLine($"Standard: {checkout.ShippingCost(10)}");
checkout.SetShipping(new ExpressShipping());
Console.WriteLine($"Express: {checkout.ShippingCost(10)}");

interface IShippingStrategy { decimal Cost(decimal weight); }
class StandardShipping : IShippingStrategy
{
    public decimal Cost(decimal weight) => weight * 2;
}
class ExpressShipping : IShippingStrategy
{
    public decimal Cost(decimal weight) => weight * 4;
}
class Checkout(IShippingStrategy shipping)
{
    private IShippingStrategy strategy = shipping;
    public void SetShipping(IShippingStrategy next) => strategy = next;
    public decimal ShippingCost(decimal weight) => strategy.Cost(weight);
}

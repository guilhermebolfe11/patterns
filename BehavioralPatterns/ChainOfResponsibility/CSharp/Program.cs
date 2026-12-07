Handler chain = new SmallExpenseHandler(new ManagerHandler());
foreach (var amount in new[] { 50, 500, 5000 })
    chain.Handle(amount);

abstract class Handler(Handler? next = null)
{
    public void Handle(int amount)
    {
        if (CanHandle(amount)) Approve(amount);
        else if (next is not null) next.Handle(amount);
        else Console.WriteLine($"Expense {amount} requires further approval");
    }

    protected abstract bool CanHandle(int amount);
    protected abstract void Approve(int amount);
}

class SmallExpenseHandler(Handler next) : Handler(next)
{
    protected override bool CanHandle(int amount) => amount <= 100;
    protected override void Approve(int amount) => Console.WriteLine($"Team lead approved {amount}");
}

class ManagerHandler() : Handler
{
    protected override bool CanHandle(int amount) => amount <= 1000;
    protected override void Approve(int amount) => Console.WriteLine($"Manager approved {amount}");
}

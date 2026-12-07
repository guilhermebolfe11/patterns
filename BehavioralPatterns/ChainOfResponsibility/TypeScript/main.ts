export {};

abstract class Handler {
  constructor(private readonly next?: Handler) {}

  handle(amount: number): void {
    if (this.canHandle(amount)) this.approve(amount);
    else if (this.next) this.next.handle(amount);
    else console.log(`Expense ${amount} requires further approval`);
  }

  protected abstract canHandle(amount: number): boolean;
  protected abstract approve(amount: number): void;
}

class SmallExpenseHandler extends Handler {
  protected canHandle(amount: number): boolean { return amount <= 100; }
  protected approve(amount: number): void { console.log(`Team lead approved ${amount}`); }
}

class ManagerHandler extends Handler {
  protected canHandle(amount: number): boolean { return amount <= 1000; }
  protected approve(amount: number): void { console.log(`Manager approved ${amount}`); }
}

const chain = new SmallExpenseHandler(new ManagerHandler());
for (const amount of [50, 500, 5000]) chain.handle(amount);

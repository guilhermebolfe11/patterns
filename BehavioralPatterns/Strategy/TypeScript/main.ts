export {};

interface ShippingStrategy { cost(weight: number): number; }
class StandardShipping implements ShippingStrategy {
  cost(weight: number): number { return weight * 2; }
}
class ExpressShipping implements ShippingStrategy {
  cost(weight: number): number { return weight * 4; }
}
class Checkout {
  constructor(private strategy: ShippingStrategy) {}
  setShipping(strategy: ShippingStrategy): void { this.strategy = strategy; }
  shippingCost(weight: number): number { return this.strategy.cost(weight); }
}

const checkout = new Checkout(new StandardShipping());
console.log(`Standard: ${checkout.shippingCost(10)}`);
checkout.setShipping(new ExpressShipping());
console.log(`Express: ${checkout.shippingCost(10)}`);

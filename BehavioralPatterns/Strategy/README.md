# Strategy Pattern

Strategy defines interchangeable algorithms and lets a context delegate to the selected algorithm.

---

## Intent
- Encapsulate a family of algorithms.
- Select or replace an algorithm independently of its client.

## Problem
Checkout must calculate shipping using different rates without hard-coding every option in its calculation.

## Solution
Checkout delegates the calculation to a shipping strategy. The example switches from standard to express shipping at runtime.

## Structure
- **ShippingStrategy:** Declares the cost calculation.
- **StandardShipping and ExpressShipping:** Implement alternative calculations.
- **Checkout (Context):** Holds and calls the selected strategy.

```mermaid
classDiagram
    Checkout --> ShippingStrategy
    ShippingStrategy <|.. StandardShipping
    ShippingStrategy <|.. ExpressShipping
```

## Pros
- Algorithms can vary independently of the context.
- Strategies can be exchanged at runtime.

## Cons
- Clients must choose an appropriate strategy.
- Simple algorithms can gain unnecessary indirection.

## Applicability
Use when an operation has several interchangeable implementations or variants.

## References
- [Refactoring Guru: Strategy](https://refactoring.guru/design-patterns/strategy)

---

* See the `CSharp/`, `TypeScript/`, and `Go/` folders for executable examples.

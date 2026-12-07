# Template Method Pattern

Template Method defines the fixed sequence of an algorithm while allowing individual steps to vary.

---

## Intent
- Reuse an algorithm's overall structure.
- Let variants customize selected steps without duplicating the sequence.

## Problem
Tea and coffee are prepared using the same sequence, but require different brewing steps.

## Solution
The preparation algorithm boils water, delegates brewing, and pours the drink. C# and TypeScript use inheritance; Go expresses the same fixed sequence with a function and a composed interface.

## Structure
- **Beverage:** Provides the variable brewing step.
- **Prepare (Template Method):** Defines the fixed sequence.
- **Tea and Coffee:** Supply the brewing step.

```mermaid
classDiagram
    Beverage <|-- Tea
    Beverage <|-- Coffee
    Beverage : +prepare()
    Beverage : +brew()
```

## Pros
- Avoids duplicating the shared algorithm.
- Makes customization points explicit.

## Cons
- The fixed sequence limits flexibility.
- Changes to the template affect all variants.

## Applicability
Use when several algorithms share a sequence but differ in selected steps.

## References
- [Refactoring Guru: Template Method](https://refactoring.guru/design-patterns/template-method)

---

* See the `CSharp/`, `TypeScript/`, and `Go/` folders for executable examples.

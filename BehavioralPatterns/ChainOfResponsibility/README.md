# Chain of Responsibility Pattern

Chain of Responsibility passes a request along a sequence of handlers until one handles it or the chain ends.

---

## Intent
- Decouple the sender of a request from its receiver.
- Allow handlers to be combined and ordered dynamically.

## Problem
An expense may need approval from different people depending on its amount. The requester should not have to choose the approver.

## Solution
Each handler either approves the expense or forwards it to the next handler. If none can approve it, the chain reports that further approval is required.

## Structure
- **Handler:** Defines the handling and forwarding behavior.
- **Team lead and manager (Concrete Handlers):** Approve expenses within their respective limits.
- **Client:** Builds the chain and submits expenses.

```mermaid
classDiagram
    Handler <|-- SmallExpenseHandler
    Handler <|-- ManagerHandler
    Handler o-- Handler : next
```

## Pros
- Sender and receiver are loosely coupled.
- Handlers can be reordered or extended independently.

## Cons
- A request may reach the end without being handled.
- Long chains can be harder to trace.

## Applicability
Use when several objects may handle a request and the appropriate handler is determined at runtime.

## References
- [Refactoring Guru: Chain of Responsibility](https://refactoring.guru/design-patterns/chain-of-responsibility)

---

* See the `CSharp/`, `TypeScript/`, and `Go/` folders for executable examples.

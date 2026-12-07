# Mediator Pattern

Mediator centralizes communication between objects so they do not have to refer to one another directly.

---

## Intent
- Reduce direct dependencies among collaborating objects.
- Move coordination into a mediator.

## Problem
Chat users need to exchange messages without each user maintaining a list of all other users.

## Solution
Users send messages through a chat room. The room knows its participants and delivers each message to everyone except its sender.

## Structure
- **ChatMediator:** Declares the communication operation.
- **ChatRoom (Concrete Mediator):** Coordinates delivery.
- **User (Colleague):** Sends and receives messages through the mediator.

```mermaid
classDiagram
    ChatMediator <|.. ChatRoom
    User --> ChatMediator
    ChatRoom o-- User
```

## Pros
- Reduces coupling between colleagues.
- Centralizes communication rules.

## Cons
- The mediator can become complex as interactions grow.

## Applicability
Use when a group of objects communicates in ways that create many direct dependencies.

## References
- [Refactoring Guru: Mediator](https://refactoring.guru/design-patterns/mediator)

---

* See the `CSharp/`, `TypeScript/`, and `Go/` folders for executable examples.

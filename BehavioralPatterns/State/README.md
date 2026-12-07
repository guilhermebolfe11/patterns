# State Pattern

State lets an object change its behavior when its internal state changes by delegating to state objects.

---

## Intent
- Encapsulate state-dependent behavior.
- Make transitions explicit without spreading conditionals through the context.

## Problem
A player's play button should start playback when stopped and pause it when already playing.

## Solution
The player delegates button presses to its current state. Each state performs the appropriate action and selects the next state.

## Structure
- **Player (Context):** Holds and delegates to the current state.
- **PlayerState:** Declares behavior for a button press.
- **Stopped and Playing (Concrete States):** Implement behavior and transitions.

```mermaid
classDiagram
    Player --> PlayerState
    PlayerState <|.. Stopped
    PlayerState <|.. Playing
```

## Pros
- Keeps state-specific behavior together.
- Makes transitions visible and extensible.

## Cons
- Adds objects and indirection for simple state machines.

## Applicability
Use when behavior depends heavily on state and transitions are becoming difficult to manage.

## References
- [Refactoring Guru: State](https://refactoring.guru/design-patterns/state)

---

* See the `CSharp/`, `TypeScript/`, and `Go/` folders for executable examples.

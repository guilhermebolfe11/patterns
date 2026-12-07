# Memento Pattern

Memento captures an object's state so it can be restored later without the caretaker manipulating that state.

---

## Intent
- Save and restore an object's previous state.
- Keep snapshot management separate from the object being restored.

## Problem
A text editor needs to undo changes without making the history responsible for editing its contents.

## Solution
The editor creates a snapshot of its text and can restore it later. The history stores snapshots and returns the most recent one.

## Structure
- **Editor (Originator):** Creates and restores snapshots.
- **Snapshot (Memento):** Holds the saved text.
- **History (Caretaker):** Stores snapshots without modifying them.

```mermaid
classDiagram
    Editor --> Snapshot : creates and restores
    History o-- Snapshot : stores
```

## Pros
- Separates history management from the originator.
- Supports restoring earlier states.

## Cons
- Many large snapshots can consume significant memory.
- Mutable state must be copied carefully.

## Applicability
Use when an object needs checkpoints or undo without exposing restoration logic to its clients.

## References
- [Refactoring Guru: Memento](https://refactoring.guru/design-patterns/memento)

---

* See the `CSharp/`, `TypeScript/`, and `Go/` folders for executable examples.

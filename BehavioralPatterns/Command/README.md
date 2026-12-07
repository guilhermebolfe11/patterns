# Command Pattern

Command encapsulates a request as an object, separating the sender from the receiver that performs the work.

---

## Intent
- Represent operations as interchangeable objects.
- Support operations such as undo, queuing, or logging.

## Problem
A remote control needs to trigger a light without knowing the details of how the light works, and should be able to undo its last action.

## Solution
The remote invokes a command that holds a light receiver. The command turns the light on and can undo that action by turning it off.

## Structure
- **Command:** Declares execute and undo operations.
- **SwitchOnCommand:** Delegates to the light.
- **Light (Receiver):** Performs the actual work.
- **Remote (Invoker):** Executes and remembers the last command.

```mermaid
classDiagram
    Command <|.. SwitchOnCommand
    Remote --> Command
    SwitchOnCommand --> Light
```

## Pros
- Separates the invoker from the receiver.
- Commands can be stored, queued, and undone.

## Cons
- Adds a class or object for each operation.
- Undo may require storing additional state.

## Applicability
Use when requests need to be parameterized, deferred, or reversed.

## References
- [Refactoring Guru: Command](https://refactoring.guru/design-patterns/command)

---

* See the `CSharp/`, `TypeScript/`, and `Go/` folders for executable examples.

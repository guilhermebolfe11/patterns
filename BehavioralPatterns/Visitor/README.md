# Visitor Pattern

Visitor separates operations from the elements they operate on using double dispatch.

---

## Intent
- Add operations over a set of element types without changing those types.
- Group related operations in a visitor.

## Problem
An application needs to calculate areas for several shapes without putting every future operation in the shape classes.

## Solution
Each shape accepts a visitor and dispatches to its corresponding visit method. The area visitor calculates an area using the concrete shape's dimensions.

## Structure
- **Shape:** Declares the accept operation.
- **Circle and Rectangle:** Dispatch to their corresponding visitor methods.
- **ShapeVisitor:** Declares an operation for each shape type.
- **AreaVisitor:** Implements area calculations.

```mermaid
classDiagram
    Shape <|.. Circle
    Shape <|.. Rectangle
    Shape --> ShapeVisitor : accept
    ShapeVisitor <|.. AreaVisitor
```

## Pros
- New operations can be added without modifying element classes.
- Related behavior is collected in one visitor.

## Cons
- Adding an element type requires updating all visitors.
- Visitors may need access to element details.

## Applicability
Use when a stable set of element types needs multiple operations that change independently.

## References
- [Refactoring Guru: Visitor](https://refactoring.guru/design-patterns/visitor)

---

* See the `CSharp/`, `TypeScript/`, and `Go/` folders for executable examples.

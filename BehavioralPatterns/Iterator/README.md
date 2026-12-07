# Iterator Pattern

Iterator provides sequential access to a collection without exposing its internal representation.

---

## Intent
- Separate traversal from the collection.
- Allow independent traversals of the same collection.

## Problem
Clients need to visit the songs in a playlist without depending on how the playlist stores them.

## Solution
The playlist provides an iterator. C# and TypeScript use their built-in iteration protocols; Go exposes a small iterator with a `next` method.

## Structure
- **Playlist (Aggregate):** Stores songs and creates a traversal.
- **Iterator:** Tracks the current position and returns each song.
- **Client:** Consumes songs without accessing the underlying collection.

```mermaid
classDiagram
    Playlist --> Iterator : creates
    Iterator --> Playlist : traverses
```

## Pros
- Hides collection representation.
- Multiple iterations can proceed independently.

## Cons
- Adds indirection for simple collections.
- Mutation during traversal may require additional rules.

## Applicability
Use when clients need a consistent way to traverse collections without coupling to their storage.

## References
- [Refactoring Guru: Iterator](https://refactoring.guru/design-patterns/iterator)

---

* See the `CSharp/`, `TypeScript/`, and `Go/` folders for executable examples.

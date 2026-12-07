# Observer Pattern

Observer defines a subscription relationship so dependents are notified when a subject changes.

---

## Intent
- Keep observers informed without coupling the subject to concrete observers.
- Allow observers to subscribe and unsubscribe dynamically.

## Problem
Several displays need the latest temperature, but the weather station should not know how each display presents it.

## Solution
Displays subscribe to the station. When the station receives a temperature, it notifies its current observers; unsubscribed displays stop receiving updates.

## Structure
- **WeatherStation (Subject):** Maintains observers and publishes updates.
- **Observer:** Declares the update operation.
- **Display (Concrete Observer):** Displays received temperatures.

```mermaid
classDiagram
    WeatherStation o-- Observer
    Observer <|.. Display
```

## Pros
- Subjects and observers are loosely coupled.
- Subscriptions can change at runtime.

## Cons
- Notification order and side effects can be difficult to manage.
- Forgotten subscriptions may retain observers.

## Applicability
Use when a change to one object must be communicated to an unknown or changing set of dependents.

## References
- [Refactoring Guru: Observer](https://refactoring.guru/design-patterns/observer)

---

* See the `CSharp/`, `TypeScript/`, and `Go/` folders for executable examples.

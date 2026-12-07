# Design Patterns Repository

This repository contains a collection of design patterns implemented in various programming languages. The goal is to provide clear, practical examples and explanations for each pattern, making it easier to understand and apply them in real-world projects.

## What are Design Patterns?
Design patterns are proven solutions to common problems in software design. They represent best practices used by experienced developers to solve recurring design challenges.

## Categories of Patterns
- **Creational Patterns**: Deal with object creation mechanisms.
  - [Factory Method](./CreationalPatterns/FactoryMethod/README.md)
  - [Abstract Factory](./CreationalPatterns/AbstractFactory/README.md)
  - [Builder](./CreationalPatterns/Builder/README.md)
  - [Prototype](./CreationalPatterns/Prototype/README.md)
  - [Singleton](./CreationalPatterns/Singleton/README.md)
- **Structural Patterns**: Focus on the composition of classes and objects.
  - [Adapter](./StructuralPatterns/Adapter/README.md)
  - [Bridge](./StructuralPatterns/Bridge/README.md)
  - [Composite](./StructuralPatterns/Composite/README.md)
  - [Decorator](./StructuralPatterns/Decorator/README.md)
  - [Facade](./StructuralPatterns/Facade/README.md)
- **Behavioral Patterns**: Concerned with object interaction and responsibility.
  - [Chain of Responsibility](./BehavioralPatterns/ChainOfResponsibility/README.md)
  - [Command](./BehavioralPatterns/Command/README.md)
  - [Interpreter](./BehavioralPatterns/Interpreter/README.md)
  - [Iterator](./BehavioralPatterns/Iterator/README.md)
  - [Mediator](./BehavioralPatterns/Mediator/README.md)
  - [Memento](./BehavioralPatterns/Memento/README.md)
  - [Observer](./BehavioralPatterns/Observer/README.md)
  - [State](./BehavioralPatterns/State/README.md)
  - [Strategy](./BehavioralPatterns/Strategy/README.md)
  - [Template Method](./BehavioralPatterns/TemplateMethod/README.md)
  - [Visitor](./BehavioralPatterns/Visitor/README.md)

## Structure of the Repository
Each pattern will have:
- A brief description
- UML diagram (if applicable)
- Example implementation
- Usage example
- Pros and cons

## How to Use
1. Browse the folders for the pattern you are interested in.
2. Read the description and study the example code.
3. Run or adapt the code for your own projects.

## Validate the Examples

The GitHub Actions workflow builds and runs every C# and Go example, and type-checks and runs every TypeScript example. To validate TypeScript locally, run `npm ci`, then `npm run typecheck` and `npm run examples`. C# projects target .NET 9, and Go examples are independent modules.

## Contribution
Contributions are welcome! Feel free to submit pull requests with new patterns, improvements, or examples in different languages.

## License
This project is licensed under the MIT License.

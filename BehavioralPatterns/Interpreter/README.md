# Interpreter Pattern

Interpreter represents expressions in a small language as objects that evaluate themselves.

---

## Intent
- Model a grammar as a hierarchy of expressions.
- Evaluate expressions by composing and interpreting those objects.

## Problem
A simple arithmetic language needs to evaluate nested additions without embedding all evaluation logic in the client.

## Solution
Number expressions return their values; addition expressions interpret their two child expressions and add the results. The example constructs an expression tree directly rather than parsing text.

## Structure
- **Expression:** Declares the interpretation operation.
- **Number (Terminal Expression):** Holds a literal value.
- **Add (Nonterminal Expression):** Combines two expressions.

```mermaid
classDiagram
    Expression <|.. Number
    Expression <|.. Add
    Add o-- Expression : operands
```

## Pros
- Grammar rules can be composed and extended.
- Evaluation follows the structure of the expression tree.

## Cons
- Large grammars create many expression classes.
- Complex languages usually benefit from dedicated parsing tools.

## Applicability
Use for a small, stable grammar whose expressions can be represented as a tree.

## References
- [Interpreter pattern](https://en.wikipedia.org/wiki/Interpreter_pattern)

---

* See the `CSharp/`, `TypeScript/`, and `Go/` folders for executable examples.

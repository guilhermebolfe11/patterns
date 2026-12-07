export {};

interface Expression { interpret(): number; }
class NumberExpression implements Expression {
  constructor(private readonly value: number) {}
  interpret(): number { return this.value; }
}
class Add implements Expression {
  constructor(private readonly left: Expression, private readonly right: Expression) {}
  interpret(): number { return this.left.interpret() + this.right.interpret(); }
}

const expression = new Add(new NumberExpression(3), new Add(new NumberExpression(4), new NumberExpression(5)));
console.log(`3 + (4 + 5) = ${expression.interpret()}`);

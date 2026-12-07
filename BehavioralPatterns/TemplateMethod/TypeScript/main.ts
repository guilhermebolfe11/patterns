export {};

abstract class Beverage {
  prepare(): void {
    console.log('Boil water');
    this.brew();
    console.log('Pour into cup');
  }
  protected abstract brew(): void;
}
class Tea extends Beverage {
  protected brew(): void { console.log('Steep tea'); }
}
class Coffee extends Beverage {
  protected brew(): void { console.log('Brew coffee'); }
}

new Tea().prepare();
new Coffee().prepare();

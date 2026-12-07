export {};

interface Observer { update(temperature: number): void; }
class WeatherStation {
  private readonly observers = new Set<Observer>();
  subscribe(observer: Observer): void { this.observers.add(observer); }
  unsubscribe(observer: Observer): void { this.observers.delete(observer); }
  setTemperature(temperature: number): void {
    for (const observer of [...this.observers]) observer.update(temperature);
  }
}
class Display implements Observer {
  constructor(private readonly name: string) {}
  update(temperature: number): void { console.log(`${this.name}: ${temperature}°C`); }
}

const station = new WeatherStation();
const phone = new Display('Phone');
station.subscribe(phone);
station.subscribe(new Display('Screen'));
station.setTemperature(22);
station.unsubscribe(phone);
station.setTemperature(23);

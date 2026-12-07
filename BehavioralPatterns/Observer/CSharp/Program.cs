var station = new WeatherStation();
var phone = new Display("Phone");
var screen = new Display("Screen");
station.Subscribe(phone);
station.Subscribe(screen);
station.SetTemperature(22);
station.Unsubscribe(phone);
station.SetTemperature(23);

interface IObserver { void Update(int temperature); }
class WeatherStation
{
    private readonly List<IObserver> observers = new();
    public void Subscribe(IObserver observer) => observers.Add(observer);
    public void Unsubscribe(IObserver observer) => observers.Remove(observer);
    public void SetTemperature(int temperature)
    {
        foreach (var observer in observers.ToArray()) observer.Update(temperature);
    }
}
class Display(string name) : IObserver
{
    public void Update(int temperature) => Console.WriteLine($"{name}: {temperature}°C");
}

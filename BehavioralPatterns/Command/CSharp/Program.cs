var light = new Light();
var remote = new Remote();
remote.Run(new SwitchOnCommand(light));
remote.Undo();

interface ICommand
{
    void Execute();
    void Undo();
}

class Light
{
    public void On() => Console.WriteLine("Light on");
    public void Off() => Console.WriteLine("Light off");
}

class SwitchOnCommand(Light light) : ICommand
{
    public void Execute() => light.On();
    public void Undo() => light.Off();
}

class Remote
{
    private ICommand? last;
    public void Run(ICommand command) { command.Execute(); last = command; }
    public void Undo() { last?.Undo(); last = null; }
}

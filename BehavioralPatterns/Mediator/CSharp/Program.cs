var room = new ChatRoom();
var alice = new User("Alice", room);
var bob = new User("Bob", room);
room.Join(alice);
room.Join(bob);
alice.Send("Hello!");

interface IChatMediator { void Send(User sender, string message); }
class ChatRoom : IChatMediator
{
    private readonly List<User> users = new();
    public void Join(User user) => users.Add(user);
    public void Send(User sender, string message)
    {
        foreach (var user in users)
            if (user != sender) user.Receive(sender.Name, message);
    }
}
class User(string name, IChatMediator mediator)
{
    public string Name { get; } = name;
    public void Send(string message) => mediator.Send(this, message);
    public void Receive(string sender, string message) => Console.WriteLine($"{Name} received from {sender}: {message}");
}

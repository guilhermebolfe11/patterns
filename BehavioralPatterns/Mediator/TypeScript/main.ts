export {};

interface ChatMediator { send(sender: User, message: string): void; }
class ChatRoom implements ChatMediator {
  private readonly users: User[] = [];
  join(user: User): void { this.users.push(user); }
  send(sender: User, message: string): void {
    for (const user of this.users) if (user !== sender) user.receive(sender.name, message);
  }
}
class User {
  constructor(readonly name: string, private readonly mediator: ChatMediator) {}
  send(message: string): void { this.mediator.send(this, message); }
  receive(sender: string, message: string): void {
    console.log(`${this.name} received from ${sender}: ${message}`);
  }
}

const room = new ChatRoom();
const alice = new User('Alice', room);
const bob = new User('Bob', room);
room.join(alice);
room.join(bob);
alice.send('Hello!');

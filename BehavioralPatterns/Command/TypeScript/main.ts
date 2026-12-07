export {};

interface Command { execute(): void; undo(): void; }

class Light {
  on(): void { console.log('Light on'); }
  off(): void { console.log('Light off'); }
}

class SwitchOnCommand implements Command {
  constructor(private readonly light: Light) {}
  execute(): void { this.light.on(); }
  undo(): void { this.light.off(); }
}

class Remote {
  private last?: Command;
  run(command: Command): void { command.execute(); this.last = command; }
  undo(): void { this.last?.undo(); this.last = undefined; }
}

const remote = new Remote();
remote.run(new SwitchOnCommand(new Light()));
remote.undo();

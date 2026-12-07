export {};

class Snapshot {
  constructor(readonly text: string) {}
}
class Editor {
  private text = '';
  write(text: string): void { this.text = text; }
  read(): string { return this.text; }
  save(): Snapshot { return new Snapshot(this.text); }
  restore(snapshot: Snapshot): void { this.text = snapshot.text; }
}
class History {
  private readonly snapshots: Snapshot[] = [];
  save(snapshot: Snapshot): void { this.snapshots.push(snapshot); }
  pop(): Snapshot {
    const snapshot = this.snapshots.pop();
    if (!snapshot) throw new Error('No snapshot available');
    return snapshot;
  }
}

const editor = new Editor();
const history = new History();
editor.write('First draft');
history.save(editor.save());
editor.write('Changed draft');
console.log(editor.read());
editor.restore(history.pop());
console.log(editor.read());

var editor = new Editor();
var history = new History();
editor.Write("First draft");
history.Save(editor.Save());
editor.Write("Changed draft");
Console.WriteLine(editor.Text);
editor.Restore(history.Pop());
Console.WriteLine(editor.Text);

class Editor
{
    public string Text { get; private set; } = "";
    public void Write(string text) => Text = text;
    public Snapshot Save() => new(Text);
    public void Restore(Snapshot snapshot) => Text = snapshot.Text;
}
record Snapshot(string Text);
class History
{
    private readonly Stack<Snapshot> snapshots = new();
    public void Save(Snapshot snapshot) => snapshots.Push(snapshot);
    public Snapshot Pop() => snapshots.Pop();
}

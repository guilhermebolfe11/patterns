var player = new Player();
player.PressPlay();
player.PressPlay();
player.PressPlay();

interface IPlayerState { void PressPlay(Player player); }
class Player
{
    private IPlayerState state = new Stopped();
    public void SetState(IPlayerState next) => state = next;
    public void PressPlay() => state.PressPlay(this);
}
class Stopped : IPlayerState
{
    public void PressPlay(Player player) { Console.WriteLine("Playing"); player.SetState(new Playing()); }
}
class Playing : IPlayerState
{
    public void PressPlay(Player player) { Console.WriteLine("Paused"); player.SetState(new Stopped()); }
}

export {};

interface PlayerState { pressPlay(player: Player): void; }
class Player {
  private state: PlayerState = new Stopped();
  setState(state: PlayerState): void { this.state = state; }
  pressPlay(): void { this.state.pressPlay(this); }
}
class Stopped implements PlayerState {
  pressPlay(player: Player): void { console.log('Playing'); player.setState(new Playing()); }
}
class Playing implements PlayerState {
  pressPlay(player: Player): void { console.log('Paused'); player.setState(new Stopped()); }
}

const player = new Player();
player.pressPlay();
player.pressPlay();
player.pressPlay();

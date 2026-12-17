using Godot;
public partial class Main : Node2D
{
    private GameState _state=GameState.Playing;
    public Player Hero { get; private set; }
    public override void _Ready()
    {
        Hero=GetNode<Player>("Player");
        GD.Print("DAY02 READY: walls, spikes, guards, patrols, crate, pickups, HUD");
        Screens.Capture(this,"day02-game");
    }
    public void SetState(GameState next)
    {
        if(_state==next) return;
        _state=next;
        switch(next)
        {
            case GameState.Menu: GetTree().ChangeSceneToFile("res://scenes/MainMenu.tscn"); break;
            case GameState.Playing: break;
            case GameState.GameOver: GetTree().ChangeSceneToFile("res://scenes/GameOver.tscn"); break;
        }
    }
}

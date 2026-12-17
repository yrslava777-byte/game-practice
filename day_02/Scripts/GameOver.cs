using Godot;
public partial class GameOver : Control
{
    public override void _Ready()
    {
        GetNode<Button>("VBoxContainer/RetryButton").Pressed+=()=>GetTree().ChangeSceneToFile("res://Scenes/Main.tscn");
        GetNode<Button>("VBoxContainer/MainMenuButton").Pressed+=()=>GetTree().ChangeSceneToFile("res://Scenes/MainMenu.tscn");
        GetNode<Button>("VBoxContainer/RetryButton").GrabFocus();
        Screens.Capture(this,"day02-gameover");
    }
}

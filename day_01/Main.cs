using Godot;
public partial class Main : Node2D
{
    public override async void _Ready()
    {
        GetNode<Player>("Player").Start(new Vector2(240,360));
        if(System.Array.Exists(OS.GetCmdlineUserArgs(), x=>x=="--verify"))
            GetTree().Root.CallDeferred(Node.MethodName.AddChild,new PracticeChecks { Name="PracticeChecks" });
        GD.Print("DAY01 READY: Area2D player; arrow keys; walk/up; Speed=400; 480x720");
        if(DisplayServer.GetName()!="headless" && OS.HasFeature("editor"))
        {
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            GetViewport().GetTexture().GetImage().SavePng(ProjectSettings.GlobalizePath("res://evidence/day01-game.png"));
        }
    }
}

using Godot;
using System;
using System.Threading.Tasks;
public partial class PracticeChecks : Node
{
    private void Check(bool ok,string name) { if(!ok) throw new Exception(name);GD.Print("CHECK PASS: "+name); }
    private async Task Frames(int n) { for(int i=0;i<n;i++) await ToSignal(GetTree(),SceneTree.SignalName.PhysicsFrame); }
    public override async void _Ready()
    {
        try
        {
            await Frames(3);
            var player=GetTree().CurrentScene.GetNode<Player>("Player");
            Check(player.Visible,"Start shows the Area2D player");
            Check(player.Speed==400 && GetViewport().GetVisibleRect().Size==new Vector2(480,720),"Speed=400 and viewport=480x720");
            Vector2 start=player.Position;
            Input.ActionPress("move_right");await Frames(15);Input.ActionRelease("move_right");
            Check(player.Position.X>start.X+50,"move_right changes player position");
            Check(player.GetNode<AnimatedSprite2D>("AnimatedSprite2D").Animation=="walk","horizontal movement selects walk");
            Input.ActionPress("move_up");await Frames(5);Input.ActionRelease("move_up");
            Check(player.GetNode<AnimatedSprite2D>("AnimatedSprite2D").Animation=="up","vertical movement selects up");
            Input.ActionPress("move_right");Input.ActionPress("move_down");
            Check(Mathf.Abs(Input.GetVector("move_left","move_right","move_up","move_down").Length()-1)<0.001f,"diagonal vector is normalized");
            Input.ActionRelease("move_down");await Frames(60);Input.ActionRelease("move_right");
            Check(player.Position.X<=480,"Clamp keeps player inside the viewport");
            await Frames(3);
            Check(!player.GetNode<AnimatedSprite2D>("AnimatedSprite2D").IsPlaying(),"animation stops after key release");
            foreach(string name in new[]{"move_left","move_right","move_up","move_down"})
                Check(InputMap.ActionGetEvents(name).Count==1,name+" contains only an arrow binding");
            bool hit=false;player.Hit+=()=>hit=true;
            var body=new StaticBody2D { Position=player.Position };
            body.AddChild(new CollisionShape2D { Shape=new CircleShape2D { Radius=10 } });GetTree().CurrentScene.AddChild(body);
            await Frames(5);Check(hit && !player.Visible,"body_entered emits Hit and hides the player");
            Check(player.GetNode<CollisionShape2D>("CollisionShape2D").Disabled,"collision shape is disabled safely");
            player.Start(new Vector2(240,360));await Frames(2);Check(player.Visible,"Start restarts the player");
            GD.Print("ALL DAY01 CHECKS PASSED");GetTree().Quit();
        }
        catch(Exception e) { GD.PushError("CHECK FAILED: "+e);GetTree().Quit(1); }
    }
}

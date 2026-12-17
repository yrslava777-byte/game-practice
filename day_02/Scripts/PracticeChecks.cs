using Godot;
using System;
using System.Threading.Tasks;
public partial class PracticeChecks : Node
{
    private void Check(bool ok,string message)
    {
        if(!ok) throw new Exception("CHECK FAILED: "+message);
        GD.Print("CHECK PASS: "+message);
    }
    private async Task Frames(int n=5)
    {
        for(int i=0;i<n;i++) await ToSignal(GetTree(),SceneTree.SignalName.PhysicsFrame);
    }
    public override async void _Ready()
    {
        try
        {
            await Frames(12);
            var menu=GetTree().CurrentScene;
            Check(menu is MainMenu,"project starts from MainMenu");
            menu.GetNode<Button>("VBoxContainer/StartGame").EmitSignal(Button.SignalName.Pressed);
            await Frames(12);
            var main=GetTree().CurrentScene as Main;Check(main!=null,"Start Game opens Main");
            Check(!main.HasNode("Acid") && !main.HasNode("UI/CanvasLayer/Pause"),"only main tasks: no acid or pause controls");
            var pool=main.GetNode<BulletPool>("BulletPool");
            Check(pool.Available==20,"Object Pool preallocates 20 bullets");
            var bullet=pool.Get(new Vector2(170,200),Vector2.Right);pool.Return(bullet);
            Check(pool.Available==20 && bullet.Velocity==Vector2.Zero && !bullet.Visible,"Object Pool resets and reuses a bullet");
            var hero=main.Hero;
            Check(!hero.HasNode("InvulnerabilityTimer"),"no homework invulnerability timer");
            var start=hero.Position;
            Input.ActionPress("move_right");await Frames(15);Input.ActionRelease("move_right");
            Check(hero.Position.X>start.X+20,"input moves the character");
            Input.ActionPress("move_right");Input.ActionPress("move_down");await Frames(3);
            Check(Mathf.Abs(hero.Velocity.Length()-hero.Speed)<1,"diagonal speed stays normalized");
            Input.ActionRelease("move_right");Input.ActionRelease("move_down");
            hero.Position=new Vector2(575,240);await Frames();
            Input.ActionPress("move_right");await Frames(35);Input.ActionRelease("move_right");
            Check(hero.Position.X<640,"wall tiles block movement");
            hero.Position=new Vector2(365,340);await Frames(10);Check(hero.Shield==10,"shield pickup works");
            hero.Position=new Vector2(420,490);await Frames(10);Check(hero.Health==90 && hero.Shield==0,"spikes deal 20 damage and consume shield first");
            hero.TakeDamage(20);Check(hero.Health==70,"damage is not blocked by removed homework invulnerability");
            hero.Position=new Vector2(250,230);await Frames(10);Check(hero.Coins==1 && hero.Score==10,"coin pickup increments coins and score");
            var hud=main.GetNode<Hud>("UI");
            Check(hud.GetNode<Label>("CanvasLayer/Items/Labels/coin").Text=="Coins 1","StatsChanged updates HUD");
            Check(!hud.HasNode("CanvasLayer/SpeedTimer"),"no homework boost countdown in HUD");
            Screens.Capture(main,"day02-coin");await Frames(12);
            hero.Position=new Vector2(280,340);await Frames(10);Check(hero.Health==90,"health pickup heals 20");
            hero.Heal(100);Check(hero.Health==100,"healing caps at MaxHealth");
            hero.Position=new Vector2(250,430);await Frames(10);Check(hero.Speed==350,"main-task speed item works");
            hero.Position=new Vector2(170,250);
            await ToSignal(GetTree().CreateTimer(5.2),SceneTreeTimer.SignalName.Timeout);
            Check(hero.Speed==300,"BoostSpeed(5) from main-task switch expires");
            var path=main.GetNode<PathFollow2D>("EnemyPath/EnemyPatrol");float progress=path.Progress;await Frames(10);
            Check(path.Progress!=progress && !path.Loop && !path.Rotates,"patrol moves back and forth without sprite rotation");
            Check(!path.HasNode("PatrolBody/AttackZone"),"patrol has no homework attack zone");
            foreach (var guardName in new[] { "Cyclops", "Cyclops2" })
            {
                var guard = main.GetNode<Node2D>(guardName);
                hero.Position = guard.Position + new Vector2(0, -90);
                await Frames();
                int healthBefore = hero.Health;
                Input.ActionPress("move_down");
                await Frames(21);
                Input.ActionRelease("move_down");
                Check(hero.Health == healthBefore - 10, guardName + " deals 10 on approach with movement input");
            }
            hero.Position=new Vector2(170,250);await Frames();
            hero.TakeDamage(200);await Frames(20);
            Check(GetTree().CurrentScene is GameOver,"death opens GameOver");
            Check(GetTree().CurrentScene.GetNode<Label>("VBoxContainer/Result").Text=="Вы проиграли!","GameOver contains only main-task message");
            GetTree().CurrentScene.GetNode<Button>("VBoxContainer/RetryButton").EmitSignal(Button.SignalName.Pressed);await Frames(12);
            Check(GetTree().CurrentScene is Main restarted && restarted.Hero.Health==100 && restarted.Hero.Score==0,"Retry creates a clean new game");
            ((Main)GetTree().CurrentScene).SetState(GameState.Menu);await Frames(12);
            Check(GetTree().CurrentScene is MainMenu,"return to MainMenu works");
            GD.Print("ALL MAIN-TASK CHECKS PASSED");GetTree().Quit();
        }
        catch(Exception e) { GD.PushError(e.ToString());GetTree().Quit(1); }
    }
}

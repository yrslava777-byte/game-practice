using Godot;
public partial class Player : CharacterBody2D
{
    [Export] public float Speed { get; set; } = 300f;
    [Export] public int MaxHealth { get; set; } = 100;
    [Signal] public delegate void StatsChangedEventHandler();
    [Signal] public delegate void HitEventHandler();
    private int _health;
    private int _attackDamage;
    private bool _dead;
    private Timer _speedTimer;
    private AnimatedSprite2D _anim;
    public int Health => _health;
    public int Shield { get; private set; }
    public int Score { get; private set; }
    public int Coins { get; private set; }
    public override void _Ready()
    {
        AddToGroup("player", true);
        _health = MaxHealth;
        _anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _speedTimer = GetNodeOrNull<Timer>("SpeedTimer");
        if(_speedTimer==null) { _speedTimer=new Timer { Name="SpeedTimer",WaitTime=5,OneShot=true };AddChild(_speedTimer); }
        _speedTimer.Timeout += () => { Speed=300f; UpdateStats(); };
    }
    public override void _PhysicsProcess(double delta)
    {
        if (_dead) return;
        Vector2 direction=Vector2.Zero;
        if(Input.IsActionPressed("move_left") || Input.IsActionPressed("ui_left")) direction.X-=1;
        if(Input.IsActionPressed("move_right") || Input.IsActionPressed("ui_right")) direction.X+=1;
        if(Input.IsActionPressed("move_up") || Input.IsActionPressed("ui_up")) direction.Y-=1;
        if(Input.IsActionPressed("move_down") || Input.IsActionPressed("ui_down")) direction.Y+=1;
        direction=direction.Normalized();
        Velocity=direction*Speed;
        MoveAndSlide();
        if(direction==Vector2.Zero) _anim.Stop();
        else if(direction.X!=0) { _anim.Play("walk"); _anim.FlipH=direction.X<0; _anim.FlipV=false; }
        else { _anim.Play("up"); _anim.FlipH=false; _anim.FlipV=direction.Y>0; }
    }
    public void TakeDamage(int amount)
    {
        if(_dead || amount<=0) return;
        int absorbed=Mathf.Min(Shield,amount);
        Shield-=absorbed; _health=Mathf.Max(0,_health-(amount-absorbed));
        GD.Print($"Health={Health}; Shield={Shield}");
        UpdateStats(); EmitSignal(SignalName.Hit);
        if(_health==0) Die();
    }
    private void Die()
    {
        if(_dead) return; _dead=true;
        GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile,"res://scenes/GameOver.tscn");
    }
    public void AddScore(int amount) { Score+=amount; Coins++; UpdateStats(); }
    public void Heal(int amount) { _health=Mathf.Min(MaxHealth,_health+amount); UpdateStats(); }
    public void AddShield(int amount) { Shield+=amount; UpdateStats(); }
    public void AddPower(int amount) { _attackDamage+=amount; UpdateStats(); }
    public void BoostSpeed(double duration) { Speed=350f; _speedTimer.Start(duration); UpdateStats(); }
    private void UpdateStats() { EmitSignal(SignalName.StatsChanged); }
}

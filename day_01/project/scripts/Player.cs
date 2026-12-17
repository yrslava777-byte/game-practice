using Godot;

public partial class Player : Area2D
{
    [Export] public int Speed { get; set; } = 400;
    public Vector2 ScreenSize;
    [Signal] public delegate void HitEventHandler();
    private AnimatedSprite2D _anim;
    public override void _Ready()
    {
        ScreenSize = GetViewportRect().Size;
        _anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        BodyEntered += OnBodyEntered;
        Hide();
    }
    public override void _Process(double delta)
    {
        Vector2 velocity = Vector2.Zero;
        if (Input.IsActionPressed("move_right")) velocity.X += 1;
        if (Input.IsActionPressed("move_left")) velocity.X -= 1;
        if (Input.IsActionPressed("move_down")) velocity.Y += 1;
        if (Input.IsActionPressed("move_up")) velocity.Y -= 1;
        velocity = velocity.Normalized() * Speed;
        if (velocity.Length() > 0)
        {
            if (velocity.X != 0)
            {
                _anim.Play("walk");
                _anim.FlipV = false;
                _anim.FlipH = velocity.X < 0;
            }
            else
            {
                _anim.Play("up");
                _anim.FlipH = false;
                _anim.FlipV = velocity.Y > 0;
            }
        }
        else _anim.Stop();
        Position += velocity * (float)delta;
        Position = new Vector2(Mathf.Clamp(Position.X, 0, ScreenSize.X), Mathf.Clamp(Position.Y, 0, ScreenSize.Y));
    }
    private void OnBodyEntered(Node2D body)
    {
        Hide();
        EmitSignal(SignalName.Hit);
        GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
    }
    public void Start(Vector2 position)
    {
        Position = position;
        Show();
        GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred(CollisionShape2D.PropertyName.Disabled, false);
    }
}

using Godot;
public partial class PickupItem : Area2D
{
    [Export] public string ItemType { get; set; }="coin";
    private bool _taken;
    public override void _Ready()
    {
        BodyEntered+=OnBodyEntered;
        var sprite=GetNode<Sprite2D>("Sprite2D");
        var loop=CreateTween().SetLoops();
        loop.TweenProperty(sprite,"position:y",-5f,0.5f);
        loop.TweenProperty(sprite,"position:y",0f,0.5f);
    }
    private void OnBodyEntered(Node2D body)
    {
        if(_taken || body is not Player player) return;
        _taken=true;
        switch(ItemType)
        {
            case "coin": player.AddScore(10); break;
            case "health": player.Heal(20); break;
            case "shield": player.AddShield(10); break;
            case "speed": player.BoostSpeed(5); break;
            case "power": player.AddPower(3); break;
        }
        SetDeferred(Area2D.PropertyName.Monitoring,false);
        var tween=CreateTween();
        tween.TweenProperty(this,"modulate:a",0f,0.5f);
        tween.TweenCallback(Callable.From(QueueFree));
    }
}

using Godot;
public partial class Bullet : CharacterBody2D
{
    public BulletPool Pool { get; set; }
    private double _left;
    public void Reset(Vector2 pos,Vector2 dir)
    {
        GlobalPosition=pos;Velocity=dir.Normalized()*450f;_left=2;
        ProcessMode=ProcessModeEnum.Inherit;Show();SetPhysicsProcess(true);
    }
    public override void _PhysicsProcess(double delta)
    {
        _left-=delta;
        if(MoveAndCollide(Velocity*(float)delta)!=null || _left<=0) Pool.Return(this);
    }
}

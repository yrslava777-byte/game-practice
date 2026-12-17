using Godot;
using System.Collections.Generic;
public partial class BulletPool : Node2D
{
    [Export] public PackedScene BulletScene { get; set; }
    [Export] public int InitialSize { get; set; }=20;
    private readonly Queue<Bullet> _pool=new();
    public int Available => _pool.Count;
    public override void _Ready() { for(int i=0;i<InitialSize;i++) _pool.Enqueue(CreateBullet()); }
    private Bullet CreateBullet()
    {
        var b=BulletScene.Instantiate<Bullet>();b.Pool=this;AddChild(b);
        b.Hide();b.SetPhysicsProcess(false);b.ProcessMode=ProcessModeEnum.Disabled;return b;
    }
    public Bullet Get(Vector2 pos,Vector2 dir)
    {
        var b=_pool.Count>0?_pool.Dequeue():CreateBullet();b.Reset(pos,dir);return b;
    }
    public void Return(Bullet b)
    {
        if(_pool.Contains(b)) return;
        b.Velocity=Vector2.Zero;b.Hide();b.SetPhysicsProcess(false);b.ProcessMode=ProcessModeEnum.Disabled;
        _pool.Enqueue(b);
    }
}

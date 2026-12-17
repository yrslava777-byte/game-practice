using Godot;
public partial class Crate : RigidBody2D
{
    [Export] public Vector2 SpawnPos { get; set; }
    private bool _shouldRespawn;
    public override void _Ready() { ContactMonitor=true; MaxContactsReported=4; BodyEntered+=OnBodyEntered; }
    private void OnBodyEntered(Node body)
    {
        if(body is Player player && LinearVelocity.LengthSquared()<1)
            ApplyCentralImpulse((GlobalPosition-player.GlobalPosition).Normalized()*100f);
    }
    public void Respawn() { _shouldRespawn=true; }
    public override void _IntegrateForces(PhysicsDirectBodyState2D state)
    {
        if(!_shouldRespawn) return;
        state.Transform=new Transform2D(0,SpawnPos);
        state.LinearVelocity=Vector2.Zero; state.AngularVelocity=0; _shouldRespawn=false;
    }
}

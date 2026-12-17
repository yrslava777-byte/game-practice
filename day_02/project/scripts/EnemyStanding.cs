using Godot;
public partial class EnemyStanding : CharacterBody2D
{
    public override void _Ready() { GetNode<Area2D>("AttackZone").BodyEntered+=OnAttackZoneBodyEntered; }
    private void OnAttackZoneBodyEntered(Node2D body) { if(body is Player player) player.TakeDamage(10); }
}

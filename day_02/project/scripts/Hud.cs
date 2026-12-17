using Godot;
public partial class Hud : Control
{
    [Export] private TextureProgressBar _healthBar;
    [Export] private TextureProgressBar _shieldBar;
    [Export] private Label _healthLabel;
    [Export] private Label _shieldLabel;
    [Export] private Label _coinLabel;
    private Player _player;
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter=MouseFilterEnum.Ignore;
        _healthBar=GetNode<TextureProgressBar>("CanvasLayer/HP_DP/health_bar");
        _shieldBar=GetNode<TextureProgressBar>("CanvasLayer/HP_DP/shield_bar");
        _healthLabel=GetNode<Label>("CanvasLayer/HP_DP/health_label");
        _shieldLabel=GetNode<Label>("CanvasLayer/HP_DP/shield_label");
        _coinLabel=GetNode<Label>("CanvasLayer/Items/Labels/coin");
        _player=GetTree().GetFirstNodeInGroup("player") as Player;
        if(_player!=null) { _player.StatsChanged+=UpdateUi; UpdateUi(); }
    }
    private void UpdateUi()
    {
        if(_player==null) return;
        _healthBar.Value=_player.Health; _healthLabel.Text=$"HP {_player.Health}";
        _shieldBar.Value=_player.Shield; _shieldLabel.Text=$"Shield {_player.Shield}";
        _coinLabel.Text=$"Coins {_player.Coins}";
    }
}

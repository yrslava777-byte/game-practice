using Godot;
using System.Linq;
public partial class MainMenu : Control
{
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        if(HasNode("VBoxContainer"))
        {
            GetNode<Button>("VBoxContainer/StartGame").Pressed+=()=>GetTree().ChangeSceneToFile("res://Scenes/Main.tscn");
            GetNode<Button>("VBoxContainer/Exit").Pressed+=()=>GetTree().Quit();
            var help=GetNode<Label>("VBoxContainer/Help");
            GetNode<Button>("VBoxContainer/Settings").Pressed+=()=>help.Visible=!help.Visible;
            GetNode<Button>("VBoxContainer/StartGame").GrabFocus();
        }
        else
        {
        var bg=new ColorRect { Color=new Color("162233"),Size=new Vector2(1280,720) };AddChild(bg);
        var box=new VBoxContainer { Name="VBoxContainer",Position=new Vector2(420,200),CustomMinimumSize=new Vector2(440,0) };AddChild(box);
        var title=new Label { Text="DODGE THE CREEPS\nDAY 02 — DUNGEON",HorizontalAlignment=HorizontalAlignment.Center };title.AddThemeFontSizeOverride("font_size",34);box.AddChild(title);
        var start=new Button { Name="StartGame",Text="Start Game",CustomMinimumSize=new Vector2(440,60) };box.AddChild(start);
        var settings=new Button { Name="Settings",Text="Settings",CustomMinimumSize=new Vector2(440,60) };box.AddChild(settings);
        var exit=new Button { Name="Exit",Text="Exit",CustomMinimumSize=new Vector2(440,60) };box.AddChild(exit);
        var help=new Label { Name="Help",Text="Arrow keys to move.",HorizontalAlignment=HorizontalAlignment.Center,Visible=false };box.AddChild(help);
        start.Pressed+=()=>GetTree().ChangeSceneToFile("res://Scenes/Main.tscn");
        settings.Pressed+=()=>help.Visible=!help.Visible;
        exit.Pressed+=()=>GetTree().Quit();
        start.GrabFocus();
        }
        if(OS.GetCmdlineUserArgs().Contains("--verify") && !GetTree().Root.HasNode("PracticeChecks"))
            GetTree().Root.CallDeferred(Node.MethodName.AddChild,new PracticeChecks { Name="PracticeChecks" });
        GD.Print("MAIN MENU READY");Screens.Capture(this,"day02-menu");
    }
}

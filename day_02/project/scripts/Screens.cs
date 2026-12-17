using Godot;
public static class Screens
{
    public static async void Capture(Node node,string name)
    {
        if(DisplayServer.GetName()=="headless" || !OS.HasFeature("editor")) return;
        await node.ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        await node.ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        if(!GodotObject.IsInstanceValid(node)) return;
        var path=ProjectSettings.GlobalizePath($"res://evidence/{name}.png");
        node.GetViewport().GetTexture().GetImage().SavePng(path);
    }
}

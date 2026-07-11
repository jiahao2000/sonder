using Godot;

namespace Sonder;

public partial class MainMenu : Node
{
    public override void _Ready()
    {
        var canvasLayer = new CanvasLayer();
        AddChild(canvasLayer);

        var menu = new UI.MainMenu();
        canvasLayer.AddChild(menu);
    }
}

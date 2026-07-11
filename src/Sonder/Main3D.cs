using Godot;
using Sonder.Content;
using Sonder.World;

namespace Sonder;

public partial class Main3D : Node3D
{
    private ContentLibrary _content = null!;
    private GreyboxWorldBuilder _worldBuilder = null!;

    public override void _Ready()
    {
        _content = ContentLibrary.LoadFromFiles(
            ProjectSettings.GlobalizePath("res://data/content/strangers.json"),
            ProjectSettings.GlobalizePath("res://data/content/connections.json"));

        _worldBuilder = new GreyboxWorldBuilder();
        AddChild(_worldBuilder);
        _worldBuilder.BuildSubwayCar();
    }
}

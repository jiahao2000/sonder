using Godot;
using Sonder.Content;
using Sonder.ThirdPerson;
using Sonder.World;

namespace Sonder;

public partial class Main3D : Node3D
{
    private ContentLibrary _content = null!;
    private GreyboxWorldBuilder _worldBuilder = null!;

    public override void _Ready()
    {
        EnsureInputMap();

        _content = ContentLibrary.LoadFromFiles(
            ProjectSettings.GlobalizePath("res://data/content/strangers.json"),
            ProjectSettings.GlobalizePath("res://data/content/connections.json"));

        _worldBuilder = new GreyboxWorldBuilder();
        AddChild(_worldBuilder);
        _worldBuilder.BuildSubwayCar();

        var player = new ThirdPersonPlayer { Name = "Player", Position = new Vector3(-7, 0, 0) };
        AddChild(player);

        var camera = new ThirdPersonCameraRig { Name = "CameraRig", TargetPath = player.GetPath() };
        AddChild(camera);
    }

    private static void EnsureInputMap()
    {
        AddKey("move_up", Key.W, Key.Up);
        AddKey("move_down", Key.S, Key.Down);
        AddKey("move_left", Key.A, Key.Left);
        AddKey("move_right", Key.D, Key.Right);
        AddKey("interact", Key.E, Key.Enter);
        AddKey("run", Key.Shift);
    }

    private static void AddKey(string action, params Key[] keys)
    {
        if (!InputMap.HasAction(action))
        {
            InputMap.AddAction(action);
        }

        foreach (var key in keys)
        {
            var ev = new InputEventKey { PhysicalKeycode = key };
            InputMap.ActionAddEvent(action, ev);
        }
    }
}

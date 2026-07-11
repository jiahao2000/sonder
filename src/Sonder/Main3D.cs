using Godot;
using Sonder.Content;
using Sonder.Interaction;
using Sonder.ThirdPerson;
using Sonder.World;

namespace Sonder;

public partial class Main3D : Node3D
{
    private ContentLibrary _content = null!;
    private GreyboxWorldBuilder _worldBuilder = null!;
    private StrangerSpawner3D _strangerSpawner = null!;
    private InteractionPrompt _interactionPrompt = null!;

    public override void _Ready()
    {
        EnsureInputMap();

        _content = ContentLibrary.LoadFromFiles(
            ProjectSettings.GlobalizePath("res://data/content/strangers.json"),
            ProjectSettings.GlobalizePath("res://data/content/connections.json"));

        _worldBuilder = new GreyboxWorldBuilder();
        AddChild(_worldBuilder);
        _worldBuilder.BuildSubwayCar();

        _strangerSpawner = new StrangerSpawner3D { Name = "StrangerSpawner" };
        AddChild(_strangerSpawner);
        _strangerSpawner.SpawnForScene("subway_car", _content);

        var player = new ThirdPersonPlayer { Name = "Player", Position = new Vector3(-7, 0, 0) };
        var sensor = new InteractionSensor { Name = "InteractionSensor" };
        player.AddChild(sensor);
        AddChild(player);

        var camera = new ThirdPersonCameraRig { Name = "CameraRig", TargetPath = player.GetPath() };
        AddChild(camera);

        var canvasLayer = new CanvasLayer { Name = "UI" };
        AddChild(canvasLayer);

        _interactionPrompt = new InteractionPrompt { Name = "InteractionPrompt" };
        canvasLayer.AddChild(_interactionPrompt);

        // Connect interaction events
        foreach (var child in _strangerSpawner.GetChildren())
        {
            if (child is Interactable3D interactable)
            {
                interactable.Interacted += OnStrangerInteracted;
            }
        }

        // Update prompt based on current interactable
        sensor.ProcessMode = ProcessModeEnum.Always;
    }

    private void OnStrangerInteracted(string strangerId)
    {
        GD.Print($"Interacted with stranger: {strangerId}");
        // TODO: Open fragment capture UI (Task 8)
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

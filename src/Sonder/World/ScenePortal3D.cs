using Godot;

namespace Sonder.World;

public partial class ScenePortal3D : Area3D
{
    [Signal] public delegate void PortalEnteredEventHandler(string targetSceneId);

    [Export] public string TargetSceneId { get; set; } = "";

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node3D body)
    {
        if (body.Name == "Player" && !string.IsNullOrEmpty(TargetSceneId))
        {
            EmitSignal(SignalName.PortalEntered, TargetSceneId);
        }
    }
}

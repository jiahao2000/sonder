using Godot;

namespace Sonder.ThirdPerson;

public partial class ThirdPersonCameraRig : Node3D
{
    [Export] public NodePath TargetPath { get; set; } = new NodePath();
    [Export] public float Distance { get; set; } = 6.0f;
    [Export] public float Height { get; set; } = 2.4f;
    [Export] public float FollowSharpness { get; set; } = 10.0f;

    private Node3D? _target;
    private Camera3D _camera = null!;

    public override void _Ready()
    {
        _target = GetNodeOrNull<Node3D>(TargetPath);
        _camera = new Camera3D
        {
            Current = true,
            Position = new Vector3(0, Height, Distance),
            RotationDegrees = new Vector3(-16, 180, 0)
        };
        AddChild(_camera);
    }

    public override void _Process(double delta)
    {
        if (_target == null)
        {
            return;
        }

        var desired = _target.GlobalPosition + new Vector3(0, Height, Distance);
        GlobalPosition = GlobalPosition.Lerp(desired, FollowSharpness * (float)delta);
        LookAt(_target.GlobalPosition + new Vector3(0, 1.1f, 0), Vector3.Up);
    }
}

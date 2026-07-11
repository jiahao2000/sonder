using Godot;

namespace Sonder.ThirdPerson;

public partial class ThirdPersonPlayer : CharacterBody3D
{
    [Export] public float WalkSpeed { get; set; } = 4.0f;
    [Export] public float RunSpeed { get; set; } = 6.5f;
    [Export] public float Acceleration { get; set; } = 18.0f;
    [Export] public float RotationSpeed { get; set; } = 12.0f;

    public PlayerAnimationState AnimationState { get; private set; } = PlayerAnimationState.Idle;

    public override void _Ready()
    {
        AddChild(new CollisionShape3D
        {
            Shape = new CapsuleShape3D { Radius = 0.35f, Height = 1.5f },
            Position = new Vector3(0, 0.85f, 0)
        });

        var mesh = new MeshInstance3D
        {
            Mesh = new CapsuleMesh { Radius = 0.35f, Height = 1.5f },
            Position = new Vector3(0, 0.85f, 0)
        };
        mesh.SetSurfaceOverrideMaterial(0, new StandardMaterial3D { AlbedoColor = new Color(0.9f, 0.9f, 1.0f) });
        AddChild(mesh);
    }

    public override void _PhysicsProcess(double delta)
    {
        var input = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        var wishDir = new Vector3(input.X, 0, input.Y);
        var speed = Input.IsActionPressed("run") ? RunSpeed : WalkSpeed;

        var targetVelocity = wishDir.LengthSquared() > 0.001f
            ? wishDir.Normalized() * speed
            : Vector3.Zero;

        Velocity = Velocity.Lerp(targetVelocity, Acceleration * (float)delta);
        MoveAndSlide();

        if (targetVelocity.LengthSquared() > 0.001f)
        {
            var targetRotation = Mathf.Atan2(-targetVelocity.X, -targetVelocity.Z);
            Rotation = new Vector3(0, Mathf.LerpAngle(Rotation.Y, targetRotation, RotationSpeed * (float)delta), 0);
        }

        AnimationState = targetVelocity.LengthSquared() < 0.001f
            ? PlayerAnimationState.Idle
            : Input.IsActionPressed("run") ? PlayerAnimationState.Run : PlayerAnimationState.Walk;
    }
}

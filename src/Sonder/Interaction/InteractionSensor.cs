using Godot;

namespace Sonder.Interaction;

public partial class InteractionSensor : Area3D
{
    public Interactable3D? Current { get; private set; }

    public override void _Ready()
    {
        Monitoring = true;
        AddChild(new CollisionShape3D { Shape = new SphereShape3D { Radius = 1.5f } });
        AreaEntered += OnAreaEntered;
        AreaExited += OnAreaExited;
    }

    public override void _Process(double delta)
    {
        if (Current != null && Input.IsActionJustPressed("interact"))
        {
            Current.Interact();
        }
    }

    private void OnAreaEntered(Area3D area)
    {
        if (area is Interactable3D interactable)
        {
            Current = interactable;
        }
    }

    private void OnAreaExited(Area3D area)
    {
        if (area == Current)
        {
            Current = null;
        }
    }
}

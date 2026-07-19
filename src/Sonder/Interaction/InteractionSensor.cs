using Godot;

namespace Sonder.Interaction;

public partial class InteractionSensor : Area3D
{
    public Interactable3D? Current { get; private set; }

    /// <summary>界面打开时由外部关闭，避免 E 键穿透触发交互。</summary>
    public bool InteractionEnabled { get; set; } = true;

    public override void _Ready()
    {
        Monitoring = true;
        // 球心抬到躯干高度，与陌生人的触发区同高
        AddChild(new CollisionShape3D
        {
            Shape = new SphereShape3D { Radius = 1.5f },
            Position = new Vector3(0, 0.9f, 0)
        });
        AreaEntered += OnAreaEntered;
        AreaExited += OnAreaExited;
    }

    public override void _Process(double delta)
    {
        if (InteractionEnabled && Current != null && Input.IsActionJustPressed("interact"))
        {
            Current.Interact();
        }
    }

    private void OnAreaEntered(Area3D area)
    {
        if (area is Interactable3D interactable)
        {
            Current?.SetHighlighted(false);
            Current = interactable;
            interactable.SetHighlighted(true);
        }
    }

    private void OnAreaExited(Area3D area)
    {
        if (area == Current)
        {
            Current?.SetHighlighted(false);
            Current = null;
        }
    }
}

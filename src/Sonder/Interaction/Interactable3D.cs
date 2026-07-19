using Godot;

namespace Sonder.Interaction;

public partial class Interactable3D : Area3D
{
    [Signal] public delegate void InteractedEventHandler(string id);

    [Export] public string Id { get; set; } = "";
    [Export] public string PromptText { get; set; } = "Interact";
    [Export] public string PromptTextCompleted { get; set; } = "";

    private OmniLight3D? _glow;

    public void Interact()
    {
        EmitSignal(SignalName.Interacted, Id);
    }

    /// <summary>进入感知范围时的低强度暖光（规格 4.2）。</summary>
    public void SetHighlighted(bool highlighted)
    {
        if (highlighted && _glow == null)
        {
            _glow = new OmniLight3D
            {
                LightColor = new Color(1.0f, 0.78f, 0.5f),
                LightEnergy = 1.1f,
                OmniRange = 2.6f,
                Position = new Vector3(0, 1.3f, 0)
            };
            AddChild(_glow);
        }

        if (_glow != null)
        {
            _glow.Visible = highlighted;
        }
    }
}

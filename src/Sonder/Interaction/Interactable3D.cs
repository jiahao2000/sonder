using Godot;

namespace Sonder.Interaction;

public partial class Interactable3D : Area3D
{
    [Signal] public delegate void InteractedEventHandler(string id);

    [Export] public string Id { get; set; } = "";
    [Export] public string PromptText { get; set; } = "Interact";

    public void Interact()
    {
        EmitSignal(SignalName.Interacted, Id);
    }
}

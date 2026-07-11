using Godot;

namespace Sonder.UI;

public partial class NarratorOverlay : Control
{
    [Signal] public delegate void DismissedEventHandler();

    private readonly Label _label = new();

    public override void _Ready()
    {
        Visible = false;
        MouseFilter = MouseFilterEnum.Stop;
        _label.Position = new Vector2(96, 480);
        _label.Size = new Vector2(960, 120);
        AddChild(_label);
    }

    public void Reveal(string text)
    {
        _label.Text = text;
        Visible = true;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Visible && @event.IsActionPressed("interact"))
        {
            Visible = false;
            EmitSignal(SignalName.Dismissed);
            GetViewport().SetInputAsHandled();
        }
    }
}

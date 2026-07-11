using Godot;

namespace Sonder.Interaction;

public partial class InteractionPrompt : Control
{
    private readonly Label _label = new();

    public override void _Ready()
    {
        _label.Position = new Vector2(32, 560);
        _label.Text = "";
        AddChild(_label);
    }

    public void ShowPrompt(string text)
    {
        _label.Text = text;
        Visible = true;
    }

    public void HidePrompt()
    {
        _label.Text = "";
        Visible = false;
    }
}

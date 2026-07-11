using Godot;
using Sonder.Content;
using System.Collections.Generic;
using System.Linq;

namespace Sonder.UI;

public partial class FragmentCaptureOverlay : Control
{
    [Signal] public delegate void CaptureCompleteEventHandler(string strangerId);

    private readonly HashSet<string> _captured = new();
    private StrangerData? _currentStranger;
    private readonly VBoxContainer _container = new();

    public override void _Ready()
    {
        Visible = false;
        MouseFilter = MouseFilterEnum.Stop;

        _container.Position = new Vector2(400, 200);
        _container.AddThemeConstantOverride("separation", 8);
        AddChild(_container);
    }

    public void Open(StrangerData stranger)
    {
        _currentStranger = stranger;
        _captured.Clear();
        Visible = true;

        foreach (var child in _container.GetChildren())
        {
            child.QueueFree();
        }

        var title = new Label { Text = $"{stranger.DisplayName}'s Fragments" };
        _container.AddChild(title);

        foreach (var fragment in stranger.Fragments)
        {
            var button = new Button { Text = fragment.Text };
            button.Pressed += () => OnFragmentClicked(fragment.Id);
            _container.AddChild(button);
        }
    }

    private void OnFragmentClicked(string fragmentId)
    {
        if (_captured.Contains(fragmentId) || _currentStranger == null)
        {
            return;
        }

        _captured.Add(fragmentId);

        if (_captured.Count == _currentStranger.Fragments.Count)
        {
            Visible = false;
            EmitSignal(SignalName.CaptureComplete, _currentStranger.Id);
        }
    }
}

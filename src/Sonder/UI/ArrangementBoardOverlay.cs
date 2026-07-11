using Godot;
using Sonder.Content;
using Sonder.Core;
using System.Collections.Generic;
using System.Linq;

namespace Sonder.UI;

public partial class ArrangementBoardOverlay : Control
{
    [Signal] public delegate void SolvedEventHandler(string strangerId);

    private StrangerData? _currentStranger;
    private string? _selectedFragmentId;
    private readonly HashSet<(string, string)> _playerEdges = new();
    private readonly VBoxContainer _container = new();
    private readonly Dictionary<string, Button> _fragmentButtons = new();
    private Button? _submitButton;

    public override void _Ready()
    {
        Visible = false;
        MouseFilter = MouseFilterEnum.Stop;

        _container.Position = new Vector2(300, 150);
        _container.AddThemeConstantOverride("separation", 8);
        AddChild(_container);
    }

    public void Open(StrangerData stranger)
    {
        _currentStranger = stranger;
        _selectedFragmentId = null;
        _playerEdges.Clear();
        _fragmentButtons.Clear();
        Visible = true;

        foreach (var child in _container.GetChildren())
        {
            child.QueueFree();
        }

        var title = new Label { Text = $"Connect {stranger.DisplayName}'s Fragments" };
        _container.AddChild(title);

        foreach (var fragment in stranger.Fragments)
        {
            var button = new Button { Text = fragment.Text };
            button.Pressed += () => OnFragmentClicked(fragment.Id);
            _fragmentButtons[fragment.Id] = button;
            _container.AddChild(button);
        }

        _submitButton = new Button { Text = "读读看" };
        _submitButton.Pressed += OnSubmitPressed;
        _container.AddChild(_submitButton);
    }

    private void OnFragmentClicked(string fragmentId)
    {
        if (_selectedFragmentId == null)
        {
            _selectedFragmentId = fragmentId;
            _fragmentButtons[fragmentId].Text = $"[{_fragmentButtons[fragmentId].Text}]";
        }
        else if (_selectedFragmentId == fragmentId)
        {
            _fragmentButtons[fragmentId].Text = _fragmentButtons[fragmentId].Text.Trim('[', ']');
            _selectedFragmentId = null;
        }
        else
        {
            var edge = (_selectedFragmentId, fragmentId);
            if (_playerEdges.Contains(edge) || _playerEdges.Contains((fragmentId, _selectedFragmentId)))
            {
                _playerEdges.Remove(edge);
                _playerEdges.Remove((fragmentId, _selectedFragmentId));
            }
            else
            {
                _playerEdges.Add(edge);
            }

            _fragmentButtons[_selectedFragmentId].Text = _fragmentButtons[_selectedFragmentId].Text.Trim('[', ']');
            _selectedFragmentId = null;
            UpdateEdgeDisplay();
        }
    }

    private void OnSubmitPressed()
    {
        if (_currentStranger == null)
        {
            return;
        }

        var correctEdges = _currentStranger.CorrectEdges
            .Select(e => (e[0], e[1]))
            .ToArray();

        if (GraphMatch.EdgesMatch(_playerEdges, correctEdges))
        {
            Visible = false;
            EmitSignal(SignalName.Solved, _currentStranger.Id);
        }
        else
        {
            if (_submitButton != null)
            {
                _submitButton.Text = "Try again...";
            }
        }
    }

    private void UpdateEdgeDisplay()
    {
        // Simple edge count display
        if (_submitButton != null)
        {
            _submitButton.Text = $"读读看 ({_playerEdges.Count} edges)";
        }
    }
}

using Godot;
using Sonder.Content;
using Sonder.Core;
using System.Collections.Generic;
using System.Linq;

namespace Sonder.UI;

public partial class StarMapOverlay : Control
{
    [Signal] public delegate void ConnectionUnlockedEventHandler(string connectionId);

    private ContentLibrary? _content;
    private GameProgress? _progress;
    private string? _selectedFragmentId;
    private readonly HashSet<(string, string)> _playerEdges = new();
    private readonly VBoxContainer _container = new();
    private readonly Dictionary<string, Button> _fragmentButtons = new();
    private Button? _submitButton;

    public override void _Ready()
    {
        Visible = false;
        MouseFilter = MouseFilterEnum.Stop;

        _container.Position = new Vector2(250, 100);
        _container.AddThemeConstantOverride("separation", 6);
        AddChild(_container);
    }

    public void Open(ContentLibrary content, GameProgress progress)
    {
        _content = content;
        _progress = progress;
        _selectedFragmentId = null;
        _playerEdges.Clear();
        _fragmentButtons.Clear();
        Visible = true;

        foreach (var child in _container.GetChildren())
        {
            child.QueueFree();
        }

        var title = new Label { Text = "Star Map - Connect Fragments" };
        _container.AddChild(title);

        // Show fragments from all read strangers
        foreach (var strangerId in progress.ReadStrangerIds)
        {
            if (content.Strangers.TryGetValue(strangerId, out var stranger))
            {
                var strangerLabel = new Label { Text = $"\n{stranger.DisplayName}:" };
                _container.AddChild(strangerLabel);

                foreach (var fragment in stranger.Fragments)
                {
                    var button = new Button { Text = $"{fragment.Id}: {fragment.Text}" };
                    button.Pressed += () => OnFragmentClicked(fragment.Id);
                    _fragmentButtons[fragment.Id] = button;
                    _container.AddChild(button);
                }
            }
        }

        _submitButton = new Button { Text = "Validate Connection" };
        _submitButton.Pressed += OnSubmitPressed;
        _container.AddChild(_submitButton);

        var closeButton = new Button { Text = "Close" };
        closeButton.Pressed += () => Visible = false;
        _container.AddChild(closeButton);
    }

    private void OnFragmentClicked(string fragmentId)
    {
        if (_selectedFragmentId == null)
        {
            _selectedFragmentId = fragmentId;
            if (_fragmentButtons.TryGetValue(fragmentId, out var btn))
            {
                btn.Text = $"[{btn.Text}]";
            }
        }
        else if (_selectedFragmentId == fragmentId)
        {
            if (_fragmentButtons.TryGetValue(fragmentId, out var btn))
            {
                btn.Text = btn.Text.Trim('[', ']');
            }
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

            if (_fragmentButtons.TryGetValue(_selectedFragmentId, out var btn))
            {
                btn.Text = btn.Text.Trim('[', ']');
            }
            _selectedFragmentId = null;
            UpdateEdgeDisplay();
        }
    }

    private void OnSubmitPressed()
    {
        if (_content == null || _progress == null)
        {
            return;
        }

        // Check against the "oranges" connection (the only cross-stranger connection in M1)
        if (_content.Connections.TryGetValue("oranges", out var connection))
        {
            var correctEdges = connection.CorrectEdges
                .Select(e => (e[0], e[1]))
                .ToArray();

            if (GraphMatch.EdgesMatch(_playerEdges, correctEdges))
            {
                _progress.UnlockConnection("oranges");
                EmitSignal(SignalName.ConnectionUnlocked, "oranges");

                if (_submitButton != null)
                {
                    _submitButton.Text = "Connection Unlocked!";
                }
            }
            else
            {
                if (_submitButton != null)
                {
                    _submitButton.Text = "Try again...";
                }
            }
        }
    }

    private void UpdateEdgeDisplay()
    {
        if (_submitButton != null)
        {
            _submitButton.Text = $"Validate ({_playerEdges.Count} edges)";
        }
    }
}

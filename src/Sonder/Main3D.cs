using Godot;
using Sonder.Content;
using Sonder.Core;
using Sonder.Interaction;
using Sonder.ThirdPerson;
using Sonder.UI;
using Sonder.World;

namespace Sonder;

public partial class Main3D : Node3D
{
    private ContentLibrary _content = null!;
    private GameProgress _progress = null!;
    private GreyboxWorldBuilder _worldBuilder = null!;
    private StrangerSpawner3D _strangerSpawner = null!;
    private InteractionPrompt _interactionPrompt = null!;
    private FragmentCaptureOverlay _fragmentCapture = null!;
    private ArrangementBoardOverlay _arrangementBoard = null!;
    private NarratorOverlay _narrator = null!;
    private StarMapOverlay _starMap = null!;

    public override void _Ready()
    {
        EnsureInputMap();

        _content = ContentLibrary.LoadFromFiles(
            ProjectSettings.GlobalizePath("res://data/content/strangers.json"),
            ProjectSettings.GlobalizePath("res://data/content/connections.json"));

        _progress = new GameProgress();

        _worldBuilder = new GreyboxWorldBuilder();
        AddChild(_worldBuilder);
        _worldBuilder.BuildSubwayCar();

        _strangerSpawner = new StrangerSpawner3D { Name = "StrangerSpawner" };
        AddChild(_strangerSpawner);
        _strangerSpawner.SpawnForScene("subway_car", _content);

        var player = new ThirdPersonPlayer { Name = "Player", Position = new Vector3(-7, 0, 0) };
        var sensor = new InteractionSensor { Name = "InteractionSensor" };
        player.AddChild(sensor);
        AddChild(player);

        var camera = new ThirdPersonCameraRig { Name = "CameraRig", TargetPath = player.GetPath() };
        AddChild(camera);

        var canvasLayer = new CanvasLayer { Name = "UI" };
        AddChild(canvasLayer);

        _interactionPrompt = new InteractionPrompt { Name = "InteractionPrompt" };
        canvasLayer.AddChild(_interactionPrompt);

        _fragmentCapture = new FragmentCaptureOverlay { Name = "FragmentCapture" };
        _fragmentCapture.CaptureComplete += OnCaptureComplete;
        canvasLayer.AddChild(_fragmentCapture);

        _arrangementBoard = new ArrangementBoardOverlay { Name = "ArrangementBoard" };
        _arrangementBoard.Solved += OnArrangementSolved;
        canvasLayer.AddChild(_arrangementBoard);

        _narrator = new NarratorOverlay { Name = "Narrator" };
        canvasLayer.AddChild(_narrator);

        _starMap = new StarMapOverlay { Name = "StarMap" };
        _starMap.ConnectionUnlocked += OnConnectionUnlocked;
        canvasLayer.AddChild(_starMap);

        // Connect interaction events
        foreach (var child in _strangerSpawner.GetChildren())
        {
            if (child is Interactable3D interactable)
            {
                interactable.Interacted += OnStrangerInteracted;
            }
        }

        // Update prompt based on current interactable
        sensor.ProcessMode = ProcessModeEnum.Always;
    }

    private void OnStrangerInteracted(string strangerId)
    {
        if (_content.Strangers.TryGetValue(strangerId, out var stranger))
        {
            _fragmentCapture.Open(stranger);
        }
    }

    private void OnCaptureComplete(string strangerId)
    {
        if (_content.Strangers.TryGetValue(strangerId, out var stranger))
        {
            _arrangementBoard.Open(stranger);
        }
    }

    private void OnArrangementSolved(string strangerId)
    {
        _progress.MarkRead(strangerId);

        if (_content.Strangers.TryGetValue(strangerId, out var stranger))
        {
            _narrator.Reveal(stranger.InsightText);
        }
    }

    private void OnConnectionUnlocked(string connectionId)
    {
        if (_content.Connections.TryGetValue(connectionId, out var connection))
        {
            _narrator.Reveal(connection.IntersectionText);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        // Open star map with Enter when at least one stranger is read
        if (@event.IsActionPressed("interact") && _progress.ReadStrangerIds.Count > 0)
        {
            if (!_fragmentCapture.Visible && !_arrangementBoard.Visible && !_narrator.Visible)
            {
                _starMap.Open(_content, _progress);
                GetViewport().SetInputAsHandled();
            }
        }
    }

    private static void EnsureInputMap()
    {
        AddKey("move_up", Key.W, Key.Up);
        AddKey("move_down", Key.S, Key.Down);
        AddKey("move_left", Key.A, Key.Left);
        AddKey("move_right", Key.D, Key.Right);
        AddKey("interact", Key.E, Key.Enter);
        AddKey("run", Key.Shift);
    }

    private static void AddKey(string action, params Key[] keys)
    {
        if (!InputMap.HasAction(action))
        {
            InputMap.AddAction(action);
        }

        foreach (var key in keys)
        {
            var ev = new InputEventKey { PhysicalKeycode = key };
            InputMap.ActionAddEvent(action, ev);
        }
    }
}

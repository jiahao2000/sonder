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
    private GameState3D _gameState = null!;
    private GreyboxWorldBuilder _worldBuilder = null!;
    private StrangerSpawner3D _strangerSpawner = null!;
    private InteractionPrompt _interactionPrompt = null!;
    private FragmentCaptureOverlay _fragmentCapture = null!;
    private ArrangementBoardOverlay _arrangementBoard = null!;
    private NarratorOverlay _narrator = null!;
    private StarMapOverlay _starMap = null!;
    private ThirdPersonPlayer _player = null!;
    private string _currentSceneId = "subway_car";

    public override void _Ready()
    {
        EnsureInputMap();

        _gameState = GetNode<GameState3D>("/root/GameState3D");

        _content = ContentLibrary.LoadFromFiles(
            ProjectSettings.GlobalizePath("res://data/content/strangers.json"),
            ProjectSettings.GlobalizePath("res://data/content/connections.json"));

        _worldBuilder = new GreyboxWorldBuilder();
        AddChild(_worldBuilder);

        _strangerSpawner = new StrangerSpawner3D { Name = "StrangerSpawner" };
        AddChild(_strangerSpawner);

        LoadScene(_currentSceneId);

        _player = new ThirdPersonPlayer { Name = "Player", Position = new Vector3(-7, 0, 0) };
        var sensor = new InteractionSensor { Name = "InteractionSensor" };
        _player.AddChild(sensor);
        AddChild(_player);

        var camera = new ThirdPersonCameraRig { Name = "CameraRig", TargetPath = _player.GetPath() };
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

        // Update prompt based on current interactable
        sensor.ProcessMode = ProcessModeEnum.Always;
    }

    private void LoadScene(string sceneId)
    {
        _currentSceneId = sceneId;

        // Build world
        if (sceneId == "subway_car")
        {
            _worldBuilder.BuildSubwayCar();
        }
        else if (sceneId == "convenience_store")
        {
            _worldBuilder.BuildConvenienceStore();
        }

        // Clear and respawn strangers
        foreach (var child in _strangerSpawner.GetChildren())
        {
            child.QueueFree();
        }

        _strangerSpawner.SpawnForScene(sceneId, _content);

        // Reconnect interaction events
        CallDeferred(MethodName.ReconnectInteractables);

        // Add scene portals
        CallDeferred(MethodName.AddScenePortals);
    }

    private void ReconnectInteractables()
    {
        foreach (var child in _strangerSpawner.GetChildren())
        {
            if (child is Interactable3D interactable)
            {
                interactable.Interacted += OnStrangerInteracted;
            }
        }
    }

    private void AddScenePortals()
    {
        // Add portal based on current scene
        if (_currentSceneId == "subway_car")
        {
            var portal = new ScenePortal3D
            {
                Name = "PortalToStore",
                TargetSceneId = "convenience_store",
                Position = new Vector3(8, 0, 0)
            };
            portal.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = new Vector3(2, 3, 3) } });
            portal.PortalEntered += OnPortalEntered;
            AddChild(portal);
        }
        else if (_currentSceneId == "convenience_store")
        {
            var portal = new ScenePortal3D
            {
                Name = "PortalToSubway",
                TargetSceneId = "subway_car",
                Position = new Vector3(0, 0, 6)
            };
            portal.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = new Vector3(4, 3, 2) } });
            portal.PortalEntered += OnPortalEntered;
            AddChild(portal);
        }
    }

    private void OnPortalEntered(string targetSceneId)
    {
        _gameState.Save();
        LoadScene(targetSceneId);

        // Reposition player at entry point
        if (_player != null)
        {
            _player.Position = targetSceneId == "subway_car"
                ? new Vector3(-7, 0, 0)
                : new Vector3(0, 0, 4);
        }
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
        _gameState.Progress.MarkRead(strangerId);
        _gameState.Save();

        if (_content.Strangers.TryGetValue(strangerId, out var stranger))
        {
            _narrator.Reveal(stranger.InsightText);
        }
    }

    private void OnConnectionUnlocked(string connectionId)
    {
        _gameState.Save();

        if (_content.Connections.TryGetValue(connectionId, out var connection))
        {
            _narrator.Reveal(connection.IntersectionText);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        // Open star map with Enter when at least one stranger is read
        if (@event.IsActionPressed("interact") && _gameState.Progress.ReadStrangerIds.Count > 0)
        {
            if (!_fragmentCapture.Visible && !_arrangementBoard.Visible && !_narrator.Visible)
            {
                _starMap.Open(_content, _gameState.Progress);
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

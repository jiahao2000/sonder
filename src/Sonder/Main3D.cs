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
    private PauseMenu _pauseMenu = null!;
    private ToastNotice _toast = null!;
    private FilterPresetController _filterController = null!;
    private CrosshairOverlay _crosshair = null!;
    private Label _sceneTitle = null!;
    private InteractionSensor _sensor = null!;
    private ThirdPersonPlayer _player = null!;
    private string _currentSceneId = "subway_car";
    private bool _pendingStoryToast;
    private bool _centerRayHit;

    public override void _Ready()
    {
        EnsureInputMap();

        GD.Print("=== Main3D Starting ===");

        _gameState = GetNode<GameState3D>("/root/GameState3D");

        _content = ContentLibrary.LoadFromFiles(
            ProjectSettings.GlobalizePath("res://data/content/strangers.json"),
            ProjectSettings.GlobalizePath("res://data/content/connections.json"));

        _worldBuilder = new GreyboxWorldBuilder();
        AddChild(_worldBuilder);

        _strangerSpawner = new StrangerSpawner3D { Name = "StrangerSpawner" };
        AddChild(_strangerSpawner);

        // 读档后落到存档场景，而不是总是地铁车厢
        _currentSceneId = string.IsNullOrEmpty(_gameState.CurrentSceneId)
            ? "subway_car"
            : _gameState.CurrentSceneId;
        LoadScene(_currentSceneId);
        GD.Print($"Scene loaded: {_currentSceneId}, world builder children: {_worldBuilder.GetChildCount()}");

        // 从 GameState 获取玩家位置（如果有存档数据）
        var playerPosition = _gameState.PlayerPosition;
        var playerRotation = _gameState.PlayerRotation;

        _player = new ThirdPersonPlayer
        {
            Name = "Player",
            Position = playerPosition,
            Rotation = new Vector3(0, playerRotation, 0)
        };
        _sensor = new InteractionSensor { Name = "InteractionSensor" };
        _player.AddChild(_sensor);
        AddChild(_player);
        GD.Print($"Player added at: {_player.Position}, rotation: {playerRotation}");

        var camera = new ThirdPersonCameraRig { Name = "CameraRig", TargetPath = _player.GetPath() };
        AddChild(camera);
        GD.Print($"Camera rig added, target: {camera.TargetPath}");

        // 添加环境设置（具体色彩由滤镜预设控制器接管）
        var environment = new WorldEnvironment();
        var env = new Environment();
        env.BackgroundMode = Environment.BGMode.Color;
        env.AmbientLightSource = Environment.AmbientSource.Color;
        environment.Environment = env;
        AddChild(environment);

        _filterController = new FilterPresetController { Name = "FilterController" };
        _filterController.AddToGroup("filter_controller");
        _filterController.PresetUnlocked += OnPresetUnlocked;
        AddChild(_filterController);
        _filterController.Attach(env, _gameState.Progress);
        GD.Print("Environment + filter controller added");

        var canvasLayer = new CanvasLayer { Name = "UI" };
        AddChild(canvasLayer);

        // 准星在最底层，Overlay 打开时盖在其上
        _crosshair = new CrosshairOverlay { Name = "Crosshair" };
        canvasLayer.AddChild(_crosshair);

        _interactionPrompt = new InteractionPrompt { Name = "InteractionPrompt" };
        canvasLayer.AddChild(_interactionPrompt);

        _fragmentCapture = new FragmentCaptureOverlay { Name = "FragmentCapture" };
        _fragmentCapture.CaptureComplete += OnCaptureComplete;
        canvasLayer.AddChild(_fragmentCapture);

        _arrangementBoard = new ArrangementBoardOverlay { Name = "ArrangementBoard" };
        _arrangementBoard.Solved += OnArrangementSolved;
        canvasLayer.AddChild(_arrangementBoard);

        _narrator = new NarratorOverlay { Name = "Narrator" };
        _narrator.Dismissed += OnNarratorDismissed;
        canvasLayer.AddChild(_narrator);

        _starMap = new StarMapOverlay { Name = "StarMap" };
        _starMap.ConnectionUnlocked += OnConnectionUnlocked;
        canvasLayer.AddChild(_starMap);

        _pauseMenu = new PauseMenu { Name = "PauseMenu" };
        _pauseMenu.CanOpen = () => !_fragmentCapture.Visible && !_arrangementBoard.Visible && !_starMap.Visible;
        _pauseMenu.StarMapRequested += OpenStarMap;
        canvasLayer.AddChild(_pauseMenu);

        var saveLoadDialog = new SaveLoadDialog { Name = "SaveLoadDialog" };
        saveLoadDialog.SaveCompleted += _ => _toast?.Show("这段记忆已经留下");
        canvasLayer.AddChild(saveLoadDialog);

        var settingsDialog = new SettingsDialog { Name = "SettingsDialog" };
        canvasLayer.AddChild(settingsDialog);

        _toast = new ToastNotice { Name = "Toast" };
        canvasLayer.AddChild(_toast);

        // 场景标题：进入场景时短暂显示后淡出（规格 4.2）
        _sceneTitle = new Label { Position = new Vector2(40, 32) };
        _sceneTitle.AddThemeFontSizeOverride("font_size", SonderTheme.FontSizeBody);
        _sceneTitle.AddThemeColorOverride("font_color", new Color(0.93f, 0.92f, 0.88f));
        _sceneTitle.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.5f));
        _sceneTitle.AddThemeConstantOverride("shadow_offset_y", 1);
        canvasLayer.AddChild(_sceneTitle);
        ShowSceneTitle();

        _sensor.ProcessMode = ProcessModeEnum.Always;
    }

    private bool AnyOverlayOpen =>
        _fragmentCapture.Visible || _arrangementBoard.Visible || _narrator.Visible || _starMap.Visible;

    private void OpenStarMap()
    {
        _starMap.Open(_content, _gameState.Progress);
    }

    private void ShowSceneTitle()
    {
        _sceneTitle.Text = SonderTheme.SceneDisplayName(_currentSceneId);
        _sceneTitle.Modulate = new Color(1, 1, 1, 0);
        var tween = CreateTween();
        tween.TweenProperty(_sceneTitle, "modulate:a", 1f, 0.5f);
        tween.TweenInterval(2.6f);
        tween.TweenProperty(_sceneTitle, "modulate:a", 0f, 0.8f);
    }

    /// <summary>更新交互纸片提示：已读改为"回想"（规格 4.2）。</summary>
    private void UpdateInteractionPrompt()
    {
        var current = _sensor.Current;
        if (current == null || AnyOverlayOpen || _pauseMenu.Visible)
        {
            _interactionPrompt.HidePrompt();
            return;
        }

        var isRead = _gameState.Progress.IsRead(current.Id);
        var text = isRead && current.PromptTextCompleted.Length > 0
            ? current.PromptTextCompleted
            : current.PromptText;
        _interactionPrompt.ShowPrompt(text);
    }

    public override void _Process(double delta)
    {
        // 更新游戏状态中的玩家位置
        if (_player != null && _gameState != null)
        {
            _gameState.PlayerPosition = _player.Position;
            _gameState.PlayerRotation = _player.Rotation.Y;
            _gameState.CurrentSceneId = _currentSceneId;
        }

        // 界面打开时禁用世界交互，防止 E 键穿透
        _sensor.InteractionEnabled = !AnyOverlayOpen && !_pauseMenu.Visible;
        UpdateInteractionPrompt();
        UpdateMouseMode();
        _crosshair.SetState(ComputeCrosshairState());
    }

    public override void _PhysicsProcess(double delta)
    {
        // 屏幕中心射线检测放在物理帧，供准星锁定态使用
        _centerRayHit = CenterRayHitsInteractable();
    }

    /// <summary>
    /// 情境准星状态（指针准星规格 §1）：
    /// 无目标隐藏；感知范围内近距态；中心射线命中转锁定态。
    /// 按住右键可随时唤起准星（近距态）。
    /// </summary>
    private CrosshairOverlay.CrosshairState ComputeCrosshairState()
    {
        if (AnyOverlayOpen || _pauseMenu.Visible)
        {
            return CrosshairOverlay.CrosshairState.Hidden;
        }

        if (_sensor.Current != null && _centerRayHit)
        {
            return CrosshairOverlay.CrosshairState.Locked;
        }

        if (_sensor.Current != null || Input.IsMouseButtonPressed(MouseButton.Right))
        {
            return CrosshairOverlay.CrosshairState.Near;
        }

        return CrosshairOverlay.CrosshairState.Hidden;
    }

    private bool CenterRayHitsInteractable()
    {
        var camera = GetViewport().GetCamera3D();
        if (camera == null)
        {
            return false;
        }

        var center = GetViewport().GetVisibleRect().Size / 2f;
        var from = camera.ProjectRayOrigin(center);
        var direction = camera.ProjectRayNormal(center);

        var query = PhysicsRayQueryParameters3D.Create(from, from + direction * 8f);
        query.CollideWithAreas = true;
        query.CollideWithBodies = false;

        var result = GetWorld3D().DirectSpaceState.IntersectRay(query);
        return result.Count > 0 && result["collider"].AsGodotObject() is Interactable3D;
    }

    /// <summary>
    /// 鼠标捕获统一管理（规格 6）：任一交互界面打开时释放鼠标供点击，
    /// 全部关闭后恢复捕获回到探索视角。
    /// </summary>
    private void UpdateMouseMode()
    {
        var desired = AnyOverlayOpen || _pauseMenu.Visible
            ? Input.MouseModeEnum.Visible
            : Input.MouseModeEnum.Captured;

        if (Input.MouseMode != desired)
        {
            Input.MouseMode = desired;
        }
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
        // 场景切换时清掉旧传送门，避免叠层重复触发
        foreach (var child in GetChildren())
        {
            if (child is ScenePortal3D oldPortal)
            {
                oldPortal.QueueFree();
            }
        }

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
        // 场景切换前关闭所有 Overlay（规格 7）
        _fragmentCapture.Close();
        _arrangementBoard.Close();
        _starMap.Close();

        LoadScene(targetSceneId);
        ShowSceneTitle();

        // Reposition player at entry point
        if (_player != null)
        {
            _player.Position = targetSceneId == "subway_car"
                ? new Vector3(-7, 0, 0)
                : new Vector3(0, 0, 4);
            _gameState.PlayerPosition = _player.Position;
            _gameState.PlayerRotation = _player.Rotation.Y;
        }

        _gameState.CurrentSceneId = targetSceneId;
        // 换场后再存，避免把旧场景写进自动存档
        _gameState.Save();
    }

    private void OnStrangerInteracted(string strangerId)
    {
        if (_content.Strangers.TryGetValue(strangerId, out var stranger))
        {
            // 一次性对称确认反馈，随后碎片层打开、准星淡出
            _crosshair.PlayConfirmed();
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

    private void OnPresetUnlocked(int presetIndex)
    {
        _toast.Show($"新的画面风格「{FilterPresetController.PresetNames[presetIndex]}」已解锁");
    }

    private void OnArrangementSolved(string strangerId)
    {
        _gameState.Progress.MarkRead(strangerId);
        _gameState.Save();
        _filterController.OnProgressChanged();

        if (_content.Strangers.TryGetValue(strangerId, out var stranger))
        {
            _pendingStoryToast = true;
            _narrator.Reveal(stranger.InsightText);
        }
    }

    private void OnNarratorDismissed()
    {
        // 顿悟结束后的一次性通知（规格 4.5）
        if (_pendingStoryToast)
        {
            _pendingStoryToast = false;
            _toast.Show("一个人的故事已被看见 · 收入城市星图");
        }
    }

    private void OnConnectionUnlocked(string connectionId)
    {
        _gameState.Save();
        _filterController.OnProgressChanged();

        if (_content.Connections.TryGetValue(connectionId, out var connection))
        {
            _starMap.Close();
            _narrator.Reveal(connection.IntersectionText);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        // M 键打开城市手账（星图）
        if (@event is InputEventKey { Pressed: true, Echo: false, PhysicalKeycode: Key.M })
        {
            if (!AnyOverlayOpen && !_pauseMenu.Visible)
            {
                OpenStarMap();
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

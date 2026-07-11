using Godot;

namespace Sonder.UI;

public partial class MainMenu : Control
{
    private Button _newGameButton = null!;
    private Button _continueButton = null!;
    private Button _loadGameButton = null!;
    private Button _settingsButton = null!;
    private Button _quitButton = null!;

    private LoadGameDialog? _loadGameDialog;
    private SettingsDialog? _settingsDialog;
    private ConfirmationDialog? _newGameConfirmDialog;

    public override void _Ready()
    {
        // 全屏背景
        var background = new ColorRect
        {
            Color = new Color(0.1f, 0.1f, 0.1f, 1.0f),
            AnchorRight = 1.0f,
            AnchorBottom = 1.0f
        };
        AddChild(background);

        // 主容器
        var mainContainer = new VBoxContainer
        {
            AnchorLeft = 0.5f,
            AnchorTop = 0.5f,
            AnchorRight = 0.5f,
            AnchorBottom = 0.5f,
            OffsetLeft = -150,
            OffsetTop = -250,
            OffsetRight = 150,
            OffsetBottom = 250,
            GrowHorizontal = Control.GrowDirection.Both,
            GrowVertical = Control.GrowDirection.Both
        };
        mainContainer.AddThemeConstantOverride("separation", 20);
        AddChild(mainContainer);

        // 游戏标题
        var title = new Label
        {
            Text = "SONDER",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        title.AddThemeFontSizeOverride("font_size", 64);
        mainContainer.AddChild(title);

        // 间隔
        var spacer = new Control { CustomMinimumSize = new Vector2(0, 40) };
        mainContainer.AddChild(spacer);

        // 创建按钮
        _newGameButton = CreateMenuButton("新游戏");
        _newGameButton.Pressed += OnNewGamePressed;
        mainContainer.AddChild(_newGameButton);

        _continueButton = CreateMenuButton("继续游戏");
        _continueButton.Pressed += OnContinuePressed;
        mainContainer.AddChild(_continueButton);

        _loadGameButton = CreateMenuButton("查看存档");
        _loadGameButton.Pressed += OnLoadGamePressed;
        mainContainer.AddChild(_loadGameButton);

        _settingsButton = CreateMenuButton("设置");
        _settingsButton.Pressed += OnSettingsPressed;
        mainContainer.AddChild(_settingsButton);

        _quitButton = CreateMenuButton("退出游戏");
        _quitButton.Pressed += OnQuitPressed;
        mainContainer.AddChild(_quitButton);

        // 创建对话框
        _loadGameDialog = new LoadGameDialog { Name = "LoadGameDialog" };
        _loadGameDialog.GameLoaded += OnGameLoaded;
        AddChild(_loadGameDialog);

        _settingsDialog = new SettingsDialog { Name = "SettingsDialog" };
        AddChild(_settingsDialog);

        _newGameConfirmDialog = new ConfirmationDialog
        {
            DialogText = "开始新游戏将覆盖现有存档。确定继续吗？",
            Title = "确认"
        };
        _newGameConfirmDialog.Confirmed += OnNewGameConfirmed;
        AddChild(_newGameConfirmDialog);

        // 检查存档状态
        CheckSaveFileExists();
    }

    private Button CreateMenuButton(string text)
    {
        var button = new Button
        {
            Text = text,
            CustomMinimumSize = new Vector2(300, 60)
        };
        button.AddThemeFontSizeOverride("font_size", 24);

        // 设置按钮样式
        var styleNormal = new StyleBoxFlat
        {
            BgColor = new Color(0.2f, 0.2f, 0.2f, 0.8f),
            BorderColor = new Color(1, 1, 1, 0.3f),
            CornerRadiusTopLeft = 8,
            CornerRadiusTopRight = 8,
            CornerRadiusBottomLeft = 8,
            CornerRadiusBottomRight = 8
        };
        styleNormal.SetBorderWidthAll(2);

        var styleHover = new StyleBoxFlat
        {
            BgColor = new Color(0.3f, 0.3f, 0.3f, 0.9f),
            BorderColor = new Color(1, 1, 1, 0.6f),
            CornerRadiusTopLeft = 8,
            CornerRadiusTopRight = 8,
            CornerRadiusBottomLeft = 8,
            CornerRadiusBottomRight = 8
        };
        styleHover.SetBorderWidthAll(2);

        button.AddThemeStyleboxOverride("normal", styleNormal);
        button.AddThemeStyleboxOverride("hover", styleHover);
        button.AddThemeStyleboxOverride("pressed", styleHover);

        return button;
    }

    private void CheckSaveFileExists()
    {
        bool hasSave = FileAccess.FileExists("user://sonder_save_3d.json");
        _continueButton.Disabled = !hasSave;
        _loadGameButton.Disabled = !hasSave;
    }

    private void OnNewGamePressed()
    {
        bool hasSave = FileAccess.FileExists("user://sonder_save_3d.json");
        if (hasSave)
        {
            _newGameConfirmDialog?.PopupCentered();
        }
        else
        {
            OnNewGameConfirmed();
        }
    }

    private void OnNewGameConfirmed()
    {
        // 重置游戏进度
        var gameState = GetNode<Core.GameState3D>("/root/GameState3D");
        gameState.Reset();

        // 切换到游戏场景
        GetTree().ChangeSceneToFile("res://scenes3d/main_3d.tscn");
    }

    private void OnContinuePressed()
    {
        // 加载存档（GameState3D 在 _Ready 时自动加载）
        GetTree().ChangeSceneToFile("res://scenes3d/main_3d.tscn");
    }

    private void OnLoadGamePressed()
    {
        _loadGameDialog?.Open();
    }

    private void OnGameLoaded()
    {
        // 存档已加载，切换到游戏场景
        GetTree().ChangeSceneToFile("res://scenes3d/main_3d.tscn");
    }

    private void OnSettingsPressed()
    {
        _settingsDialog?.Open();
    }

    private void OnQuitPressed()
    {
        GetTree().Quit();
    }
}

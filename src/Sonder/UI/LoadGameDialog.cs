using Godot;
using System;
using System.Text.Json;

namespace Sonder.UI;

public partial class LoadGameDialog : Control
{
    [Signal] public delegate void GameLoadedEventHandler();

    private Panel? _panel;
    private VBoxContainer? _container;
    private Label? _saveInfoLabel;
    private Button? _loadButton;
    private Button? _deleteButton;
    private Button? _closeButton;

    public override void _Ready()
    {
        Visible = false;
        MouseFilter = MouseFilterEnum.Stop;

        // 半透明黑色背景
        var background = new ColorRect
        {
            Color = new Color(0, 0, 0, 0.7f),
            AnchorRight = 1.0f,
            AnchorBottom = 1.0f
        };
        AddChild(background);

        // 对话框面板
        _panel = new Panel
        {
            AnchorLeft = 0.5f,
            AnchorTop = 0.5f,
            AnchorRight = 0.5f,
            AnchorBottom = 0.5f,
            OffsetLeft = -250,
            OffsetTop = -200,
            OffsetRight = 250,
            OffsetBottom = 200
        };

        var panelStyle = new StyleBoxFlat
        {
            BgColor = new Color(0.15f, 0.15f, 0.15f, 1.0f),
            BorderColor = new Color(1, 1, 1, 0.5f),
            CornerRadiusTopLeft = 10,
            CornerRadiusTopRight = 10,
            CornerRadiusBottomLeft = 10,
            CornerRadiusBottomRight = 10
        };
        panelStyle.SetBorderWidthAll(2);
        _panel.AddThemeStyleboxOverride("panel", panelStyle);
        AddChild(_panel);

        // 内容容器
        _container = new VBoxContainer
        {
            AnchorLeft = 0.1f,
            AnchorTop = 0.1f,
            AnchorRight = 0.9f,
            AnchorBottom = 0.9f
        };
        _container.AddThemeConstantOverride("separation", 15);
        _panel.AddChild(_container);

        // 标题
        var title = new Label
        {
            Text = "存档信息",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        title.AddThemeFontSizeOverride("font_size", 32);
        _container.AddChild(title);

        // 存档信息标签
        _saveInfoLabel = new Label
        {
            Text = "正在加载...",
            AutowrapMode = TextServer.AutowrapMode.Word
        };
        _saveInfoLabel.AddThemeFontSizeOverride("font_size", 18);
        _container.AddChild(_saveInfoLabel);

        // 按钮容器
        var buttonContainer = new HBoxContainer();
        buttonContainer.AddThemeConstantOverride("separation", 10);
        _container.AddChild(buttonContainer);

        _loadButton = new Button { Text = "加载游戏" };
        _loadButton.Pressed += OnLoadPressed;
        buttonContainer.AddChild(_loadButton);

        _deleteButton = new Button { Text = "删除存档" };
        _deleteButton.Pressed += OnDeletePressed;
        buttonContainer.AddChild(_deleteButton);

        _closeButton = new Button { Text = "关闭" };
        _closeButton.Pressed += OnClosePressed;
        buttonContainer.AddChild(_closeButton);
    }

    public void Open()
    {
        LoadSaveInfo();
        Visible = true;
    }

    private void LoadSaveInfo()
    {
        const string savePath = "user://sonder_save_3d.json";

        if (!FileAccess.FileExists(savePath))
        {
            if (_saveInfoLabel != null)
            {
                _saveInfoLabel.Text = "未找到存档文件";
            }
            if (_loadButton != null) _loadButton.Disabled = true;
            if (_deleteButton != null) _deleteButton.Disabled = true;
            return;
        }

        try
        {
            using var file = FileAccess.Open(savePath, FileAccess.ModeFlags.Read);
            if (file == null)
            {
                if (_saveInfoLabel != null)
                {
                    _saveInfoLabel.Text = "无法读取存档文件";
                }
                return;
            }

            var text = file.GetAsText();
            var saveData = JsonSerializer.Deserialize<Core.GameProgress.SaveData>(text);

            if (saveData != null && _saveInfoLabel != null)
            {
                var modifiedTime = FileAccess.GetModifiedTime(savePath);
                var dateTime = DateTimeOffset.FromUnixTimeSeconds((long)modifiedTime).LocalDateTime;

                _saveInfoLabel.Text = $"保存时间：{dateTime:yyyy-MM-dd HH:mm:ss}\n\n" +
                                     $"已读取陌生人：{saveData.ReadStrangers.Length}\n" +
                                     $"解锁连接：{saveData.UnlockedConnections.Length}";
            }

            if (_loadButton != null) _loadButton.Disabled = false;
            if (_deleteButton != null) _deleteButton.Disabled = false;
        }
        catch (Exception ex)
        {
            if (_saveInfoLabel != null)
            {
                _saveInfoLabel.Text = $"读取存档失败：{ex.Message}";
            }
        }
    }

    private void OnLoadPressed()
    {
        // 重新加载存档
        var gameState = GetNode<Core.GameState3D>("/root/GameState3D");
        gameState.Load();

        Visible = false;
        EmitSignal(SignalName.GameLoaded);
    }

    private void OnDeletePressed()
    {
        const string savePath = "user://sonder_save_3d.json";
        if (FileAccess.FileExists(savePath))
        {
            DirAccess.RemoveAbsolute(savePath);
            LoadSaveInfo();
        }
    }

    private void OnClosePressed()
    {
        Visible = false;
    }
}

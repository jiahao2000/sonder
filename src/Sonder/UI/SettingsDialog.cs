using Godot;

namespace Sonder.UI;

public partial class SettingsDialog : Control
{
    private Panel? _panel;
    private VBoxContainer? _container;
    private HSlider? _volumeSlider;
    private Label? _volumeLabel;
    private CheckBox? _fullscreenCheckbox;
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
            OffsetTop = -150,
            OffsetRight = 250,
            OffsetBottom = 150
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
        _container.AddThemeConstantOverride("separation", 20);
        _panel.AddChild(_container);

        // 标题
        var title = new Label
        {
            Text = "设置",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        title.AddThemeFontSizeOverride("font_size", 32);
        _container.AddChild(title);

        // 音量控制
        var volumeContainer = new VBoxContainer();
        volumeContainer.AddThemeConstantOverride("separation", 5);
        _container.AddChild(volumeContainer);

        _volumeLabel = new Label { Text = "音量：100%" };
        _volumeLabel.AddThemeFontSizeOverride("font_size", 18);
        volumeContainer.AddChild(_volumeLabel);

        _volumeSlider = new HSlider
        {
            MinValue = 0,
            MaxValue = 100,
            Value = 100,
            Step = 1
        };
        _volumeSlider.ValueChanged += OnVolumeChanged;
        volumeContainer.AddChild(_volumeSlider);

        // 全屏切换
        _fullscreenCheckbox = new CheckBox
        {
            Text = "全屏模式",
            ButtonPressed = DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Fullscreen
        };
        _fullscreenCheckbox.AddThemeFontSizeOverride("font_size", 18);
        _fullscreenCheckbox.Toggled += OnFullscreenToggled;
        _container.AddChild(_fullscreenCheckbox);

        // 关闭按钮
        _closeButton = new Button { Text = "关闭" };
        _closeButton.Pressed += OnClosePressed;
        _container.AddChild(_closeButton);

        // 加载设置
        LoadSettings();
    }

    public void Open()
    {
        Visible = true;
    }

    private void OnVolumeChanged(double value)
    {
        if (_volumeLabel != null)
        {
            _volumeLabel.Text = $"音量：{(int)value}%";
        }

        // 设置主音量
        var volumeDb = (float)value / 100.0f;
        volumeDb = volumeDb > 0 ? Mathf.LinearToDb(volumeDb) : -80.0f;
        AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Master"), volumeDb);

        SaveSettings();
    }

    private void OnFullscreenToggled(bool toggled)
    {
        if (toggled)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
        }
        else
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
        }

        SaveSettings();
    }

    private void OnClosePressed()
    {
        Visible = false;
    }

    private void SaveSettings()
    {
        var config = new ConfigFile();
        config.SetValue("audio", "volume", _volumeSlider?.Value ?? 100);
        config.SetValue("display", "fullscreen", _fullscreenCheckbox?.ButtonPressed ?? false);
        config.Save("user://settings.cfg");
    }

    private void LoadSettings()
    {
        var config = new ConfigFile();
        var err = config.Load("user://settings.cfg");

        if (err == Error.Ok)
        {
            var volume = (double)config.GetValue("audio", "volume", 100.0);
            var fullscreen = (bool)config.GetValue("display", "fullscreen", false);

            if (_volumeSlider != null)
            {
                _volumeSlider.Value = volume;
            }

            if (_fullscreenCheckbox != null)
            {
                _fullscreenCheckbox.ButtonPressed = fullscreen;
            }

            // 应用设置
            OnVolumeChanged(volume);
            if (fullscreen)
            {
                DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
            }
        }
    }
}

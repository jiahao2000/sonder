using Godot;
using Sonder.Core;

namespace Sonder.UI;

/// <summary>
/// 保存与读取（规格 4.9 / 图稿 08）：
/// 统一使用"记忆"命名。一个只读自动记忆栏位 + 五个手动栏位；
/// 覆盖已有栏位二次确认；保存成功用页角通知（由 Main3D 监听信号显示）。
/// </summary>
public partial class SaveLoadDialog : Control
{
    [Signal] public delegate void SaveCompletedEventHandler(int slot);
    [Signal] public delegate void LoadCompletedEventHandler(int slot);

    private Label _titleLabel = null!;
    private Label _subtitleLabel = null!;
    private VBoxContainer _slotsContainer = null!;
    private ConfirmationDialog _overwriteConfirm = null!;
    private int _pendingOverwriteSlot = -1;

    private bool _isSaveMode = true;

    public override void _Ready()
    {
        AnchorRight = 1.0f;
        AnchorBottom = 1.0f;
        Visible = false;
        MouseFilter = MouseFilterEnum.Stop;
        ProcessMode = ProcessModeEnum.Always;

        var background = new ColorRect
        {
            Color = SonderTheme.OverlayDark,
            AnchorRight = 1.0f,
            AnchorBottom = 1.0f
        };
        AddChild(background);

        var panel = new Panel
        {
            AnchorLeft = 0.5f,
            AnchorTop = 0.5f,
            AnchorRight = 0.5f,
            AnchorBottom = 0.5f,
            OffsetLeft = -300,
            OffsetTop = -320,
            OffsetRight = 300,
            OffsetBottom = 320,
            GrowHorizontal = GrowDirection.Both,
            GrowVertical = GrowDirection.Both
        };
        panel.AddThemeStyleboxOverride("panel", SonderTheme.CreatePaperPanel());
        AddChild(panel);

        var layout = new VBoxContainer
        {
            AnchorRight = 1.0f,
            AnchorBottom = 1.0f,
            OffsetLeft = SonderTheme.SpacingLarge,
            OffsetTop = SonderTheme.SpacingLarge,
            OffsetRight = -SonderTheme.SpacingLarge,
            OffsetBottom = -SonderTheme.SpacingLarge
        };
        layout.AddThemeConstantOverride("separation", (int)SonderTheme.SpacingMedium);
        panel.AddChild(layout);

        _titleLabel = new Label { Text = "保存记忆" };
        SonderTheme.ApplyToLabel(_titleLabel, SonderTheme.FontSizeHeading);
        layout.AddChild(_titleLabel);

        _subtitleLabel = new Label();
        SonderTheme.ApplyToLabel(_subtitleLabel, SonderTheme.FontSizeSmall, SonderTheme.TextSecondary);
        layout.AddChild(_subtitleLabel);

        var scroll = new ScrollContainer
        {
            SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled
        };
        layout.AddChild(scroll);

        _slotsContainer = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _slotsContainer.AddThemeConstantOverride("separation", (int)SonderTheme.SpacingSmall);
        scroll.AddChild(_slotsContainer);

        var closeButton = new Button { Text = "合上" };
        SonderTheme.ApplyToButton(closeButton, SonderTheme.FontSizeBody);
        closeButton.Pressed += () => Visible = false;
        layout.AddChild(closeButton);

        _overwriteConfirm = new ConfirmationDialog
        {
            Title = "确认",
            DialogText = "这个栏位已有一段记忆。覆盖它吗？",
            OkButtonText = "覆盖",
            CancelButtonText = "保留原有记忆"
        };
        _overwriteConfirm.Confirmed += OnOverwriteConfirmed;
        AddChild(_overwriteConfirm);
    }

    public void OpenSaveDialog()
    {
        _isSaveMode = true;
        _titleLabel.Text = "保存记忆";
        _subtitleLabel.Text = "把此刻保存进一个栏位（自动记忆不可手动覆盖）";
        RefreshSlots();
        Visible = true;
    }

    public void OpenLoadDialog()
    {
        _isSaveMode = false;
        _titleLabel.Text = "读取记忆";
        _subtitleLabel.Text = "回到之前留下的某一刻";
        RefreshSlots();
        Visible = true;
    }

    private void RefreshSlots()
    {
        foreach (var child in _slotsContainer.GetChildren())
        {
            _slotsContainer.RemoveChild(child);
            child.QueueFree();
        }

        var saveManager = GetNodeOrNull<SaveManager>("/root/SaveManager");

        // 自动记忆栏位（只读）
        var autoInfo = saveManager?.GetAutoSaveInfo();
        _slotsContainer.AddChild(CreateSlotEntry(
            "自动记忆", autoInfo,
            disabled: _isSaveMode || autoInfo == null,
            onPressed: () => LoadAuto()));

        // 五个手动记忆栏位
        for (int i = 0; i < 5; i++)
        {
            var slot = i;
            var info = saveManager?.GetSaveInfo(slot);
            _slotsContainer.AddChild(CreateSlotEntry(
                $"记忆栏位 {slot + 1}", info,
                disabled: !_isSaveMode && info == null,
                onPressed: () => OnSlotPressed(slot, info != null)));
        }
    }

    /// <summary>栏位条目：橘色标题 + 摘要 + 铅笔分隔线（图稿 08 右列）。</summary>
    private Control CreateSlotEntry(string title, SaveInfo? info, bool disabled, System.Action onPressed)
    {
        var button = new Button
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            Disabled = disabled,
            CustomMinimumSize = new Vector2(0, 74)
        };
        button.AddThemeStyleboxOverride("normal", SonderTheme.CreateButtonNormal());
        button.AddThemeStyleboxOverride("hover", SonderTheme.CreateButtonHover());
        button.AddThemeStyleboxOverride("pressed", SonderTheme.CreateButtonPressed());
        button.AddThemeStyleboxOverride("disabled", SonderTheme.CreateButtonDisabled());
        button.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());
        button.Pressed += () => onPressed();

        var content = new VBoxContainer
        {
            AnchorRight = 1.0f,
            AnchorBottom = 1.0f,
            OffsetLeft = SonderTheme.SpacingSmall,
            OffsetTop = 6,
            OffsetRight = -SonderTheme.SpacingSmall,
            MouseFilter = MouseFilterEnum.Ignore
        };
        content.AddThemeConstantOverride("separation", 2);
        button.AddChild(content);

        var titleLabel = new Label { Text = title, MouseFilter = MouseFilterEnum.Ignore };
        SonderTheme.ApplyToLabel(titleLabel, SonderTheme.FontSizeBody,
            disabled ? SonderTheme.TextDisabled : SonderTheme.AccentWarmOrange);
        content.AddChild(titleLabel);

        var summary = new Label
        {
            Text = info != null
                ? $"{SonderTheme.SceneDisplayName(info.SceneId)} · {(int)(info.PlayTime / 60)} 分钟 · {info.SaveTime.Replace('T', ' ')}"
                : "尚未留下记忆",
            MouseFilter = MouseFilterEnum.Ignore
        };
        SonderTheme.ApplyToLabel(summary, SonderTheme.FontSizeSmall,
            info != null ? SonderTheme.TextSecondary : SonderTheme.TextDisabled);
        content.AddChild(summary);

        var separator = new HSeparator { MouseFilter = MouseFilterEnum.Ignore };
        separator.AddThemeStyleboxOverride("separator", new StyleBoxLine
        {
            Color = new Color(SonderTheme.PencilLine.R, SonderTheme.PencilLine.G, SonderTheme.PencilLine.B, 0.25f)
        });
        content.AddChild(separator);

        return button;
    }

    private void OnSlotPressed(int slot, bool occupied)
    {
        if (_isSaveMode)
        {
            if (occupied)
            {
                // 覆盖已有栏位需要二次确认（规格 4.9）
                _pendingOverwriteSlot = slot;
                _overwriteConfirm.PopupCentered();
            }
            else
            {
                SaveTo(slot);
            }
        }
        else
        {
            LoadFrom(slot);
        }
    }

    private void OnOverwriteConfirmed()
    {
        if (_pendingOverwriteSlot >= 0)
        {
            SaveTo(_pendingOverwriteSlot);
            _pendingOverwriteSlot = -1;
        }
    }

    private void SaveTo(int slot)
    {
        var gameState = GetNodeOrNull<GameState3D>("/root/GameState3D");
        if (gameState == null)
        {
            return;
        }

        gameState.SaveToSlot(slot);
        EmitSignal(SignalName.SaveCompleted, slot);
        RefreshSlots();
        Visible = false;
    }

    private void LoadFrom(int slot)
    {
        var gameState = GetNodeOrNull<GameState3D>("/root/GameState3D");
        if (gameState == null)
        {
            return;
        }

        gameState.LoadFromSlot(slot);
        EmitSignal(SignalName.LoadCompleted, slot);
        GetTree().Paused = false;
        Visible = false;
        GetTree().ChangeSceneToFile("res://scenes/main_3d.tscn");
    }

    private void LoadAuto()
    {
        var gameState = GetNodeOrNull<GameState3D>("/root/GameState3D");
        if (gameState == null)
        {
            return;
        }

        gameState.LoadAutoSave();
        EmitSignal(SignalName.LoadCompleted, -1);
        GetTree().Paused = false;
        Visible = false;
        GetTree().ChangeSceneToFile("res://scenes/main_3d.tscn");
    }

    public override void _Input(InputEvent @event)
    {
        if (Visible && @event.IsActionPressed("ui_cancel"))
        {
            Visible = false;
            GetViewport().SetInputAsHandled();
        }
    }
}

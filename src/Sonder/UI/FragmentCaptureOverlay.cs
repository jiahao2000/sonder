using Godot;
using Sonder.Content;
using System.Collections.Generic;

namespace Sonder.UI;

/// <summary>
/// 碎片捕捉层（规格 4.3 / 图稿 03）：
/// 碎片以圆形纸片围绕人物散布，点击捕捉；全部捕捉后进入编排板。
/// Esc 暂时退出时保留已捕捉进度。
/// </summary>
public partial class FragmentCaptureOverlay : Control
{
    [Signal] public delegate void CaptureCompleteEventHandler(string strangerId);

    private StrangerData? _currentStranger;
    private readonly HashSet<string> _captured = new();
    private ColorRect _dim = null!;
    private Control _chipLayer = null!;
    private Label _counter = null!;
    private int _pendingCaptures;

    private const float ChipDiameter = 150f;

    // 围绕画面中人物的屏幕空间布局（锚点比例，对应图稿 03 的散布感）
    private static readonly Vector2[] ChipAnchors =
    {
        new(0.52f, 0.20f),
        new(0.82f, 0.42f),
        new(0.25f, 0.36f),
        new(0.68f, 0.74f),
        new(0.33f, 0.76f),
        new(0.88f, 0.68f)
    };

    public override void _Ready()
    {
        AnchorRight = 1.0f;
        AnchorBottom = 1.0f;
        Visible = false;
        MouseFilter = MouseFilterEnum.Stop;

        // 环境轻微变暗（模拟降饱和，背景仍可辨认）
        _dim = new ColorRect
        {
            Color = new Color(0.05f, 0.06f, 0.08f, 0.35f),
            AnchorRight = 1.0f,
            AnchorBottom = 1.0f,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AddChild(_dim);

        _chipLayer = new Control
        {
            AnchorRight = 1.0f,
            AnchorBottom = 1.0f,
            MouseFilter = MouseFilterEnum.Pass
        };
        AddChild(_chipLayer);

        // 左下角计数（图稿 03："已听见 · 2 / 5"）
        _counter = new Label
        {
            AnchorLeft = 0f,
            AnchorTop = 1f,
            AnchorRight = 0f,
            AnchorBottom = 1f,
            OffsetLeft = 36,
            OffsetTop = -56,
            GrowVertical = GrowDirection.Begin
        };
        SonderTheme.ApplyToLabel(_counter, SonderTheme.FontSizeBody, new Color(0.93f, 0.92f, 0.88f));
        AddChild(_counter);
    }

    public void Open(StrangerData stranger)
    {
        if (Visible)
        {
            return; // 忽略重复 Open
        }

        // 换人时清空进度；同一个人保留（Esc 暂退后回来继续）
        if (_currentStranger?.Id != stranger.Id)
        {
            _captured.Clear();
        }
        _currentStranger = stranger;

        // 全部已捕捉：直接进入编排板
        if (_captured.Count == stranger.Fragments.Count)
        {
            EmitSignal(SignalName.CaptureComplete, stranger.Id);
            return;
        }

        Visible = true;
        _pendingCaptures = 0;
        RebuildChips();
        UpdateCounter();
    }

    public void Close()
    {
        Visible = false;
    }

    private void RebuildChips()
    {
        foreach (var child in _chipLayer.GetChildren())
        {
            child.QueueFree();
        }

        if (_currentStranger == null)
        {
            return;
        }

        for (int i = 0; i < _currentStranger.Fragments.Count; i++)
        {
            var fragment = _currentStranger.Fragments[i];
            if (_captured.Contains(fragment.Id))
            {
                continue;
            }

            var anchor = ChipAnchors[i % ChipAnchors.Length];
            _chipLayer.AddChild(CreateChip(fragment, anchor));
        }
    }

    private Control CreateChip(FragmentData fragment, Vector2 anchor)
    {
        var half = ChipDiameter / 2f;
        var chip = new Button
        {
            AnchorLeft = anchor.X,
            AnchorRight = anchor.X,
            AnchorTop = anchor.Y,
            AnchorBottom = anchor.Y,
            OffsetLeft = -half,
            OffsetRight = half,
            OffsetTop = -half,
            OffsetBottom = half,
            GrowHorizontal = GrowDirection.Both,
            GrowVertical = GrowDirection.Both
        };
        chip.AddThemeStyleboxOverride("normal", SonderTheme.CreateCircleChip(ChipDiameter));
        chip.AddThemeStyleboxOverride("hover", SonderTheme.CreateCircleChip(ChipDiameter, selected: true));
        chip.AddThemeStyleboxOverride("pressed", SonderTheme.CreateCircleChip(ChipDiameter, selected: true));
        chip.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());

        var center = new CenterContainer
        {
            AnchorRight = 1.0f,
            AnchorBottom = 1.0f,
            MouseFilter = MouseFilterEnum.Ignore
        };
        chip.AddChild(center);

        var content = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        content.AddThemeConstantOverride("separation", 4);
        center.AddChild(content);

        var typeLabel = new Label
        {
            Text = SonderTheme.FragmentTypeName(fragment.Type),
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        SonderTheme.ApplyToLabel(typeLabel, SonderTheme.FontSizeCaption, SonderTheme.AccentWarmOrange);
        content.AddChild(typeLabel);

        var textLabel = new Label
        {
            Text = fragment.Text,
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(ChipDiameter - 36, 0)
        };
        SonderTheme.ApplyToLabel(textLabel, SonderTheme.FontSizeCaption, SonderTheme.TextPrimary);
        content.AddChild(textLabel);

        chip.Pressed += () => OnChipPressed(chip, fragment.Id);
        return chip;
    }

    private void OnChipPressed(Control chip, string fragmentId)
    {
        if (_currentStranger == null || _captured.Contains(fragmentId))
        {
            return;
        }

        _captured.Add(fragmentId);
        UpdateCounter();

        // 纸片飞向页角并溶解
        chip.MouseFilter = MouseFilterEnum.Ignore;
        _pendingCaptures++;
        var target = new Vector2(60, GetViewportRect().Size.Y - 80);
        var tween = CreateTween().SetParallel();
        tween.TweenProperty(chip, "global_position", target, 0.35f)
            .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.In);
        tween.TweenProperty(chip, "modulate:a", 0f, 0.35f);
        tween.Chain().TweenCallback(Callable.From(() => OnCaptureAnimationDone(chip)));
    }

    private void OnCaptureAnimationDone(Control chip)
    {
        chip.QueueFree();
        _pendingCaptures--;

        if (_currentStranger != null && _captured.Count == _currentStranger.Fragments.Count && _pendingCaptures <= 0)
        {
            Visible = false;
            EmitSignal(SignalName.CaptureComplete, _currentStranger.Id);
        }
    }

    private void UpdateCounter()
    {
        if (_currentStranger != null)
        {
            _counter.Text = $"已听见 · {_captured.Count} / {_currentStranger.Fragments.Count}";
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        // Esc 暂时退出，进度保留（规格 4.3）
        if (Visible && @event.IsActionPressed("ui_cancel"))
        {
            Close();
            GetViewport().SetInputAsHandled();
        }
    }
}

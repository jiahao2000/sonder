using Godot;

namespace Sonder.UI;

/// <summary>
/// 页角轻量通知（规格 4.9 / 4.5）：右上角短暂浮现的纸条，不阻断操作。
/// </summary>
public partial class ToastNotice : Control
{
    private PanelContainer? _chip;

    public override void _Ready()
    {
        AnchorRight = 1.0f;
        AnchorBottom = 1.0f;
        MouseFilter = MouseFilterEnum.Ignore;
        ProcessMode = ProcessModeEnum.Always;
    }

    public void Show(string text)
    {
        _chip?.QueueFree();

        _chip = new PanelContainer
        {
            AnchorLeft = 1f,
            AnchorRight = 1f,
            OffsetLeft = -420,
            OffsetRight = -28,
            OffsetTop = 28,
            GrowHorizontal = GrowDirection.Begin,
            MouseFilter = MouseFilterEnum.Ignore,
            Modulate = new Color(1, 1, 1, 0)
        };

        var style = new StyleBoxFlat
        {
            BgColor = SonderTheme.PaperBackground,
            BorderColor = new Color(SonderTheme.PencilLine.R, SonderTheme.PencilLine.G, SonderTheme.PencilLine.B, 0.3f),
            CornerRadiusTopLeft = SonderTheme.CornerRadiusMedium,
            CornerRadiusTopRight = SonderTheme.CornerRadiusMedium,
            CornerRadiusBottomLeft = SonderTheme.CornerRadiusMedium,
            CornerRadiusBottomRight = SonderTheme.CornerRadiusMedium,
            ContentMarginLeft = SonderTheme.SpacingMedium,
            ContentMarginRight = SonderTheme.SpacingMedium,
            ContentMarginTop = SonderTheme.SpacingSmall,
            ContentMarginBottom = SonderTheme.SpacingSmall
        };
        style.SetBorderWidthAll(1);
        _chip.AddThemeStyleboxOverride("panel", style);

        var label = new Label
        {
            Text = text,
            HorizontalAlignment = HorizontalAlignment.Right,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        SonderTheme.ApplyToLabel(label, SonderTheme.FontSizeSmall, SonderTheme.TextPrimary);
        _chip.AddChild(label);
        AddChild(_chip);

        var chip = _chip;
        var tween = CreateTween();
        tween.TweenProperty(chip, "modulate:a", 1f, SonderTheme.AnimationNormal);
        tween.TweenInterval(2.4f);
        tween.TweenProperty(chip, "modulate:a", 0f, SonderTheme.AnimationSlow);
        tween.TweenCallback(Callable.From(chip.QueueFree));
    }
}

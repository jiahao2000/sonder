using Godot;
using Sonder.UI;

namespace Sonder.Interaction;

/// <summary>
/// 世界交互提示：视线下方的小型纸片，键帽 + 一句话（规格 4.2）。
/// 只负责展示文案，不读取剧情数据。
/// </summary>
public partial class InteractionPrompt : Control
{
    private PanelContainer _chip = null!;
    private Label _textLabel = null!;
    private Tween? _tween;

    public override void _Ready()
    {
        // 全屏透明容器，纸片锚定在底部中央偏上
        AnchorRight = 1.0f;
        AnchorBottom = 1.0f;
        MouseFilter = MouseFilterEnum.Ignore;

        _chip = new PanelContainer
        {
            AnchorLeft = 0.5f,
            AnchorRight = 0.5f,
            AnchorTop = 0.82f,
            AnchorBottom = 0.82f,
            GrowHorizontal = GrowDirection.Both,
            GrowVertical = GrowDirection.Both,
            MouseFilter = MouseFilterEnum.Ignore,
            Modulate = new Color(1, 1, 1, 0)
        };

        var paperStyle = new StyleBoxFlat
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
        paperStyle.SetBorderWidthAll(1);
        _chip.AddThemeStyleboxOverride("panel", paperStyle);
        AddChild(_chip);

        var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", (int)SonderTheme.SpacingMedium);
        _chip.AddChild(row);

        row.AddChild(SonderTheme.CreateKeycap("E"));

        _textLabel = new Label { VerticalAlignment = VerticalAlignment.Center };
        SonderTheme.ApplyToLabel(_textLabel, SonderTheme.FontSizeBody);
        row.AddChild(_textLabel);
    }

    public void ShowPrompt(string text)
    {
        _textLabel.Text = text;
        Visible = true;
        FadeTo(1f);
    }

    public void HidePrompt()
    {
        FadeTo(0f);
    }

    private void FadeTo(float alpha)
    {
        _tween?.Kill();
        _tween = CreateTween();
        _tween.TweenProperty(_chip, "modulate:a", alpha, SonderTheme.AnimationNormal);
    }
}

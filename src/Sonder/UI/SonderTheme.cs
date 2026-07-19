using Godot;

namespace Sonder.UI;

/// <summary>
/// Sonder 游戏的视觉主题系统
/// 基于"漂浮绘本页"设计理念
/// </summary>
public static class SonderTheme
{
    // ========== 颜色系统 ==========

    /// <summary>米白色纸页背景 (90-96% 不透明度)</summary>
    public static readonly Color PaperBackground = new Color(0.96f, 0.94f, 0.92f, 0.95f);

    /// <summary>深色纸页背景（用于主菜单等需要更强对比的场景）</summary>
    public static readonly Color PaperBackgroundDark = new Color(0.92f, 0.90f, 0.88f, 0.96f);

    /// <summary>暖橘色强调色（交互、悬停、选中）</summary>
    public static readonly Color AccentWarmOrange = new Color(0.95f, 0.65f, 0.35f, 1.0f);

    /// <summary>深灰色主要文本</summary>
    public static readonly Color TextPrimary = new Color(0.15f, 0.15f, 0.15f, 1.0f);

    /// <summary>中灰色次要文本</summary>
    public static readonly Color TextSecondary = new Color(0.4f, 0.4f, 0.4f, 1.0f);

    /// <summary>浅灰色禁用文本</summary>
    public static readonly Color TextDisabled = new Color(0.6f, 0.6f, 0.6f, 1.0f);

    /// <summary>铅笔线条颜色</summary>
    public static readonly Color PencilLine = new Color(0.25f, 0.25f, 0.25f, 0.8f);

    /// <summary>半透明遮罩（用于暂停背景等）</summary>
    public static readonly Color OverlayDark = new Color(0, 0, 0, 0.5f);

    /// <summary>星图深夜蓝绿画布</summary>
    public static readonly Color NightCanvas = new Color(0.13f, 0.24f, 0.28f, 1.0f);

    /// <summary>星点暖米白光</summary>
    public static readonly Color StarGlow = new Color(0.96f, 0.92f, 0.78f, 1.0f);

    /// <summary>星图上的次要文字（浅色）</summary>
    public static readonly Color TextOnNight = new Color(0.85f, 0.88f, 0.86f, 1.0f);

    /// <summary>错误反馈：灰褐褪色铅笔线（规格禁止刺眼红色）</summary>
    public static readonly Color FadedLine = new Color(0.55f, 0.5f, 0.44f, 0.9f);

    // ========== 字体大小 ==========

    public const int FontSizeTitle = 48;        // 大标题（如"SONDER"）
    public const int FontSizeHeading = 32;      // 章节标题
    public const int FontSizeBody = 20;         // 正文按钮
    public const int FontSizeSmall = 16;        // 小字说明
    public const int FontSizeCaption = 14;      // 提示文本

    // ========== 间距系统 ==========

    public const float SpacingTiny = 4f;
    public const float SpacingSmall = 8f;
    public const float SpacingMedium = 16f;
    public const float SpacingLarge = 24f;
    public const float SpacingHuge = 40f;

    // ========== 圆角 ==========

    public const int CornerRadiusSmall = 4;
    public const int CornerRadiusMedium = 8;
    public const int CornerRadiusLarge = 12;

    // ========== 动画时长 ==========

    public const float AnimationFast = 0.15f;       // 快速交互反馈
    public const float AnimationNormal = 0.25f;     // 标准过渡
    public const float AnimationSlow = 0.4f;        // 缓慢浮现

    // ========== 样式创建方法 ==========

    /// <summary>创建纸页面板样式</summary>
    public static StyleBoxFlat CreatePaperPanel(bool darker = false)
    {
        var style = new StyleBoxFlat
        {
            BgColor = darker ? PaperBackgroundDark : PaperBackground,
            BorderColor = PencilLine,
            CornerRadiusTopLeft = CornerRadiusMedium,
            CornerRadiusTopRight = CornerRadiusMedium,
            CornerRadiusBottomLeft = CornerRadiusMedium,
            CornerRadiusBottomRight = CornerRadiusMedium,
            ContentMarginLeft = SpacingLarge,
            ContentMarginTop = SpacingLarge,
            ContentMarginRight = SpacingLarge,
            ContentMarginBottom = SpacingLarge
        };
        style.SetBorderWidthAll(1);
        return style;
    }

    /// <summary>创建按钮普通状态样式</summary>
    public static StyleBoxFlat CreateButtonNormal()
    {
        var style = new StyleBoxFlat
        {
            BgColor = new Color(1, 1, 1, 0), // 完全透明背景
            BorderColor = new Color(1, 1, 1, 0),
            ContentMarginLeft = SpacingMedium,
            ContentMarginTop = SpacingSmall,
            ContentMarginRight = SpacingMedium,
            ContentMarginBottom = SpacingSmall
        };
        return style;
    }

    /// <summary>创建按钮悬停状态样式：无盒框，仅暖橘铅笔下划线（规格 4.1）</summary>
    public static StyleBoxFlat CreateButtonHover()
    {
        var style = new StyleBoxFlat
        {
            BgColor = new Color(1, 1, 1, 0),
            BorderColor = AccentWarmOrange,
            ContentMarginLeft = SpacingMedium,
            ContentMarginTop = SpacingSmall,
            ContentMarginRight = SpacingMedium,
            ContentMarginBottom = SpacingSmall
        };
        style.SetBorderWidthAll(0);
        style.BorderWidthBottom = 2;
        return style;
    }

    /// <summary>创建按钮按下状态样式</summary>
    public static StyleBoxFlat CreateButtonPressed()
    {
        var style = CreateButtonHover();
        style.BorderWidthBottom = 2;
        style.BorderColor = new Color(AccentWarmOrange.R, AccentWarmOrange.G, AccentWarmOrange.B, 0.7f);
        return style;
    }

    /// <summary>创建按钮禁用状态样式</summary>
    public static StyleBoxFlat CreateButtonDisabled()
    {
        var style = new StyleBoxFlat
        {
            BgColor = new Color(1, 1, 1, 0),
            BorderColor = new Color(1, 1, 1, 0),
            ContentMarginLeft = SpacingMedium,
            ContentMarginTop = SpacingSmall,
            ContentMarginRight = SpacingMedium,
            ContentMarginBottom = SpacingSmall
        };
        return style;
    }

    /// <summary>创建输入框样式</summary>
    public static StyleBoxFlat CreateLineEdit()
    {
        var style = new StyleBoxFlat
        {
            BgColor = new Color(1, 1, 1, 0.5f),
            BorderColor = PencilLine,
            CornerRadiusTopLeft = CornerRadiusSmall,
            CornerRadiusTopRight = CornerRadiusSmall,
            CornerRadiusBottomLeft = CornerRadiusSmall,
            CornerRadiusBottomRight = CornerRadiusSmall,
            ContentMarginLeft = SpacingMedium,
            ContentMarginTop = SpacingSmall,
            ContentMarginRight = SpacingMedium,
            ContentMarginBottom = SpacingSmall
        };
        style.SetBorderWidthAll(1);
        return style;
    }

    /// <summary>应用主题到按钮</summary>
    public static void ApplyToButton(Button button, int fontSize = FontSizeBody)
    {
        button.AddThemeStyleboxOverride("normal", CreateButtonNormal());
        button.AddThemeStyleboxOverride("hover", CreateButtonHover());
        button.AddThemeStyleboxOverride("pressed", CreateButtonPressed());
        button.AddThemeStyleboxOverride("disabled", CreateButtonDisabled());
        button.AddThemeStyleboxOverride("focus", CreateButtonHover());

        button.AddThemeColorOverride("font_color", TextPrimary);
        button.AddThemeColorOverride("font_hover_color", AccentWarmOrange);
        button.AddThemeColorOverride("font_pressed_color", AccentWarmOrange);
        button.AddThemeColorOverride("font_focus_color", AccentWarmOrange);
        button.AddThemeColorOverride("font_disabled_color", TextDisabled);

        button.AddThemeFontSizeOverride("font_size", fontSize);
    }

    /// <summary>应用主题到标签</summary>
    public static void ApplyToLabel(Label label, int fontSize = FontSizeBody, Color? color = null)
    {
        label.AddThemeFontSizeOverride("font_size", fontSize);
        label.AddThemeColorOverride("font_color", color ?? TextPrimary);
    }

    /// <summary>创建圆形纸片样式（碎片节点、星点用）</summary>
    public static StyleBoxFlat CreateCircleChip(float diameter, bool selected = false)
    {
        var radius = (int)(diameter / 2f);
        var style = new StyleBoxFlat
        {
            BgColor = PaperBackground,
            BorderColor = selected ? AccentWarmOrange : new Color(PencilLine.R, PencilLine.G, PencilLine.B, 0.35f),
            CornerRadiusTopLeft = radius,
            CornerRadiusTopRight = radius,
            CornerRadiusBottomLeft = radius,
            CornerRadiusBottomRight = radius
        };
        style.SetBorderWidthAll(selected ? 3 : 1);
        return style;
    }

    /// <summary>创建键帽提示（如 E / Esc）</summary>
    public static Label CreateKeycap(string key)
    {
        var label = new Label
        {
            Text = key,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            CustomMinimumSize = new Vector2(30, 26)
        };
        label.AddThemeFontSizeOverride("font_size", FontSizeSmall);
        label.AddThemeColorOverride("font_color", AccentWarmOrange);

        var style = new StyleBoxFlat
        {
            BgColor = new Color(1, 1, 1, 0.9f),
            BorderColor = new Color(PencilLine.R, PencilLine.G, PencilLine.B, 0.5f),
            CornerRadiusTopLeft = 6,
            CornerRadiusTopRight = 6,
            CornerRadiusBottomLeft = 6,
            CornerRadiusBottomRight = 6,
            ContentMarginLeft = 8,
            ContentMarginRight = 8,
            ContentMarginTop = 2,
            ContentMarginBottom = 2
        };
        style.SetBorderWidthAll(1);
        label.AddThemeStyleboxOverride("normal", style);
        return label;
    }

    /// <summary>碎片类型的中文名</summary>
    public static string FragmentTypeName(string type) => type switch
    {
        "image" => "画面",
        "voice" => "心声",
        "object" => "物件",
        _ => "碎片"
    };

    /// <summary>场景的展示名称</summary>
    public static string SceneDisplayName(string sceneId) => sceneId switch
    {
        "subway_car" => "末班车 · 车厢",
        "convenience_store" => "地铁口 · 便利店",
        _ => sceneId
    };
}

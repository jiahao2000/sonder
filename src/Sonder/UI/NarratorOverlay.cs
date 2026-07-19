using Godot;

namespace Sonder.UI;

/// <summary>
/// 顿悟旁白层（规格 4.5 / 图稿 05）：
/// 背景加轻微暗色衬底，旁白居中逐字显示。
/// 单击先显示完整段落，再次单击进入下一段或结束。
/// </summary>
public partial class NarratorOverlay : Control
{
    [Signal] public delegate void DismissedEventHandler();

    private ColorRect _backdrop = null!;
    private Label _label = null!;
    private Label _continueHint = null!;

    private string[] _paragraphs = System.Array.Empty<string>();
    private int _paragraphIndex;
    private float _revealedChars;
    private float _charsPerSecond = 18f;
    private bool _paragraphComplete;

    public override void _Ready()
    {
        AnchorRight = 1.0f;
        AnchorBottom = 1.0f;
        Visible = false;
        MouseFilter = MouseFilterEnum.Stop;

        _backdrop = new ColorRect
        {
            Color = new Color(0.03f, 0.04f, 0.05f, 0.45f),
            AnchorRight = 1.0f,
            AnchorBottom = 1.0f,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AddChild(_backdrop);

        _label = new Label
        {
            AnchorLeft = 0.18f,
            AnchorRight = 0.82f,
            AnchorTop = 0.34f,
            AnchorBottom = 0.62f,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore
        };
        _label.AddThemeFontSizeOverride("font_size", 30);
        _label.AddThemeColorOverride("font_color", new Color(0.96f, 0.95f, 0.9f));
        _label.AddThemeConstantOverride("line_spacing", 12);
        // 轻微阴影保证复杂背景上的对比度
        _label.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.55f));
        _label.AddThemeConstantOverride("shadow_offset_x", 1);
        _label.AddThemeConstantOverride("shadow_offset_y", 2);
        AddChild(_label);

        _continueHint = new Label
        {
            Text = "点击任意处 · 继续",
            AnchorLeft = 0.5f,
            AnchorRight = 0.5f,
            AnchorTop = 0.92f,
            AnchorBottom = 0.92f,
            GrowHorizontal = GrowDirection.Both,
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore,
            Modulate = new Color(1, 1, 1, 0)
        };
        SonderTheme.ApplyToLabel(_continueHint, SonderTheme.FontSizeCaption, new Color(0.85f, 0.84f, 0.8f));
        AddChild(_continueHint);
    }

    public void Reveal(string text)
    {
        LoadTextSpeed();

        _paragraphs = text.Split('\n', System.StringSplitOptions.RemoveEmptyEntries);
        if (_paragraphs.Length == 0)
        {
            _paragraphs = new[] { text };
        }

        _paragraphIndex = 0;
        Visible = true;
        StartParagraph();
    }

    private void LoadTextSpeed()
    {
        var config = new ConfigFile();
        if (config.Load("user://settings.cfg") == Error.Ok)
        {
            // text_speed 1~3 → 每秒 10~34 字
            var speed = (double)config.GetValue("accessibility", "text_speed", 2.0);
            _charsPerSecond = 10f + (float)speed * 8f;
        }
    }

    private void StartParagraph()
    {
        _revealedChars = 0;
        _paragraphComplete = false;
        _label.Text = _paragraphs[_paragraphIndex];
        _label.VisibleCharacters = 0;
        _continueHint.Modulate = new Color(1, 1, 1, 0);
    }

    public override void _Process(double delta)
    {
        if (!Visible || _paragraphComplete)
        {
            return;
        }

        _revealedChars += (float)delta * _charsPerSecond;
        var total = _paragraphs[_paragraphIndex].Length;
        _label.VisibleCharacters = Mathf.Min((int)_revealedChars, total);

        if (_label.VisibleCharacters >= total)
        {
            CompleteParagraph();
        }
    }

    private void CompleteParagraph()
    {
        _paragraphComplete = true;
        _label.VisibleCharacters = -1;
        CreateTween().TweenProperty(_continueHint, "modulate:a", 1f, SonderTheme.AnimationNormal);
    }

    private void Advance()
    {
        if (!_paragraphComplete)
        {
            // 第一次点击：显示完整当前段落
            CompleteParagraph();
            return;
        }

        if (_paragraphIndex < _paragraphs.Length - 1)
        {
            _paragraphIndex++;
            StartParagraph();
        }
        else
        {
            Visible = false;
            EmitSignal(SignalName.Dismissed);
        }
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
        {
            Advance();
            AcceptEvent();
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        // 键盘 E / Enter 同样推进；Esc 不在此处理（留给暂停菜单）
        if (Visible && InputMap.HasAction("interact") && @event.IsActionPressed("interact"))
        {
            Advance();
            GetViewport().SetInputAsHandled();
        }
    }
}

using Godot;

namespace Sonder.UI;

/// <summary>
/// 情境准星（规格 2026-07-12 §4/§5）：
/// 只在自由探索时显示。近距态为淡米白虚线圆环，锁定态为暖橘圆环，
/// 交互成功播放一次对称四瓣星结确认，随后淡出或回落。
/// "呼吸圆环"只在出现与锁定时单次展开，不循环。
/// </summary>
public partial class CrosshairOverlay : Control
{
    public enum CrosshairState { Hidden, Near, Locked }

    private TextureRect _ring = null!;
    private Texture2D _nearTexture = null!;
    private Texture2D _lockedTexture = null!;
    private Texture2D _confirmedTexture = null!;

    private CrosshairState _state = CrosshairState.Hidden;
    private bool _confirming;
    private Tween? _tween;

    // 视觉尺寸（素材画布 32px）：近距约 18px，锁定约 26px
    private const float NearScale = 18f / 32f;
    private const float LockedScale = 26f / 32f;

    public override void _Ready()
    {
        AnchorRight = 1.0f;
        AnchorBottom = 1.0f;
        MouseFilter = MouseFilterEnum.Ignore;

        _nearTexture = GD.Load<Texture2D>("res://assets/ui/pointer-crosshair/crosshair-near.svg");
        _lockedTexture = GD.Load<Texture2D>("res://assets/ui/pointer-crosshair/crosshair-locked.svg");
        _confirmedTexture = GD.Load<Texture2D>("res://assets/ui/pointer-crosshair/crosshair-confirmed.svg");

        // 锚定视口中心 (0.5, 0.5)
        _ring = new TextureRect
        {
            Texture = _nearTexture,
            AnchorLeft = 0.5f,
            AnchorTop = 0.5f,
            AnchorRight = 0.5f,
            AnchorBottom = 0.5f,
            OffsetLeft = -16,
            OffsetTop = -16,
            OffsetRight = 16,
            OffsetBottom = 16,
            PivotOffset = new Vector2(16, 16),
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore,
            Modulate = new Color(1, 1, 1, 0),
            Scale = new Vector2(NearScale, NearScale)
        };
        AddChild(_ring);
    }

    public void SetState(CrosshairState state)
    {
        if (_state == state || _confirming)
        {
            return;
        }

        var previous = _state;
        _state = state;

        if (ReduceMotion())
        {
            // 减少动态效果：跳过展开，仅 80ms 淡入淡出
            ApplyStateInstant(state);
            return;
        }

        _tween?.Kill();
        _tween = CreateTween().SetParallel();

        switch (state)
        {
            case CrosshairState.Near when previous == CrosshairState.Hidden:
                // 隐藏 → 近距：180ms 淡入，由中心点展开为圆环
                _ring.Texture = _nearTexture;
                _ring.Scale = new Vector2(0.2f, 0.2f);
                _tween.TweenProperty(_ring, "modulate:a", 1f, 0.18f);
                _tween.TweenProperty(_ring, "scale", new Vector2(NearScale, NearScale), 0.18f)
                    .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
                break;

            case CrosshairState.Near:
                // 锁定 → 近距：120ms 缩小退回米白
                _ring.Texture = _nearTexture;
                _tween.TweenProperty(_ring, "modulate:a", 1f, 0.12f);
                _tween.TweenProperty(_ring, "scale", new Vector2(NearScale, NearScale), 0.12f);
                break;

            case CrosshairState.Locked:
                // 近距 → 锁定：120ms 放大转暖橘
                _ring.Texture = _lockedTexture;
                _tween.TweenProperty(_ring, "modulate:a", 1f, 0.12f);
                _tween.TweenProperty(_ring, "scale", new Vector2(LockedScale, LockedScale), 0.12f)
                    .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
                break;

            case CrosshairState.Hidden:
                // 近距 → 隐藏：150ms 淡出
                _tween.TweenProperty(_ring, "modulate:a", 0f, 0.15f);
                break;
        }
    }

    /// <summary>交互成功的一次性对称确认（规格 §5）。结束后按当前逻辑状态回落。</summary>
    public void PlayConfirmed()
    {
        if (_confirming)
        {
            return;
        }

        _confirming = true;
        _tween?.Kill();
        _tween = CreateTween();

        if (ReduceMotion())
        {
            _ring.Texture = _confirmedTexture;
            _ring.Scale = new Vector2(LockedScale, LockedScale);
            _ring.Modulate = Colors.White;
            _tween.TweenInterval(0.22f);
        }
        else
        {
            // 80ms 圆环闭合为实线 + 100ms 星结展开（用素材切换与缩放表达）
            _ring.Texture = _confirmedTexture;
            _ring.Modulate = Colors.White;
            _ring.Scale = new Vector2(LockedScale * 0.85f, LockedScale * 0.85f);
            _tween.TweenProperty(_ring, "scale", new Vector2(LockedScale, LockedScale), 0.18f)
                .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
            // 确认态保持 220ms
            _tween.TweenInterval(0.22f);
        }

        _tween.TweenCallback(Callable.From(() =>
        {
            _confirming = false;
            // 回落：强制重新应用当前逻辑状态
            var target = _state;
            _state = target == CrosshairState.Hidden ? CrosshairState.Near : CrosshairState.Hidden;
            SetState(target);
        }));
    }

    private void ApplyStateInstant(CrosshairState state)
    {
        _tween?.Kill();
        _tween = CreateTween();
        if (state == CrosshairState.Hidden)
        {
            _tween.TweenProperty(_ring, "modulate:a", 0f, 0.08f);
            return;
        }

        _ring.Texture = state == CrosshairState.Locked ? _lockedTexture : _nearTexture;
        _ring.Scale = state == CrosshairState.Locked
            ? new Vector2(LockedScale, LockedScale)
            : new Vector2(NearScale, NearScale);
        _tween.TweenProperty(_ring, "modulate:a", 1f, 0.08f);
    }

    private static bool ReduceMotion()
    {
        var config = new ConfigFile();
        return config.Load("user://settings.cfg") == Error.Ok
            && (bool)config.GetValue("accessibility", "reduce_motion", false);
    }
}

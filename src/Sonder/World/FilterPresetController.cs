using Godot;
using Sonder.Core;

namespace Sonder.World;

/// <summary>
/// 画面滤镜预设控制器（规格 4.8）：
/// 管理"雾光 / 暖忆 / 澄明"三套完整预设的解锁、剧情推荐与玩家覆盖。
/// 初始只开放雾光；暖忆随第一个故事完成解锁，澄明随跨人物连接解锁。
/// 玩家手动选择后覆盖剧情推荐；"跟随故事"恢复自动切换。
/// </summary>
public partial class FilterPresetController : Node
{
    [Signal] public delegate void PresetUnlockedEventHandler(int presetIndex);

    public const int PresetMist = 0;    // 雾光
    public const int PresetWarm = 1;    // 暖忆
    public const int PresetClear = 2;   // 澄明

    /// <summary>settings.cfg 中 visual_style = -1 表示"跟随故事"。</summary>
    public const int FollowStory = -1;

    public static readonly string[] PresetNames = { "雾光", "暖忆", "澄明" };

    public static readonly string[] UnlockHints =
    {
        "",
        "听完第一个人的故事后解锁",
        "在星图上找到人与人的交集后解锁"
    };

    private Environment? _environment;
    private GameProgress? _progress;
    private int _playerChoice = FollowStory;
    private float _brightness = 1.0f;
    private Tween? _transition;

    private sealed record Preset(
        Color Background,
        Color Ambient,
        float AmbientEnergy,
        float Saturation,
        float Contrast,
        float BrightnessBias);

    // 三套预设只改变透出的场景色彩，不换 UI 皮肤（规格 10）
    private static readonly Preset[] Presets =
    {
        // 雾光：夜行蓝灰，低饱和，一层薄雾般的柔光
        new(new Color(0.15f, 0.18f, 0.22f), new Color(0.4f, 0.42f, 0.47f), 1.0f, 0.82f, 0.98f, 1.0f),
        // 暖忆：偏暖的琥珀记忆色
        new(new Color(0.2f, 0.17f, 0.15f), new Color(0.52f, 0.45f, 0.38f), 1.15f, 0.92f, 1.02f, 1.05f),
        // 澄明：干净透亮，饱和与对比回归
        new(new Color(0.17f, 0.2f, 0.23f), new Color(0.5f, 0.51f, 0.54f), 1.25f, 1.05f, 1.06f, 1.1f)
    };

    public void Attach(Environment environment, GameProgress progress)
    {
        _environment = environment;
        _progress = progress;
        LoadFromConfig();
        ApplyActivePreset(immediate: true);
    }

    /// <summary>预设是否已随剧情解锁。</summary>
    public bool IsUnlocked(int presetIndex)
    {
        return presetIndex switch
        {
            PresetMist => true,
            PresetWarm => _progress?.ReadStrangerIds.Count > 0,
            PresetClear => _progress?.UnlockedConnectionIds.Count > 0,
            _ => false
        };
    }

    /// <summary>剧情当前推荐的滤镜：取已解锁的最高档。</summary>
    public int StoryRecommendation()
    {
        if (IsUnlocked(PresetClear)) return PresetClear;
        if (IsUnlocked(PresetWarm)) return PresetWarm;
        return PresetMist;
    }

    /// <summary>玩家选择：-1 表示跟随故事，否则为手动覆盖的预设下标。</summary>
    public int PlayerChoice => _playerChoice;

    /// <summary>当前实际生效的预设。</summary>
    public int ActivePreset =>
        _playerChoice != FollowStory && IsUnlocked(_playerChoice)
            ? _playerChoice
            : StoryRecommendation();

    public void SetPlayerChoice(int choice)
    {
        if (choice != FollowStory && !IsUnlocked(choice))
        {
            return;
        }

        _playerChoice = choice;
        SaveToConfig();
        ApplyActivePreset(immediate: false);
    }

    public void SetBrightness(float brightness)
    {
        _brightness = Mathf.Clamp(brightness, 0.5f, 1.5f);
        ApplyActivePreset(immediate: true);
    }

    /// <summary>
    /// 剧情推进后调用：重新应用（跟随故事时自动切换），
    /// 并对新解锁的预设发出一次性通知。
    /// </summary>
    public void OnProgressChanged()
    {
        var config = new ConfigFile();
        config.Load("user://settings.cfg");

        for (int i = PresetWarm; i <= PresetClear; i++)
        {
            if (!IsUnlocked(i))
            {
                continue;
            }

            var key = $"unlock_notified_{i}";
            if (!(bool)config.GetValue("filters", key, false))
            {
                config.SetValue("filters", key, true);
                config.Save("user://settings.cfg");
                EmitSignal(SignalName.PresetUnlocked, i);
            }
        }

        ApplyActivePreset(immediate: false);
    }

    private void ApplyActivePreset(bool immediate)
    {
        if (_environment == null)
        {
            return;
        }

        var preset = Presets[ActivePreset];
        _environment.AdjustmentEnabled = true;

        _transition?.Kill();
        if (immediate || IsReduceMotion())
        {
            _environment.BackgroundColor = preset.Background;
            _environment.AmbientLightColor = preset.Ambient;
            _environment.AmbientLightEnergy = preset.AmbientEnergy;
            _environment.AdjustmentSaturation = preset.Saturation;
            _environment.AdjustmentContrast = preset.Contrast;
            _environment.AdjustmentBrightness = preset.BrightnessBias * _brightness;
            return;
        }

        // 滤镜切换用缓慢过渡（规格 4.8：设置改动即时预览，过渡柔和）
        _transition = CreateTween().SetParallel();
        _transition.TweenProperty(_environment, "background_color", preset.Background, 0.8f);
        _transition.TweenProperty(_environment, "ambient_light_color", preset.Ambient, 0.8f);
        _transition.TweenProperty(_environment, "ambient_light_energy", preset.AmbientEnergy, 0.8f);
        _transition.TweenProperty(_environment, "adjustment_saturation", preset.Saturation, 0.8f);
        _transition.TweenProperty(_environment, "adjustment_contrast", preset.Contrast, 0.8f);
        _transition.TweenProperty(_environment, "adjustment_brightness", preset.BrightnessBias * _brightness, 0.8f);
    }

    private static bool IsReduceMotion()
    {
        var config = new ConfigFile();
        return config.Load("user://settings.cfg") == Error.Ok
            && (bool)config.GetValue("accessibility", "reduce_motion", false);
    }

    private void LoadFromConfig()
    {
        var config = new ConfigFile();
        if (config.Load("user://settings.cfg") != Error.Ok)
        {
            return;
        }

        _playerChoice = (int)config.GetValue("display", "visual_style", FollowStory);
        _brightness = (float)(double)config.GetValue("display", "brightness", 1.0);
    }

    private void SaveToConfig()
    {
        var config = new ConfigFile();
        config.Load("user://settings.cfg");
        config.SetValue("display", "visual_style", _playerChoice);
        config.SetValue("display", "brightness", (double)_brightness);
        config.Save("user://settings.cfg");
    }
}

using Godot;

namespace Sonder.Audio;

public partial class MusicManager : Node
{
    private AudioStreamPlayer? _musicPlayer;
    private AudioStreamGeneratorPlayback? _playback;
    private const string MusicBusName = "Music";

    private float _phase = 0.0f;
    private float _time = 0.0f;
    private const int SampleRate = 44100;

    // 简单的和弦进行 (C大调: C - Am - F - G)
    private readonly float[] _chordProgression = new float[]
    {
        261.63f, // C4
        220.00f, // A3
        174.61f, // F3
        196.00f  // G3
    };

    private int _currentChord = 0;
    private float _chordDuration = 4.0f; // 每个和弦持续4秒
    private float _chordTimer = 0.0f;

    public override void _Ready()
    {
        // 设置为总是处理，即使游戏暂停也继续播放音乐
        ProcessMode = ProcessModeEnum.Always;

        // 确保 Music 音频总线存在
        var busIndex = AudioServer.GetBusIndex(MusicBusName);
        if (busIndex == -1)
        {
            AudioServer.AddBus();
            busIndex = AudioServer.BusCount - 1;
            AudioServer.SetBusName(busIndex, MusicBusName);
        }

        // 创建音乐播放器
        _musicPlayer = new AudioStreamPlayer
        {
            Bus = MusicBusName,
            Autoplay = false
        };
        AddChild(_musicPlayer);

        // 创建音频流生成器
        var generator = new AudioStreamGenerator
        {
            MixRate = SampleRate,
            BufferLength = 0.1f
        };

        _musicPlayer.Stream = generator;
        _musicPlayer.Play();

        _playback = _musicPlayer.GetStreamPlayback() as AudioStreamGeneratorPlayback;

        // 加载音量设置
        LoadVolumeSettings();

        GD.Print("MusicManager ready, generating ambient music");
    }

    public override void _Process(double delta)
    {
        if (_playback == null || !_musicPlayer!.Playing)
        {
            return;
        }

        _time += (float)delta;
        _chordTimer += (float)delta;

        // 切换和弦
        if (_chordTimer >= _chordDuration)
        {
            _chordTimer = 0.0f;
            _currentChord = (_currentChord + 1) % _chordProgression.Length;
        }

        // 填充音频缓冲区
        int framesToFill = _playback.GetFramesAvailable();

        for (int i = 0; i < framesToFill; i++)
        {
            float sample = GenerateAmbientSample();
            _playback.PushFrame(new Vector2(sample, sample));
        }
    }

    private float GenerateAmbientSample()
    {
        // 获取当前和弦的基础频率
        float baseFreq = _chordProgression[_currentChord];

        // 生成和弦（根音 + 五度音 + 八度音）
        float root = Mathf.Sin(_phase * Mathf.Tau) * 0.15f;
        float fifth = Mathf.Sin(_phase * 1.5f * Mathf.Tau) * 0.1f;  // 五度音
        float octave = Mathf.Sin(_phase * 2.0f * Mathf.Tau) * 0.08f; // 八度音

        // 添加轻微的颤音效果
        float vibrato = Mathf.Sin(_time * 4.0f) * 0.002f;

        // 混合和弦音符
        float sample = (root + fifth + octave) * 0.3f;

        // 添加柔和的包络（淡入淡出）
        float envelope = Mathf.Sin((_chordTimer / _chordDuration) * Mathf.Pi);
        sample *= envelope * 0.5f + 0.5f;

        // 更新相位
        _phase += (baseFreq + vibrato) / SampleRate;
        if (_phase > 1.0f) _phase -= 1.0f;

        return Mathf.Clamp(sample, -1.0f, 1.0f);
    }

    private void LoadVolumeSettings()
    {
        var config = new ConfigFile();
        var err = config.Load("user://settings.cfg");
        if (err == Error.Ok)
        {
            var musicVolume = (double)config.GetValue("audio", "music_volume", 100.0);
            SetMusicVolume(musicVolume);
        }
    }

    public void SetMusicVolume(double volume)
    {
        var busIndex = AudioServer.GetBusIndex(MusicBusName);
        if (busIndex != -1)
        {
            var volumeDb = (float)volume / 100.0f;
            volumeDb = volumeDb > 0 ? Mathf.LinearToDb(volumeDb) : -80.0f;
            AudioServer.SetBusVolumeDb(busIndex, volumeDb);
        }
    }

    public void StopMusic()
    {
        _musicPlayer?.Stop();
    }

    public void ResumeMusic()
    {
        if (_musicPlayer != null && !_musicPlayer.Playing)
        {
            _musicPlayer.Play();
        }
    }
}

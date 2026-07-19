using Godot;
using System.Text.Json;

namespace Sonder.Core;

public partial class GameState3D : Node
{
    private const string LegacySavePath = "user://sonder_save_3d.json";

    public GameProgress Progress { get; set; } = new();

    // 玩家位置和状态（用于存档）
    public Vector3 PlayerPosition { get; set; } = new Vector3(-7, 0, 0);
    public float PlayerRotation { get; set; } = Mathf.Pi;
    public string CurrentSceneId { get; set; } = "subway_car";
    public float PlayTime { get; set; } = 0f;

    private float _autoSaveTimer = 0f;
    private const float AutoSaveInterval = 60f; // 每60秒自动存档

    public override void _Ready()
    {
        Load();
    }

    public override void _Process(double delta)
    {
        // 累计游戏时间
        PlayTime += (float)delta;

        // 自动存档计时
        _autoSaveTimer += (float)delta;
        if (_autoSaveTimer >= AutoSaveInterval)
        {
            _autoSaveTimer = 0f;
            AutoSave();
        }
    }

    // 自动存档
    public void AutoSave()
    {
        var saveData = CreateSaveData();
        SaveManager.Instance?.AutoSave(saveData);
    }

    // 保存到指定栏位
    public void SaveToSlot(int slot)
    {
        var saveData = CreateSaveData();
        SaveManager.Instance?.ManualSave(slot, saveData);
    }

    // 从栏位读取
    public void LoadFromSlot(int slot)
    {
        var saveData = SaveManager.Instance?.LoadManualSave(slot);
        if (saveData != null)
        {
            ApplySaveData(saveData);
        }
    }

    // 加载自动存档
    public void LoadAutoSave()
    {
        var saveData = SaveManager.Instance?.LoadAutoSave();
        if (saveData != null)
        {
            ApplySaveData(saveData);
        }
    }

    private SaveData CreateSaveData()
    {
        var progress = Progress.ToSaveData();
        return new SaveData
        {
            CurrentSceneId = CurrentSceneId,
            PlayerX = PlayerPosition.X,
            PlayerY = PlayerPosition.Y,
            PlayerZ = PlayerPosition.Z,
            PlayerRotation = PlayerRotation,
            PlayTime = PlayTime,
            ReadStrangers = progress.ReadStrangers,
            UnlockedConnections = progress.UnlockedConnections
        };
    }

    private void ApplySaveData(SaveData data)
    {
        CurrentSceneId = string.IsNullOrEmpty(data.CurrentSceneId) ? "subway_car" : data.CurrentSceneId;
        PlayerPosition = new Vector3(data.PlayerX, data.PlayerY, data.PlayerZ);
        PlayerRotation = data.PlayerRotation;
        PlayTime = data.PlayTime;
        Progress = GameProgress.FromSaveData(new GameProgress.SaveData
        {
            ReadStrangers = data.ReadStrangers ?? System.Array.Empty<string>(),
            UnlockedConnections = data.UnlockedConnections ?? System.Array.Empty<string>()
        });
    }

    /// <summary>
    /// 里程碑存档：写入自动存档（含进度+位置），并保留旧 Progress 文件作兼容。
    /// </summary>
    public void Save()
    {
        AutoSave();

        using var file = Godot.FileAccess.Open(LegacySavePath, Godot.FileAccess.ModeFlags.Write);
        if (file == null)
        {
            GD.PrintErr($"Failed to open save file for writing: {LegacySavePath}");
            return;
        }
        file.StoreString(JsonSerializer.Serialize(Progress.ToSaveData()));
        GD.Print($"Game saved (progress + autosave)");
    }

    public void Load()
    {
        // 优先完整自动存档；否则回退到旧的 Progress-only 文件
        var auto = SaveManager.Instance?.LoadAutoSave();
        if (auto != null)
        {
            ApplySaveData(auto);
            GD.Print("Game loaded from autosave");
            return;
        }

        if (!Godot.FileAccess.FileExists(LegacySavePath))
        {
            GD.Print($"No save file found, starting fresh");
            return;
        }

        using var file = Godot.FileAccess.Open(LegacySavePath, Godot.FileAccess.ModeFlags.Read);
        if (file == null)
        {
            GD.PrintErr($"Failed to open save file for reading: {LegacySavePath}");
            return;
        }

        var text = file.GetAsText();
        var saveData = JsonSerializer.Deserialize<GameProgress.SaveData>(text);
        if (saveData != null)
        {
            Progress = GameProgress.FromSaveData(saveData);
            GD.Print($"Game progress loaded from legacy save: {LegacySavePath}");
        }
    }

    public void Reset()
    {
        Progress = new GameProgress();
        PlayTime = 0f;
        PlayerPosition = new Vector3(-7, 0, 0);
        PlayerRotation = Mathf.Pi;
        CurrentSceneId = "subway_car";
        _autoSaveTimer = 0f;

        if (Godot.FileAccess.FileExists(LegacySavePath))
        {
            DirAccess.RemoveAbsolute(LegacySavePath);
            GD.Print($"Save file deleted: {LegacySavePath}");
        }

        SaveManager.Instance?.DeleteAutoSave();
        GD.Print("Game progress reset");
    }
}

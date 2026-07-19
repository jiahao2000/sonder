using Godot;
using System.Text.Json;

namespace Sonder.Core;

public partial class SaveManager : Node
{
    private const string AutoSavePath = "user://autosave.json";
    private const string ManualSavePrefix = "user://manual_save_";
    private const int MaxManualSaves = 5;

    public static SaveManager Instance { get; private set; } = null!;

    public override void _Ready()
    {
        Instance = this;
    }

    // 自动存档
    public void AutoSave(SaveData data)
    {
        SaveToFile(AutoSavePath, data);
        GD.Print("自动存档完成");
    }

    // 手动存档到指定栏位
    public void ManualSave(int slot, SaveData data)
    {
        if (slot < 0 || slot >= MaxManualSaves)
        {
            GD.PrintErr($"存档栏位 {slot} 无效");
            return;
        }

        string path = GetManualSavePath(slot);
        SaveToFile(path, data);
        GD.Print($"手动存档到栏位 {slot} 完成");
    }

    // 加载自动存档
    public SaveData? LoadAutoSave()
    {
        return LoadFromFile(AutoSavePath);
    }

    // 加载手动存档
    public SaveData? LoadManualSave(int slot)
    {
        if (slot < 0 || slot >= MaxManualSaves)
        {
            GD.PrintErr($"存档栏位 {slot} 无效");
            return null;
        }

        string path = GetManualSavePath(slot);
        return LoadFromFile(path);
    }

    // 检查自动存档是否存在
    public bool HasAutoSave()
    {
        return FileAccess.FileExists(AutoSavePath);
    }

    // 检查手动存档栏位是否存在
    public bool HasManualSave(int slot)
    {
        if (slot < 0 || slot >= MaxManualSaves)
        {
            return false;
        }

        string path = GetManualSavePath(slot);
        return FileAccess.FileExists(path);
    }

    // 获取存档信息（用于显示存档列表）
    public SaveInfo? GetSaveInfo(int slot)
    {
        if (slot < 0 || slot >= MaxManualSaves)
        {
            return null;
        }

        string path = GetManualSavePath(slot);
        if (!FileAccess.FileExists(path))
        {
            return null;
        }

        var data = LoadFromFile(path);
        if (data == null)
        {
            return null;
        }

        return new SaveInfo
        {
            Slot = slot,
            SceneId = data.CurrentSceneId,
            PlayTime = data.PlayTime,
            SaveTime = data.SaveTime
        };
    }

    // 获取自动存档信息
    public SaveInfo? GetAutoSaveInfo()
    {
        if (!FileAccess.FileExists(AutoSavePath))
        {
            return null;
        }

        var data = LoadFromFile(AutoSavePath);
        if (data == null)
        {
            return null;
        }

        return new SaveInfo
        {
            Slot = -1, // -1 表示自动存档
            SceneId = data.CurrentSceneId,
            PlayTime = data.PlayTime,
            SaveTime = data.SaveTime
        };
    }

    // 删除存档
    public void DeleteSave(int slot)
    {
        if (slot < 0 || slot >= MaxManualSaves)
        {
            return;
        }

        string path = GetManualSavePath(slot);
        if (FileAccess.FileExists(path))
        {
            DirAccess.RemoveAbsolute(path);
            GD.Print($"删除存档栏位 {slot}");
        }
    }

    /// <summary>删除自动存档（新游戏重置「继续旅程」入口）。</summary>
    public void DeleteAutoSave()
    {
        if (FileAccess.FileExists(AutoSavePath))
        {
            DirAccess.RemoveAbsolute(AutoSavePath);
            GD.Print("自动存档已删除");
        }
    }

    private string GetManualSavePath(int slot)
    {
        return $"{ManualSavePrefix}{slot}.json";
    }

    private void SaveToFile(string path, SaveData data)
    {
        // 添加保存时间戳
        data.SaveTime = Time.GetDatetimeStringFromSystem();

        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        using var file = FileAccess.Open(path, FileAccess.ModeFlags.Write);
        if (file != null)
        {
            file.StoreString(json);
        }
        else
        {
            GD.PrintErr($"无法保存到 {path}");
        }
    }

    private SaveData? LoadFromFile(string path)
    {
        if (!FileAccess.FileExists(path))
        {
            return null;
        }

        using var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
        if (file == null)
        {
            GD.PrintErr($"无法读取 {path}");
            return null;
        }

        string json = file.GetAsText();
        try
        {
            return JsonSerializer.Deserialize<SaveData>(json);
        }
        catch (System.Exception ex)
        {
            GD.PrintErr($"解析存档失败: {ex.Message}");
            return null;
        }
    }
}

// 存档数据结构（位置 + 叙事进度必须同文件，否则读档会丢已读陌生人/星图连线）
public class SaveData
{
    public string CurrentSceneId { get; set; } = "subway_car";
    public float PlayerX { get; set; }
    public float PlayerY { get; set; }
    public float PlayerZ { get; set; }
    public float PlayerRotation { get; set; }
    public float PlayTime { get; set; } // 游戏时间（秒）
    public string SaveTime { get; set; } = ""; // 保存时间戳
    public string[] ReadStrangers { get; set; } = System.Array.Empty<string>();
    public string[] UnlockedConnections { get; set; } = System.Array.Empty<string>();
}

// 存档信息（用于显示列表）
public class SaveInfo
{
    public int Slot { get; set; }
    public string SceneId { get; set; } = "";
    public float PlayTime { get; set; }
    public string SaveTime { get; set; } = "";
}

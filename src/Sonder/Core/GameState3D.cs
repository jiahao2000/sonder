using Godot;
using System.Text.Json;

namespace Sonder.Core;

public partial class GameState3D : Node
{
    private const string SavePath = "user://sonder_save_3d.json";
    public GameProgress Progress { get; set; } = new();

    public override void _Ready()
    {
        Load();
    }

    public void Save()
    {
        using var file = Godot.FileAccess.Open(SavePath, Godot.FileAccess.ModeFlags.Write);
        if (file == null)
        {
            GD.PrintErr($"Failed to open save file for writing: {SavePath}");
            return;
        }
        file.StoreString(JsonSerializer.Serialize(Progress.ToSaveData()));
        GD.Print($"Game saved to {SavePath}");
    }

    public void Load()
    {
        if (!Godot.FileAccess.FileExists(SavePath))
        {
            GD.Print($"No save file found at {SavePath}, starting fresh");
            return;
        }

        using var file = Godot.FileAccess.Open(SavePath, Godot.FileAccess.ModeFlags.Read);
        if (file == null)
        {
            GD.PrintErr($"Failed to open save file for reading: {SavePath}");
            return;
        }

        var text = file.GetAsText();
        var saveData = JsonSerializer.Deserialize<GameProgress.SaveData>(text);
        if (saveData != null)
        {
            Progress = GameProgress.FromSaveData(saveData);
            GD.Print($"Game loaded from {SavePath}");
        }
    }

    public void Reset()
    {
        Progress = new GameProgress();

        // 删除存档文件
        if (Godot.FileAccess.FileExists(SavePath))
        {
            DirAccess.RemoveAbsolute(SavePath);
            GD.Print($"Save file deleted: {SavePath}");
        }

        GD.Print("Game progress reset");
    }
}

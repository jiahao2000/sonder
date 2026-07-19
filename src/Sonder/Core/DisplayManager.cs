using Godot;

namespace Sonder.Core;

/// <summary>
/// 显示设置管理（autoload）：启动时应用保存的窗口模式与分辨率，
/// 并为设置界面提供统一的应用入口。
/// </summary>
public partial class DisplayManager : Node
{
    private static readonly Vector2I[] Resolutions =
    {
        new(1280, 720),
        new(1920, 1080),
        new(2560, 1440),
        new(3840, 2160)
    };

    public override void _Ready()
    {
        var config = new ConfigFile();
        if (config.Load("user://settings.cfg") != Error.Ok)
        {
            return;
        }

        Apply(
            (bool)config.GetValue("display", "fullscreen", false),
            (int)config.GetValue("display", "resolution_index", 0));
    }

    /// <summary>应用窗口模式与分辨率；窗口模式下自动居中。</summary>
    public static void Apply(bool fullscreen, int resolutionIndex)
    {
        if (fullscreen)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
            return;
        }

        DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);

        var size = Resolutions[Mathf.Clamp(resolutionIndex, 0, Resolutions.Length - 1)];

        // 不超过当前屏幕可用区域，避免窗口跑出屏幕外
        var screen = DisplayServer.ScreenGetUsableRect();
        if (size.X > screen.Size.X || size.Y > screen.Size.Y)
        {
            size = new Vector2I(
                Mathf.Min(size.X, screen.Size.X),
                Mathf.Min(size.Y, screen.Size.Y));
        }

        DisplayServer.WindowSetSize(size);
        DisplayServer.WindowSetPosition(screen.Position + (screen.Size - size) / 2);
        GD.Print($"DisplayManager: windowed {size.X}x{size.Y}");
    }
}

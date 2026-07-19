using Godot;

namespace Sonder.UI;

/// <summary>
/// 鼠标指针管理（autoload，规格 2026-07-12 §3）：
/// 用夜色指针素材替换系统光标。热点 (3,2) 位于箭头左上尖端。
/// 指针只在平面 UI 中可见；探索状态下鼠标被捕获，自动隐藏。
/// </summary>
public partial class PointerManager : Node
{
    public override void _Ready()
    {
        var hotspot = new Vector2(3, 2);

        var defaultPointer = GD.Load<Texture2D>("res://assets/ui/pointer-crosshair/pointer-default.svg");
        var hoverPointer = GD.Load<Texture2D>("res://assets/ui/pointer-crosshair/pointer-hover.svg");
        var disabledPointer = GD.Load<Texture2D>("res://assets/ui/pointer-crosshair/pointer-disabled.svg");

        Input.SetCustomMouseCursor(defaultPointer, Input.CursorShape.Arrow, hotspot);
        // BaseButton 悬停默认使用 PointingHand，对应"悬停可交互元素"态
        Input.SetCustomMouseCursor(hoverPointer, Input.CursorShape.PointingHand, hotspot);
        // 禁用控件（锁定滤镜、空存档栏位）使用不可用态
        Input.SetCustomMouseCursor(disabledPointer, Input.CursorShape.Forbidden, hotspot);
    }

    public override void _ExitTree()
    {
        // 退出时还原系统光标，避免自定义光标纹理在渲染服务器中泄漏
        Input.SetCustomMouseCursor(null, Input.CursorShape.Arrow);
        Input.SetCustomMouseCursor(null, Input.CursorShape.PointingHand);
        Input.SetCustomMouseCursor(null, Input.CursorShape.Forbidden);
    }
}

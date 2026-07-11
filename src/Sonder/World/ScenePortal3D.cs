using Godot;

namespace Sonder.World;

public partial class ScenePortal3D : Area3D
{
    [Export] public string TargetSceneId { get; set; } = "";
}

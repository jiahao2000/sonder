using Godot;

namespace Sonder.World;

/// <summary>
/// 人物模型的各个可动部位引用，供动画使用。
/// </summary>
public sealed class CharacterModel
{
    public Node3D Root { get; init; } = null!;
    public Node3D Head { get; init; } = null!;
    public Node3D LeftArmPivot { get; init; } = null!;
    public Node3D RightArmPivot { get; init; } = null!;
    public Node3D LeftLegPivot { get; init; } = null!;
    public Node3D RightLegPivot { get; init; } = null!;
}

/// <summary>
/// 用基础几何体拼装风格化小人，玩家与陌生人共用同一套比例。
/// 模型面朝 -Z（Godot 前方惯例），通过父节点的 Y 旋转控制朝向。
/// 总身高约 1.95m：腿 0.8 / 躯干至 1.5 / 头心 1.72。
/// </summary>
public static class CharacterModelBuilder
{
    public sealed class Appearance
    {
        public Color Outfit { get; init; } = new(0.4f, 0.5f, 0.7f);
        public Color Pants { get; init; } = new(0.3f, 0.3f, 0.4f);
        public Color Skin { get; init; } = new(0.95f, 0.87f, 0.8f);
        public Color Hair { get; init; } = new(0.25f, 0.2f, 0.18f);
    }

    private const float ArmTiltRadians = 0.14f;

    public static CharacterModel Build(Node3D parent, Appearance appearance)
    {
        var root = new Node3D { Name = "Model" };
        parent.AddChild(root);

        // 躯干
        AddMesh(root, new CapsuleMesh { Radius = 0.28f, Height = 1.1f },
            new Vector3(0, 0.95f, 0), appearance.Outfit);

        // 头部枢轴：面部与发型都挂在这里，便于整体点头 / 呼吸浮动
        var head = new Node3D { Name = "Head", Position = new Vector3(0, 1.72f, 0) };
        root.AddChild(head);

        AddMesh(head, Sphere(0.24f), Vector3.Zero, appearance.Skin);

        // 头发（半球盖在头顶，发际线抬到眉毛以上，避免盖住眼睛）
        AddMesh(head, new SphereMesh { Radius = 0.25f, Height = 0.25f, IsHemisphere = true },
            new Vector3(0, 0.08f, 0), appearance.Hair);

        // 眼睛
        var eyeColor = new Color(0.1f, 0.1f, 0.1f);
        AddMesh(head, Sphere(0.04f), new Vector3(-0.085f, 0.04f, -0.21f), eyeColor, unshaded: true);
        AddMesh(head, Sphere(0.04f), new Vector3(0.085f, 0.04f, -0.21f), eyeColor, unshaded: true);

        // 鼻子（小圆锥，指向 -Z）
        AddMesh(head, new CylinderMesh { TopRadius = 0.0f, BottomRadius = 0.05f, Height = 0.12f },
            new Vector3(0, -0.02f, -0.28f), appearance.Skin.Darkened(0.08f),
            rotationDegrees: new Vector3(-90, 0, 0));

        // 嘴巴
        AddMesh(head, new BoxMesh { Size = new Vector3(0.12f, 0.03f, 0.03f) },
            new Vector3(0, -0.1f, -0.215f), new Color(0.65f, 0.35f, 0.35f));

        // 手臂：枢轴在肩部，摆动时绕肩旋转
        var leftArm = BuildLimb(root, "LeftArm", new Vector3(-0.37f, 1.42f, 0),
            new CapsuleMesh { Radius = 0.07f, Height = 0.6f }, 0.3f, appearance.Outfit);
        leftArm.Rotation = new Vector3(0, 0, ArmTiltRadians);

        var rightArm = BuildLimb(root, "RightArm", new Vector3(0.37f, 1.42f, 0),
            new CapsuleMesh { Radius = 0.07f, Height = 0.6f }, 0.3f, appearance.Outfit);
        rightArm.Rotation = new Vector3(0, 0, -ArmTiltRadians);

        // 手（capsule 末端加肤色小球）
        AddMesh(leftArm, Sphere(0.06f), new Vector3(0, -0.62f, 0), appearance.Skin);
        AddMesh(rightArm, Sphere(0.06f), new Vector3(0, -0.62f, 0), appearance.Skin);

        // 腿：枢轴在髋部
        var leftLeg = BuildLimb(root, "LeftLeg", new Vector3(-0.12f, 0.8f, 0),
            new CylinderMesh { TopRadius = 0.1f, BottomRadius = 0.08f, Height = 0.75f }, 0.375f, appearance.Pants);
        var rightLeg = BuildLimb(root, "RightLeg", new Vector3(0.12f, 0.8f, 0),
            new CylinderMesh { TopRadius = 0.1f, BottomRadius = 0.08f, Height = 0.75f }, 0.375f, appearance.Pants);

        // 鞋子（略朝前伸）
        var shoeColor = appearance.Pants.Darkened(0.35f);
        AddMesh(leftLeg, new BoxMesh { Size = new Vector3(0.16f, 0.08f, 0.26f) },
            new Vector3(0, -0.76f, -0.04f), shoeColor);
        AddMesh(rightLeg, new BoxMesh { Size = new Vector3(0.16f, 0.08f, 0.26f) },
            new Vector3(0, -0.76f, -0.04f), shoeColor);

        return new CharacterModel
        {
            Root = root,
            Head = head,
            LeftArmPivot = leftArm,
            RightArmPivot = rightArm,
            LeftLegPivot = leftLeg,
            RightLegPivot = rightLeg
        };
    }

    /// <summary>肢体：枢轴放在关节处，网格向下偏移半长，摆动才自然。</summary>
    private static Node3D BuildLimb(Node3D parent, string name, Vector3 jointPosition, Mesh mesh, float halfLength, Color color)
    {
        var pivot = new Node3D { Name = name, Position = jointPosition };
        parent.AddChild(pivot);
        AddMesh(pivot, mesh, new Vector3(0, -halfLength, 0), color);
        return pivot;
    }

    /// <summary>SphereMesh 的 Height 默认是 1.0，必须设为直径才是正球体。</summary>
    public static SphereMesh Sphere(float radius) => new() { Radius = radius, Height = radius * 2f };

    public static MeshInstance3D AddMesh(Node3D parent, Mesh mesh, Vector3 position, Color color,
        bool unshaded = false, Vector3? rotationDegrees = null)
    {
        var instance = new MeshInstance3D { Mesh = mesh, Position = position };
        if (rotationDegrees is { } rotation)
        {
            instance.RotationDegrees = rotation;
        }

        var material = new StandardMaterial3D { AlbedoColor = color };
        if (unshaded)
        {
            material.ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded;
        }

        instance.SetSurfaceOverrideMaterial(0, material);
        parent.AddChild(instance);
        return instance;
    }
}

using Godot;

namespace Sonder.World;

public partial class GreyboxWorldBuilder : Node3D
{
    public void BuildSubwayCar()
    {
        ClearChildren();

        // 基础结构
        AddBox("Floor", new Vector3(0, -0.1f, 0), new Vector3(20, 0.2f, 7), new Color(0.18f, 0.18f, 0.2f));
        AddBox("Ceiling", new Vector3(0, 3.1f, 0), new Vector3(20, 0.2f, 7), new Color(0.12f, 0.12f, 0.14f));

        // 左右墙壁（带窗户间隔效果）
        // 左侧墙壁分段（模拟窗户）
        AddBox("LeftWallFront", new Vector3(-8, 1.5f, -3.4f), new Vector3(4, 3, 0.2f), new Color(0.25f, 0.25f, 0.28f));
        AddBox("LeftWallMid", new Vector3(0, 1.5f, -3.4f), new Vector3(4, 3, 0.2f), new Color(0.25f, 0.25f, 0.28f));
        AddBox("LeftWallBack", new Vector3(8, 1.5f, -3.4f), new Vector3(4, 3, 0.2f), new Color(0.25f, 0.25f, 0.28f));

        // 右侧墙壁分段
        AddBox("RightWallFront", new Vector3(-8, 1.5f, 3.4f), new Vector3(4, 3, 0.2f), new Color(0.25f, 0.25f, 0.28f));
        AddBox("RightWallMid", new Vector3(0, 1.5f, 3.4f), new Vector3(4, 3, 0.2f), new Color(0.25f, 0.25f, 0.28f));
        AddBox("RightWallBack", new Vector3(8, 1.5f, 3.4f), new Vector3(4, 3, 0.2f), new Color(0.25f, 0.25f, 0.28f));

        // 窗户（半透明）
        var windowColor = new Color(0.5f, 0.6f, 0.7f, 0.3f);
        AddBox("WindowLeft1", new Vector3(-6, 1.8f, -3.3f), new Vector3(2.5f, 1.2f, 0.1f), windowColor);
        AddBox("WindowLeft2", new Vector3(-2, 1.8f, -3.3f), new Vector3(2.5f, 1.2f, 0.1f), windowColor);
        AddBox("WindowLeft3", new Vector3(2, 1.8f, -3.3f), new Vector3(2.5f, 1.2f, 0.1f), windowColor);
        AddBox("WindowLeft4", new Vector3(6, 1.8f, -3.3f), new Vector3(2.5f, 1.2f, 0.1f), windowColor);

        AddBox("WindowRight1", new Vector3(-6, 1.8f, 3.3f), new Vector3(2.5f, 1.2f, 0.1f), windowColor);
        AddBox("WindowRight2", new Vector3(-2, 1.8f, 3.3f), new Vector3(2.5f, 1.2f, 0.1f), windowColor);
        AddBox("WindowRight3", new Vector3(2, 1.8f, 3.3f), new Vector3(2.5f, 1.2f, 0.1f), windowColor);
        AddBox("WindowRight4", new Vector3(6, 1.8f, 3.3f), new Vector3(2.5f, 1.2f, 0.1f), windowColor);

        // 座椅排列（左侧）
        var seatColor = new Color(0.3f, 0.35f, 0.5f);
        var seatBackColor = new Color(0.25f, 0.3f, 0.45f);

        for (int i = 0; i < 5; i++)
        {
            float xPos = -8 + i * 4;
            // 左侧座椅
            AddBox($"SeatLeft{i}_Base", new Vector3(xPos, 0.25f, -2.5f), new Vector3(1.2f, 0.3f, 0.8f), seatColor);
            AddBox($"SeatLeft{i}_Back", new Vector3(xPos, 0.7f, -2.85f), new Vector3(1.2f, 0.8f, 0.1f), seatBackColor);

            // 右侧座椅
            AddBox($"SeatRight{i}_Base", new Vector3(xPos, 0.25f, 2.5f), new Vector3(1.2f, 0.3f, 0.8f), seatColor);
            AddBox($"SeatRight{i}_Back", new Vector3(xPos, 0.7f, 2.85f), new Vector3(1.2f, 0.8f, 0.1f), seatBackColor);
        }

        // 中央扶手杆
        var poleColor = new Color(0.6f, 0.6f, 0.65f);
        for (int i = 0; i < 4; i++)
        {
            float xPos = -6 + i * 4;
            AddBox($"Pole{i}", new Vector3(xPos, 1.5f, 0), new Vector3(0.1f, 3, 0.1f), poleColor);
        }

        // 顶部扶手横杆
        AddBox("TopHandrail1", new Vector3(-4, 2.8f, 0), new Vector3(8, 0.08f, 0.08f), poleColor);
        AddBox("TopHandrail2", new Vector3(4, 2.8f, 0), new Vector3(8, 0.08f, 0.08f), poleColor);

        // 车门框架（两端）
        var doorFrameColor = new Color(0.35f, 0.35f, 0.4f);
        AddBox("DoorFrameFront", new Vector3(-10, 1.5f, 0), new Vector3(0.3f, 3, 4), doorFrameColor);
        AddBox("DoorFrameBack", new Vector3(10, 1.5f, 0), new Vector3(0.3f, 3, 4), doorFrameColor);

        // 天花板灯带
        var lightStripColor = new Color(0.9f, 0.95f, 1.0f, 0.8f);
        AddBox("LightStrip1", new Vector3(-5, 3.0f, 0), new Vector3(8, 0.05f, 0.3f), lightStripColor);
        AddBox("LightStrip2", new Vector3(5, 3.0f, 0), new Vector3(8, 0.05f, 0.3f), lightStripColor);

        // 广告牌/显示屏（车厢上方）
        var screenColor = new Color(0.1f, 0.12f, 0.15f);
        AddBox("Screen1", new Vector3(-4, 2.6f, -3.2f), new Vector3(2, 0.8f, 0.05f), screenColor);
        AddBox("Screen2", new Vector3(4, 2.6f, -3.2f), new Vector3(2, 0.8f, 0.05f), screenColor);
        AddBox("Screen3", new Vector3(-4, 2.6f, 3.2f), new Vector3(2, 0.8f, 0.05f), screenColor);
        AddBox("Screen4", new Vector3(4, 2.6f, 3.2f), new Vector3(2, 0.8f, 0.05f), screenColor);

        // 照明
        var mainLight = new DirectionalLight3D
        {
            LightEnergy = 0.8f,
            LightColor = new Color(0.95f, 0.98f, 1.0f)
        };
        mainLight.RotationDegrees = new Vector3(-55, 20, 0);
        AddChild(mainLight);

        // 环境光
        var ambientLight = new OmniLight3D
        {
            LightEnergy = 0.3f,
            LightColor = new Color(0.9f, 0.95f, 1.0f),
            OmniRange = 20
        };
        ambientLight.Position = new Vector3(0, 2.5f, 0);
        AddChild(ambientLight);
    }

    public void BuildConvenienceStore()
    {
        ClearChildren();
        AddBox("Floor", new Vector3(0, -0.1f, 0), new Vector3(16, 0.2f, 12), new Color(0.22f, 0.22f, 0.24f));
        AddBox("LeftWall", new Vector3(-8, 1.5f, 0), new Vector3(0.2f, 3, 12), new Color(0.28f, 0.28f, 0.3f));
        AddBox("RightWall", new Vector3(8, 1.5f, 0), new Vector3(0.2f, 3, 12), new Color(0.28f, 0.28f, 0.3f));
        AddBox("BackWall", new Vector3(0, 1.5f, -6), new Vector3(16, 3, 0.2f), new Color(0.28f, 0.28f, 0.3f));
        AddBox("Ceiling", new Vector3(0, 3.1f, 0), new Vector3(16, 0.2f, 12), new Color(0.16f, 0.16f, 0.18f));
        AddBox("Counter", new Vector3(-4, 0.5f, 4), new Vector3(4, 1, 1.5f), new Color(0.4f, 0.35f, 0.3f));
        AddBox("ShelfLeft", new Vector3(-5, 0.8f, -2), new Vector3(2, 1.6f, 3), new Color(0.35f, 0.35f, 0.38f));
        AddBox("ShelfRight", new Vector3(5, 0.8f, -2), new Vector3(2, 1.6f, 3), new Color(0.35f, 0.35f, 0.38f));

        var light = new DirectionalLight3D { LightEnergy = 1.6f, LightColor = new Color(0.95f, 0.98f, 1.0f) };
        light.RotationDegrees = new Vector3(-65, 15, 0);
        AddChild(light);
    }

    private void AddBox(string name, Vector3 position, Vector3 scale, Color color)
    {
        var body = new StaticBody3D { Name = name, Position = position };
        var mesh = new MeshInstance3D { Mesh = new BoxMesh { Size = scale } };
        mesh.SetSurfaceOverrideMaterial(0, new StandardMaterial3D { AlbedoColor = color });
        var shape = new CollisionShape3D { Shape = new BoxShape3D { Size = scale } };
        body.AddChild(mesh);
        body.AddChild(shape);
        AddChild(body);
    }

    private void ClearChildren()
    {
        foreach (var child in GetChildren())
        {
            child.QueueFree();
        }
    }
}

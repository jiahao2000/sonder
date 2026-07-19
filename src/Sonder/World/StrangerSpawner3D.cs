using Godot;
using Sonder.Content;
using Sonder.Interaction;

namespace Sonder.World;

public partial class StrangerSpawner3D : Node3D
{
    public void SpawnForScene(string sceneId, ContentLibrary content)
    {
        foreach (var stranger in content.StrangersInScene(sceneId))
        {
            var (position, facingDegrees) = stranger.Id switch
            {
                // 地铁车厢：分坐两侧，面向车厢中间
                "old_man" => (new Vector3(-3, 0, -1.5f), 165f),
                "art_student" => (new Vector3(3, 0, 1.5f), -20f),
                // 便利店：站在柜台后，面向入口
                "clerk" => (new Vector3(-4, 0, 2.9f), 180f),
                _ => (Vector3.Zero, 0f)
            };

            var pronoun = stranger.Id == "art_student" ? "她" : "他";
            var interactable = new Interactable3D
            {
                Name = $"Stranger_{stranger.Id}",
                Id = stranger.Id,
                PromptText = $"听一听{pronoun}的故事",
                PromptTextCompleted = $"回想{pronoun}的故事",
                Position = position,
                RotationDegrees = new Vector3(0, facingDegrees, 0)
            };

            // 交互触发区（球心抬到躯干高度，与玩家传感器同高）
            interactable.AddChild(new CollisionShape3D
            {
                Shape = new SphereShape3D { Radius = 1.0f },
                Position = new Vector3(0, 0.9f, 0)
            });

            var model = CharacterModelBuilder.Build(interactable, GetAppearance(stranger.Id));
            AddSignatureProps(model, stranger.Id);

            AddChild(interactable);
        }
    }

    private static CharacterModelBuilder.Appearance GetAppearance(string strangerId)
    {
        return strangerId switch
        {
            "old_man" => new CharacterModelBuilder.Appearance
            {
                Outfit = new Color(0.45f, 0.45f, 0.52f),  // 灰蓝旧外套
                Pants = new Color(0.32f, 0.32f, 0.36f),
                Skin = new Color(0.92f, 0.84f, 0.76f),
                Hair = new Color(0.78f, 0.78f, 0.8f)      // 花白头发
            },
            "art_student" => new CharacterModelBuilder.Appearance
            {
                Outfit = new Color(0.8f, 0.5f, 0.3f),     // 暖橘罩衫
                Pants = new Color(0.35f, 0.3f, 0.42f),
                Skin = new Color(0.95f, 0.87f, 0.78f),
                Hair = new Color(0.2f, 0.17f, 0.2f)
            },
            "clerk" => new CharacterModelBuilder.Appearance
            {
                Outfit = new Color(0.3f, 0.5f, 0.7f),     // 便利店制服蓝
                Pants = new Color(0.25f, 0.28f, 0.33f),
                Skin = new Color(0.93f, 0.85f, 0.77f),
                Hair = new Color(0.22f, 0.2f, 0.2f)
            },
            _ => new CharacterModelBuilder.Appearance()
        };
    }

    /// <summary>每个陌生人的标志性道具，对应 M1 剧情中的核心意象。</summary>
    private static void AddSignatureProps(CharacterModel model, string strangerId)
    {
        switch (strangerId)
        {
            case "old_man":
                AddOrangeBag(model.Root);
                // 老人微微低头，带一点疲惫感
                model.Head.RotationDegrees = new Vector3(-8, 0, 0);
                break;
            case "art_student":
                AddSketchBoard(model.Root);
                AddHeadphones(model.Head);
                break;
            case "clerk":
                AddWorkCap(model.Head);
                AddNameTag(model.Root);
                break;
        }
    }

    /// <summary>老先生右手边提着的那袋橘子。</summary>
    private static void AddOrangeBag(Node3D root)
    {
        var bag = new Node3D { Name = "OrangeBag", Position = new Vector3(0.47f, 0.5f, 0) };
        root.AddChild(bag);

        CharacterModelBuilder.AddMesh(bag, new BoxMesh { Size = new Vector3(0.26f, 0.3f, 0.18f) },
            Vector3.Zero, new Color(0.82f, 0.7f, 0.52f));

        // 提手（连到手部）
        CharacterModelBuilder.AddMesh(bag, new BoxMesh { Size = new Vector3(0.025f, 0.2f, 0.025f) },
            new Vector3(0, 0.25f, 0), new Color(0.7f, 0.58f, 0.42f));

        // 袋口露出的橘子
        var orange = new Color(0.95f, 0.55f, 0.15f);
        CharacterModelBuilder.AddMesh(bag, CharacterModelBuilder.Sphere(0.055f), new Vector3(-0.05f, 0.17f, 0.02f), orange);
        CharacterModelBuilder.AddMesh(bag, CharacterModelBuilder.Sphere(0.055f), new Vector3(0.05f, 0.16f, -0.03f), orange);
        CharacterModelBuilder.AddMesh(bag, CharacterModelBuilder.Sphere(0.05f), new Vector3(0.01f, 0.18f, 0.05f), orange);
    }

    /// <summary>美院女生夹在左臂下的画板。</summary>
    private static void AddSketchBoard(Node3D root)
    {
        CharacterModelBuilder.AddMesh(root, new BoxMesh { Size = new Vector3(0.06f, 0.62f, 0.46f) },
            new Vector3(-0.42f, 1.02f, -0.02f), new Color(0.88f, 0.86f, 0.8f),
            rotationDegrees: new Vector3(0, 0, 5));
    }

    /// <summary>耳机：两侧耳罩加头带。</summary>
    private static void AddHeadphones(Node3D head)
    {
        var padColor = new Color(0.9f, 0.5f, 0.25f);
        CharacterModelBuilder.AddMesh(head, CharacterModelBuilder.Sphere(0.055f), new Vector3(-0.245f, 0.02f, 0), padColor);
        CharacterModelBuilder.AddMesh(head, CharacterModelBuilder.Sphere(0.055f), new Vector3(0.245f, 0.02f, 0), padColor);
        CharacterModelBuilder.AddMesh(head, new BoxMesh { Size = new Vector3(0.5f, 0.04f, 0.06f) },
            new Vector3(0, 0.27f, 0), padColor.Darkened(0.2f));
    }

    /// <summary>店员的工作帽：帽筒加前帽檐。</summary>
    private static void AddWorkCap(Node3D head)
    {
        var capColor = new Color(0.25f, 0.45f, 0.65f);
        CharacterModelBuilder.AddMesh(head, new CylinderMesh { TopRadius = 0.24f, BottomRadius = 0.26f, Height = 0.09f },
            new Vector3(0, 0.2f, 0), capColor);
        CharacterModelBuilder.AddMesh(head, new BoxMesh { Size = new Vector3(0.32f, 0.025f, 0.22f) },
            new Vector3(0, 0.17f, -0.3f), capColor);
    }

    /// <summary>左胸的名牌。</summary>
    private static void AddNameTag(Node3D root)
    {
        CharacterModelBuilder.AddMesh(root, new BoxMesh { Size = new Vector3(0.09f, 0.05f, 0.02f) },
            new Vector3(-0.11f, 1.3f, -0.275f), new Color(0.95f, 0.95f, 0.92f));
    }
}

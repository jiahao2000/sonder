using Godot;

namespace Sonder.World;

public partial class GreyboxWorldBuilder : Node3D
{
    public void BuildSubwayCar()
    {
        ClearChildren();
        AddBox("Floor", new Vector3(0, -0.1f, 0), new Vector3(18, 0.2f, 6), new Color(0.18f, 0.18f, 0.2f));
        AddBox("LeftWall", new Vector3(0, 1.5f, -3), new Vector3(18, 3, 0.2f), new Color(0.25f, 0.25f, 0.28f));
        AddBox("RightWall", new Vector3(0, 1.5f, 3), new Vector3(18, 3, 0.2f), new Color(0.25f, 0.25f, 0.28f));
        AddBox("Ceiling", new Vector3(0, 3.1f, 0), new Vector3(18, 0.2f, 6), new Color(0.12f, 0.12f, 0.14f));
        AddBox("OldManMarker", new Vector3(-3, 0.9f, -1.5f), new Vector3(0.5f, 1.8f, 0.5f), new Color(0.74f, 0.8f, 0.97f));
        AddBox("ArtStudentMarker", new Vector3(3, 0.9f, 1.5f), new Vector3(0.5f, 1.8f, 0.5f), new Color(0.74f, 0.8f, 0.97f));

        var light = new DirectionalLight3D { LightEnergy = 1.2f };
        light.RotationDegrees = new Vector3(-55, 20, 0);
        AddChild(light);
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
        AddBox("ClerkMarker", new Vector3(-4, 0.9f, 3.5f), new Vector3(0.5f, 1.8f, 0.5f), new Color(0.74f, 0.8f, 0.97f));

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

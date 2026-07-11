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

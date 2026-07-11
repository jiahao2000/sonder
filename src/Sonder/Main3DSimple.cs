using Godot;

namespace Sonder;

public partial class Main3DSimple : Node3D
{
    public override void _Ready()
    {
        GD.Print("=== Main3DSimple._Ready() START ===");

        // Test 1: Create a simple mesh
        var mesh = new MeshInstance3D
        {
            Mesh = new BoxMesh { Size = new Vector3(2, 2, 2) },
            Position = new Vector3(0, 0, -5)
        };
        mesh.SetSurfaceOverrideMaterial(0, new StandardMaterial3D { AlbedoColor = Colors.Red });
        AddChild(mesh);
        GD.Print("✓ Mesh created");

        // Test 2: Create camera
        var camera = new Camera3D
        {
            Position = new Vector3(0, 2, 0),
            Current = true
        };
        AddChild(camera);
        camera.LookAt(new Vector3(0, 0, -5), Vector3.Up);
        GD.Print("✓ Camera created");

        // Test 3: Create light
        var light = new DirectionalLight3D
        {
            LightEnergy = 1.5f
        };
        light.RotationDegrees = new Vector3(-45, 0, 0);
        AddChild(light);
        GD.Print("✓ Light created");

        GD.Print("=== Main3DSimple._Ready() END ===");
    }
}

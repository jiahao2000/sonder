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
            var position = stranger.Id switch
            {
                "old_man" => new Vector3(-3, 0, -1.5f),
                "art_student" => new Vector3(3, 0, 1.5f),
                "clerk" => new Vector3(0, 0, 0),
                _ => Vector3.Zero
            };

            var interactable = new Interactable3D
            {
                Name = $"Stranger_{stranger.Id}",
                Id = stranger.Id,
                PromptText = $"Press E: {stranger.DisplayName}",
                Position = position
            };
            interactable.AddChild(new CollisionShape3D { Shape = new SphereShape3D { Radius = 1.0f } });
            AddChild(interactable);
        }
    }
}

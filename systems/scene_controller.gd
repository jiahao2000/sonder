class_name SceneController

# Adds an Area2D in group "stranger" at each spawn position for the scene's
# strangers. Already-read strangers are spawned dimmed (still present, but the
# caller skips re-reading them).
static func spawn_for_scene(scene_root: Node, scene_id: String, lib: ContentLibrary, spawns: Dictionary) -> void:
    for s in lib.strangers_in_scene(scene_id):
        if not spawns.has(s.id):
            continue
        var area := Area2D.new()
        area.add_to_group("stranger")
        area.set_meta("stranger_id", s.id)
        area.position = spawns[s.id]

        var shape := CollisionShape2D.new()
        var circle := CircleShape2D.new()
        circle.radius = 26.0
        shape.shape = circle
        area.add_child(shape)

        var sprite := ColorRect.new()
        sprite.size = Vector2(30, 50)
        sprite.position = Vector2(-15, -42)
        sprite.color = Color(0.45, 0.5, 0.62) if GameState.is_read(s.id) else Color(0.72, 0.78, 0.95)
        area.add_child(sprite)

        var name_label := Label.new()
        name_label.text = s.display_name
        name_label.position = Vector2(-46, -68)
        area.add_child(name_label)

        scene_root.add_child(area)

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

        var is_read := GameState.is_read(s.id)

        var sprite := ColorRect.new()
        sprite.size = Vector2(30, 50)
        sprite.position = Vector2(-15, -42)
        sprite.color = Color(0.4, 0.43, 0.52) if is_read else Color(0.74, 0.8, 0.97)
        area.add_child(sprite)

        var name_label := Label.new()
        name_label.text = s.display_name
        name_label.position = Vector2(-46, -68)
        if is_read:
            name_label.modulate = Color(1, 1, 1, 0.45)
        area.add_child(name_label)

        # Floating indicator: unread strangers can be read; read ones are marked.
        var tag := Label.new()
        tag.text = "已读" if is_read else "✦ 可阅读"
        tag.position = Vector2(-30, -92)
        tag.modulate = Color(0.6, 0.62, 0.7) if is_read else Color(1.0, 0.93, 0.6)
        area.add_child(tag)

        scene_root.add_child(area)

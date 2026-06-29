extends Control

# Draws the current edges of its parent board. The parent must expose
# edge_points() -> Array of [Vector2, Vector2].
func _draw() -> void:
    var parent := get_parent()
    if parent == null or not parent.has_method("edge_points"):
        return
    for pair in parent.edge_points():
        draw_line(pair[0], pair[1], Color(0.78, 0.85, 1.0, 0.9), 3.0)

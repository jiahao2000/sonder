extends CharacterBody2D

signal near_stranger(stranger_id: String)

@export var speed: float = 180.0
var _nearby_stranger: String = ""
var _movement_enabled: bool = true

func _ready() -> void:
    # Visual body (placeholder).
    var body := ColorRect.new()
    body.size = Vector2(24, 44)
    body.position = Vector2(-12, -38)
    body.color = Color(0.96, 0.92, 0.82)
    add_child(body)
    # Physics collision.
    var col := CollisionShape2D.new()
    var shape := CircleShape2D.new()
    shape.radius = 12.0
    col.shape = shape
    add_child(col)
    # Proximity sense area.
    var sense := Area2D.new()
    sense.name = "Sense"
    var sense_col := CollisionShape2D.new()
    var sense_shape := CircleShape2D.new()
    sense_shape.radius = 70.0
    sense_col.shape = sense_shape
    sense.add_child(sense_col)
    add_child(sense)
    sense.area_entered.connect(_on_sense_area_entered)
    sense.area_exited.connect(_on_sense_area_exited)

func set_movement_enabled(enabled: bool) -> void:
    _movement_enabled = enabled
    if not enabled:
        velocity = Vector2.ZERO

func _physics_process(_delta: float) -> void:
    if not _movement_enabled:
        return
    var dir := Input.get_vector("move_left", "move_right", "move_up", "move_down")
    velocity = dir * speed
    move_and_slide()

func _on_sense_area_entered(area: Area2D) -> void:
    if area.is_in_group("stranger"):
        _nearby_stranger = area.get_meta("stranger_id", "")
        near_stranger.emit(_nearby_stranger)

func _on_sense_area_exited(area: Area2D) -> void:
    if area.is_in_group("stranger"):
        _nearby_stranger = ""

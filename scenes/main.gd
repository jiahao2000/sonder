extends Node

# Scene layout is built in code (no per-scene .tscn) for reliability without
# the editor. Each scene_id defines its background, the player's entry point,
# the single exit (where it leads + where it sits), and stranger spawn points.
const SCENE_DEFS := {
    "subway_car": {
        "bg": Color(0.16, 0.14, 0.12),
        "entry": Vector2(240, 360),
        "exit_to": "convenience_store",
        "exit_pos": Vector2(1060, 360),
        "spawns": {"old_man": Vector2(520, 300), "art_student": Vector2(820, 410)},
    },
    "convenience_store": {
        "bg": Color(0.18, 0.20, 0.23),
        "entry": Vector2(920, 360),
        "exit_to": "subway_car",
        "exit_pos": Vector2(110, 360),
        "spawns": {"clerk": Vector2(560, 320)},
    },
}

var world: Node2D
var player: CharacterBody2D
var _current: Node2D = null
var _current_id: String = ""

func _ready() -> void:
    _ensure_input()
    world = Node2D.new()
    world.name = "World"
    add_child(world)
    player = preload("res://player/player.gd").new()
    player.name = "Player"
    world.add_child(player)
    goto_scene("subway_car")

func goto_scene(scene_id: String) -> void:
    if _current:
        _current.queue_free()
    _current_id = scene_id
    var def: Dictionary = SCENE_DEFS[scene_id]
    _current = _build_scene(scene_id, def)
    world.add_child(_current)
    world.move_child(_current, 0)   # render behind the player
    player.global_position = def["entry"]

func _build_scene(scene_id: String, def: Dictionary) -> Node2D:
    var root := Node2D.new()
    root.name = scene_id
    var bg := ColorRect.new()
    bg.size = Vector2(1152, 648)
    bg.color = def["bg"]
    bg.z_index = -10
    root.add_child(bg)
    var exit := Area2D.new()
    exit.position = def["exit_pos"]
    exit.set_meta("target_scene", def["exit_to"])
    var ec := CollisionShape2D.new()
    var es := RectangleShape2D.new()
    es.size = Vector2(60, 220)
    ec.shape = es
    exit.add_child(ec)
    var elabel := Label.new()
    elabel.text = "→ 出站口"
    elabel.position = Vector2(-30, -60)
    exit.add_child(elabel)
    root.add_child(exit)
    var target: String = def["exit_to"]
    exit.body_entered.connect(func(b: Node) -> void:
        if b == player:
            goto_scene(target))
    return root

func _ensure_input() -> void:
    _add_action("move_up", [KEY_W, KEY_UP])
    _add_action("move_down", [KEY_S, KEY_DOWN])
    _add_action("move_left", [KEY_A, KEY_LEFT])
    _add_action("move_right", [KEY_D, KEY_RIGHT])
    _add_action("interact", [KEY_ENTER, KEY_SPACE])

func _add_action(action: String, keys: Array) -> void:
    if InputMap.has_action(action):
        return
    InputMap.add_action(action)
    for k in keys:
        var ev := InputEventKey.new()
        ev.physical_keycode = k
        InputMap.action_add_event(action, ev)

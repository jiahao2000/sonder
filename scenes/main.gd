extends Node

# Scene layout is built in code (no per-scene .tscn) for reliability without
# the editor. Each scene_id defines its background, the player's entry point,
# the single exit (where it leads + where it sits), and stranger spawn points.
const SCENE_DEFS := {
    "subway_car": {
        "name": "末班地铁车厢",
        "bg": Color(0.16, 0.14, 0.12),
        "floor": Color(0.20, 0.18, 0.15),
        "entry": Vector2(240, 360),
        "exit_to": "convenience_store",
        "exit_pos": Vector2(1060, 360),
        "spawns": {"old_man": Vector2(520, 300), "art_student": Vector2(820, 410)},
    },
    "convenience_store": {
        "name": "地铁口 · 24h 便利店",
        "bg": Color(0.18, 0.20, 0.23),
        "floor": Color(0.23, 0.25, 0.28),
        "entry": Vector2(920, 360),
        "exit_to": "subway_car",
        "exit_pos": Vector2(110, 360),
        "spawns": {"clerk": Vector2(560, 320)},
    },
}

var world: Node2D
var player: CharacterBody2D
var ui_layer: CanvasLayer
var field: Control
var board: Control
var narrator: Control
var star_map: Control
var lib: ContentLibrary
var _current: Node2D = null
var _current_id: String = ""

func _ready() -> void:
    _ensure_input()
    lib = ContentLibrary.new()
    lib.load_files("res://data/content/strangers.json", "res://data/content/connections.json")
    GameState.load_game()

    world = Node2D.new()
    world.name = "World"
    add_child(world)
    player = preload("res://player/player.gd").new()
    player.name = "Player"
    player.near_stranger.connect(_on_near_stranger)
    world.add_child(player)

    ui_layer = CanvasLayer.new()
    ui_layer.name = "UILayer"
    add_child(ui_layer)
    field = preload("res://systems/fragment_field.gd").new()
    field.name = "FragmentField"
    field.size = Vector2(1152, 648)
    field.visible = false
    ui_layer.add_child(field)

    board = preload("res://systems/arrangement_board.gd").new()
    board.name = "ArrangementBoard"
    board.size = Vector2(1152, 648)
    board.visible = false
    ui_layer.add_child(board)

    narrator = preload("res://systems/narrator.gd").new()
    narrator.name = "Narrator"
    narrator.size = Vector2(1152, 648)
    narrator.visible = false
    ui_layer.add_child(narrator)

    star_map = preload("res://systems/star_map.gd").new()
    star_map.name = "StarMap"
    star_map.size = Vector2(1152, 648)
    star_map.visible = false
    star_map.narrator = narrator
    ui_layer.add_child(star_map)

    field.capture_complete.connect(func(s: StrangerData) -> void: board.open(s))
    board.solved.connect(_on_stranger_solved)

    # Freeze player movement whenever any modal is open, so the player can't
    # wander into a scene exit mid-narration or click through to the world.
    for modal in [field, board, narrator, star_map]:
        modal.visibility_changed.connect(_refresh_input_block)

    goto_scene("subway_car")

func _refresh_input_block() -> void:
    var blocked: bool = field.visible or board.visible or narrator.visible or star_map.visible
    player.set_movement_enabled(not blocked)

func _unhandled_input(event: InputEvent) -> void:
    if event.is_action_pressed("interact"):
        if field.visible or board.visible or narrator.visible or star_map.visible:
            return
        if GameState.read_count() > 0:
            star_map.open(lib)

func _on_near_stranger(stranger_id: String) -> void:
    if GameState.is_read(stranger_id):
        return
    if field.visible or board.visible or narrator.visible:
        return
    field.show_for(lib.strangers[stranger_id])

func _on_stranger_solved(s: StrangerData) -> void:
    GameState.mark_read(s.id)
    GameState.save()
    narrator.reveal(s.insight_text)

func goto_scene(scene_id: String) -> void:
    if _current:
        _current.queue_free()
    _current_id = scene_id
    var def: Dictionary = SCENE_DEFS[scene_id]
    _current = _build_scene(scene_id, def)
    world.add_child(_current)
    world.move_child(_current, 0)   # render behind the player
    player.global_position = def["entry"]
    SceneController.spawn_for_scene(_current, scene_id, lib, def["spawns"])

func _build_scene(scene_id: String, def: Dictionary) -> Node2D:
    var root := Node2D.new()
    root.name = scene_id
    var bg := ColorRect.new()
    bg.size = Vector2(1152, 648)
    bg.color = def["bg"]
    bg.z_index = -10
    root.add_child(bg)

    var floor_band := ColorRect.new()
    floor_band.size = Vector2(1152, 200)
    floor_band.position = Vector2(0, 448)
    floor_band.color = def["floor"]
    floor_band.z_index = -9
    root.add_child(floor_band)

    var scene_title := Label.new()
    scene_title.text = def["name"]
    scene_title.position = Vector2(40, 32)
    scene_title.modulate = Color(1, 1, 1, 0.7)
    root.add_child(scene_title)

    var hint := Label.new()
    hint.text = "WASD / 方向键移动 · 走近发光的人阅读 · Enter 打开星图"
    hint.position = Vector2(40, 64)
    hint.modulate = Color(1, 1, 1, 0.4)
    root.add_child(hint)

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
    _add_action("interact", [KEY_ENTER])

func _add_action(action: String, keys: Array) -> void:
    if InputMap.has_action(action):
        return
    InputMap.add_action(action)
    for k in keys:
        var ev := InputEventKey.new()
        ev.physical_keycode = k
        InputMap.action_add_event(action, ev)

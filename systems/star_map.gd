extends Control

var _lib: ContentLibrary
var _selected: String = ""
var _edges: Array = []                 # Array of ["sid:fid", "sid:fid"]
var _nodes: Dictionary = {}            # "sid:fid" -> Button
var narrator: Control = null           # injected by main

var _stars_holder: Control
var _lines: Control
var _hint: Label
var _link_button: Button
var _title: Label

func _ready() -> void:
    var backdrop := ColorRect.new()
    backdrop.color = Color(0.03, 0.03, 0.06, 0.96)
    backdrop.size = Vector2(1152, 648)
    backdrop.mouse_filter = Control.MOUSE_FILTER_IGNORE
    add_child(backdrop)

    _lines = Control.new()
    _lines.set_script(preload("res://systems/edge_lines.gd"))
    _lines.size = Vector2(1152, 648)
    _lines.mouse_filter = Control.MOUSE_FILTER_IGNORE
    add_child(_lines)

    _stars_holder = Control.new()
    _stars_holder.mouse_filter = Control.MOUSE_FILTER_IGNORE
    add_child(_stars_holder)

    _title = Label.new()
    _title.text = "星图 · 你读懂的人，谁与谁在暗处相触？（点两枚碎片连线）"
    _title.position = Vector2(90, 32)
    add_child(_title)

    _hint = Label.new()
    _hint.position = Vector2(90, 600)
    _hint.modulate = Color(1, 0.9, 0.7)
    add_child(_hint)

    _link_button = Button.new()
    _link_button.text = "连连看"
    _link_button.size = Vector2(140, 44)
    _link_button.position = Vector2(842, 584)
    _link_button.pressed.connect(_on_link_pressed)
    add_child(_link_button)

    var close_button := Button.new()
    close_button.text = "返回"
    close_button.size = Vector2(120, 44)
    close_button.position = Vector2(992, 584)
    close_button.pressed.connect(func() -> void: visible = false)
    add_child(close_button)

func open(lib: ContentLibrary) -> void:
    _lib = lib
    _selected = ""
    _edges = []
    _nodes.clear()
    _hint.text = ""
    visible = true
    for c in _stars_holder.get_children():
        c.queue_free()

    var col := 0
    for sid in lib.strangers.keys():
        if not GameState.is_read(sid):
            continue
        var s: StrangerData = lib.strangers[sid]
        var sx := 90 + col * 330
        var name_label := Label.new()
        name_label.text = "✦ " + s.display_name
        name_label.position = Vector2(sx, 96)
        _stars_holder.add_child(name_label)
        var row := 0
        for f in s.fragments:
            var key: String = String(sid) + ":" + f.id
            var b := Button.new()
            b.text = f.text
            b.toggle_mode = true
            b.size = Vector2(300, 40)
            b.position = Vector2(sx, 132 + row * 48)
            b.pressed.connect(_on_node_pressed.bind(key))
            _stars_holder.add_child(b)
            _nodes[key] = b
            row += 1
        col += 1
    _lines.queue_redraw()

func edge_points() -> Array:
    var pts: Array = []
    for e in _edges:
        var a: Button = _nodes[e[0]]
        var b: Button = _nodes[e[1]]
        pts.append([a.position + a.size * 0.5, b.position + b.size * 0.5])
    return pts

func _on_node_pressed(key: String) -> void:
    if _selected == "":
        _selected = key
        return
    if _selected == key:
        _selected = ""
        _nodes[key].button_pressed = false
        return
    _toggle_edge(_selected, key)
    _nodes[_selected].button_pressed = false
    _nodes[key].button_pressed = false
    _selected = ""
    _lines.queue_redraw()

func _toggle_edge(a: String, b: String) -> void:
    for i in _edges.size():
        if GraphMatch._key(_edges[i][0], _edges[i][1]) == GraphMatch._key(a, b):
            _edges.remove_at(i)
            return
    _edges.append([a, b])

func _on_link_pressed() -> void:
    var conn: ConnectionData = _lib.connections["oranges"]
    if GraphMatch.edges_match(_edges, conn.correct_edges):
        GameState.unlock_connection("oranges")
        GameState.save()
        visible = false
        if narrator:
            narrator.reveal(conn.intersection_text)
    else:
        _hint.text = "……他们之间好像还差一条线。"

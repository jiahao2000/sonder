extends Control

signal solved(stranger: StrangerData)

var _stranger: StrangerData
var _selected: String = ""
var _edges: Array = []                 # Array of [frag_id, frag_id]
var _nodes: Dictionary = {}            # frag_id -> Button

var _nodes_holder: Control
var _lines: Control
var _hint: Label
var _read_button: Button
var _title: Label

const CENTER := Vector2(576, 312)
const RADIUS := 210.0

func _ready() -> void:
    var backdrop := ColorRect.new()
    backdrop.color = Color(0.04, 0.05, 0.09, 0.94)
    backdrop.size = Vector2(1152, 648)
    backdrop.mouse_filter = Control.MOUSE_FILTER_IGNORE
    add_child(backdrop)

    _lines = Control.new()
    _lines.set_script(preload("res://systems/edge_lines.gd"))
    _lines.size = Vector2(1152, 648)
    _lines.mouse_filter = Control.MOUSE_FILTER_IGNORE
    add_child(_lines)

    _nodes_holder = Control.new()
    _nodes_holder.mouse_filter = Control.MOUSE_FILTER_IGNORE
    add_child(_nodes_holder)

    _title = Label.new()
    _title.position = Vector2(120, 40)
    add_child(_title)

    _hint = Label.new()
    _hint.position = Vector2(120, 596)
    _hint.modulate = Color(1, 0.9, 0.7)
    add_child(_hint)

    _read_button = Button.new()
    _read_button.text = "读读看"
    _read_button.size = Vector2(140, 44)
    _read_button.position = Vector2(972, 580)
    _read_button.pressed.connect(_on_read_pressed)
    add_child(_read_button)

func open(stranger: StrangerData) -> void:
    _stranger = stranger
    _selected = ""
    _edges = []
    _nodes.clear()
    _hint.text = ""
    _title.text = "把 %s 的碎片连成一个星座（点两枚碎片连/断一条线）" % stranger.display_name
    visible = true
    for c in _nodes_holder.get_children():
        c.queue_free()
    var n := stranger.fragments.size()
    var i := 0
    for f in stranger.fragments:
        var b := Button.new()
        b.text = f.text
        b.toggle_mode = true
        b.size = Vector2(220, 56)
        var angle := TAU * float(i) / float(n) - PI / 2.0
        b.position = CENTER + Vector2(cos(angle), sin(angle)) * RADIUS - b.size * 0.5
        b.pressed.connect(_on_node_pressed.bind(f.id))
        _nodes_holder.add_child(b)
        _nodes[f.id] = b
        i += 1
    _lines.queue_redraw()

func edge_points() -> Array:
    var pts: Array = []
    for e in _edges:
        var a: Button = _nodes[e[0]]
        var b: Button = _nodes[e[1]]
        pts.append([a.position + a.size * 0.5, b.position + b.size * 0.5])
    return pts

func _on_node_pressed(frag_id: String) -> void:
    if _selected == "":
        _selected = frag_id
        return
    if _selected == frag_id:
        _selected = ""
        _nodes[frag_id].button_pressed = false
        return
    _toggle_edge(_selected, frag_id)
    _nodes[_selected].button_pressed = false
    _nodes[frag_id].button_pressed = false
    _selected = ""
    _lines.queue_redraw()

func _toggle_edge(a: String, b: String) -> void:
    for i in _edges.size():
        if GraphMatch._key(_edges[i][0], _edges[i][1]) == GraphMatch._key(a, b):
            _edges.remove_at(i)
            return
    _edges.append([a, b])

func _on_read_pressed() -> void:
    if GraphMatch.edges_match(_edges, _stranger.correct_edges):
        visible = false
        solved.emit(_stranger)
    else:
        _hint.text = "……还连不通。再看看他们之间的关系。"

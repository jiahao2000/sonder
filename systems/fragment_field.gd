extends Control

signal capture_complete(stranger: StrangerData)

var _stranger: StrangerData
var _captured: Dictionary = {}   # frag_id -> true

func show_for(stranger: StrangerData) -> void:
    _stranger = stranger
    _captured.clear()
    visible = true
    for c in get_children():
        c.queue_free()

    var backdrop := ColorRect.new()
    backdrop.color = Color(0.05, 0.05, 0.08, 0.84)
    backdrop.size = Vector2(1152, 648)
    backdrop.mouse_filter = Control.MOUSE_FILTER_IGNORE
    add_child(backdrop)

    var title := Label.new()
    title.text = "靠近了 %s …… 点亮飘散的记忆碎片" % stranger.display_name
    title.position = Vector2(120, 48)
    add_child(title)

    var legend := Label.new()
    legend.text = "碎片类型：[蓝] 画面   [紫] 心声   [橙] 物件"
    legend.position = Vector2(120, 84)
    legend.modulate = Color(1, 1, 1, 0.6)
    legend.mouse_filter = Control.MOUSE_FILTER_IGNORE
    add_child(legend)

    var i := 0
    for f in stranger.fragments:
        var b := Button.new()
        b.text = "✦"
        b.tooltip_text = f.text
        b.size = Vector2(72, 72)
        b.position = Vector2(160 + (i % 3) * 300, 160 + (i / 3) * 170)
        b.add_theme_color_override("font_color", _type_color(f.type))
        b.pressed.connect(_on_fragment_pressed.bind(f, b))
        add_child(b)
        i += 1

func _type_color(t: String) -> Color:
    match t:
        "image": return Color(0.55, 0.72, 1.0)
        "voice": return Color(0.80, 0.62, 1.0)
        "object": return Color(1.0, 0.82, 0.5)
        _: return Color(0.85, 0.85, 0.95)

func _on_fragment_pressed(f: FragmentData, btn: Button) -> void:
    if _captured.has(f.id):
        return
    _captured[f.id] = true
    btn.text = f.text
    btn.disabled = true
    btn.size = Vector2(260, 60)
    if _captured.size() == _stranger.fragments.size():
        capture_complete.emit(_stranger)
        visible = false

extends Control

signal done()

var _label: Label
var _full: String = ""
var _shown: int = 0
var _accum: float = 0.0
var _complete: bool = false
const CPS := 28.0

func _ready() -> void:
    var backdrop := ColorRect.new()
    backdrop.color = Color(0.02, 0.02, 0.04, 0.96)
    backdrop.size = Vector2(1152, 648)
    backdrop.mouse_filter = Control.MOUSE_FILTER_IGNORE
    add_child(backdrop)

    _label = Label.new()
    _label.position = Vector2(170, 210)
    _label.size = Vector2(812, 320)
    _label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    _label.mouse_filter = Control.MOUSE_FILTER_IGNORE
    add_child(_label)

    var hint := Label.new()
    hint.text = "（点击继续）"
    hint.position = Vector2(170, 560)
    hint.modulate = Color(1, 1, 1, 0.5)
    hint.mouse_filter = Control.MOUSE_FILTER_IGNORE
    add_child(hint)

    set_process(false)

func reveal(text: String) -> void:
    _full = text
    _shown = 0
    _accum = 0.0
    _complete = false
    _label.text = ""
    visible = true
    set_process(true)

func _process(delta: float) -> void:
    if _shown >= _full.length():
        set_process(false)
        if not _complete:
            _complete = true
            done.emit()
        return
    _accum += delta * CPS
    while _accum >= 1.0 and _shown < _full.length():
        _shown += 1
        _accum -= 1.0
    _label.text = _full.substr(0, _shown)

func _gui_input(event: InputEvent) -> void:
    if event is InputEventMouseButton and event.pressed:
        if _shown < _full.length():
            _shown = _full.length()
            _label.text = _full
            set_process(false)
            if not _complete:
                _complete = true
                done.emit()
        else:
            visible = false

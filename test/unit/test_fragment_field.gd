extends GutTest

const FieldScript = preload("res://systems/fragment_field.gd")

func _stranger() -> StrangerData:
    var s := StrangerData.new()
    s.id = "x"
    s.display_name = "测试"
    var a := FragmentData.new(); a.id = "a"; a.text = "A"
    var b := FragmentData.new(); b.id = "b"; b.text = "B"
    s.fragments = [a, b]
    return s

func _buttons(field: Control) -> Array:
    var out: Array = []
    for c in field.get_children():
        if c is Button:
            out.append(c)
    return out

func test_show_for_builds_one_button_per_fragment():
    var field = FieldScript.new()
    add_child_autofree(field)
    var s = _stranger()
    field.show_for(s)
    assert_true(field.visible)
    assert_eq(_buttons(field).size(), s.fragments.size())

func test_capturing_all_fragments_emits_complete_and_hides():
    var field = FieldScript.new()
    add_child_autofree(field)
    watch_signals(field)
    field.show_for(_stranger())
    for b in _buttons(field):
        b.pressed.emit()
    assert_signal_emitted(field, "capture_complete")
    assert_false(field.visible)

func test_partial_capture_does_not_complete():
    var field = FieldScript.new()
    add_child_autofree(field)
    watch_signals(field)
    field.show_for(_stranger())
    _buttons(field)[0].pressed.emit()   # only one of two
    assert_signal_not_emitted(field, "capture_complete")
    assert_true(field.visible)

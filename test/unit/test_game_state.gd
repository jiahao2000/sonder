extends GutTest

# Test the class directly (not the autoload) for isolation.
const GameStateScript = preload("res://core/game_state.gd")

func _fresh() -> Node:
    var gs = GameStateScript.new()
    add_child_autofree(gs)
    return gs

func test_mark_and_query_read():
    var gs = _fresh()
    assert_false(gs.is_read("old_man"))
    gs.mark_read("old_man")
    assert_true(gs.is_read("old_man"))
    assert_eq(gs.read_count(), 1)

func test_mark_read_is_idempotent():
    var gs = _fresh()
    gs.mark_read("old_man")
    gs.mark_read("old_man")
    assert_eq(gs.read_count(), 1)

func test_connection_unlock():
    var gs = _fresh()
    assert_false(gs.is_connection_unlocked("oranges"))
    gs.unlock_connection("oranges")
    assert_true(gs.is_connection_unlocked("oranges"))

func test_save_then_load_roundtrip():
    var gs = _fresh()
    gs.mark_read("old_man")
    gs.unlock_connection("oranges")
    gs.save("user://test_save.json")

    var gs2 = _fresh()
    gs2.load_game("user://test_save.json")
    assert_true(gs2.is_read("old_man"))
    assert_true(gs2.is_connection_unlocked("oranges"))

func test_read_signal_emitted():
    var gs = _fresh()
    watch_signals(gs)
    gs.mark_read("clerk")
    assert_signal_emitted_with_parameters(gs, "stranger_read", ["clerk"])

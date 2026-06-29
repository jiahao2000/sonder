extends GutTest

const MainScene = preload("res://scenes/main.tscn")

var main

func before_each():
    # Start from a clean, persisted-empty state so main._ready loads nothing.
    GameState.from_dict({})
    GameState.save()
    main = MainScene.instantiate()
    add_child_autofree(main)   # _ready runs synchronously here

func after_each():
    GameState.from_dict({})
    GameState.save()

func _solve(stranger_id: String) -> void:
    var s = main.lib.strangers[stranger_id]
    main.board.open(s)
    for e in s.correct_edges:
        main.board._on_node_pressed(e[0])
        main.board._on_node_pressed(e[1])
    main.board._on_read_pressed()

func test_main_boots_into_subway_with_strangers():
    assert_eq(main._current_id, "subway_car")
    var strangers := get_tree().get_nodes_in_group("stranger")
    assert_true(strangers.size() >= 2, "subway should spawn its strangers")

func test_solving_constellation_marks_read_and_reveals_insight():
    _solve("old_man")
    assert_true(GameState.is_read("old_man"))
    assert_true(main.narrator.visible)
    assert_false(main.board.visible)

func test_opening_a_modal_freezes_the_player():
    main.field.show_for(main.lib.strangers["old_man"])
    assert_false(main.player._movement_enabled)

func test_closing_all_modals_reenables_the_player():
    main.field.show_for(main.lib.strangers["old_man"])
    main.field.visible = false
    assert_true(main.player._movement_enabled)

func test_full_connection_unlocks_intersection():
    _solve("old_man")
    main.narrator.visible = false
    _solve("art_student")
    main.narrator.visible = false
    _solve("clerk")
    main.narrator.visible = false

    main.star_map.open(main.lib)
    main.star_map._on_node_pressed("old_man:oranges")
    main.star_map._on_node_pressed("art_student:sketch")
    main.star_map._on_node_pressed("art_student:sketch")
    main.star_map._on_node_pressed("clerk:pinned")
    main.star_map._on_link_pressed()

    assert_true(GameState.is_connection_unlocked("oranges"))
    assert_true(main.narrator.visible)

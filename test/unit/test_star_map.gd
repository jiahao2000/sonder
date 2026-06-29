extends GutTest

const StarMapScript = preload("res://systems/star_map.gd")

var lib: ContentLibrary

func before_each():
    GameState.from_dict({})   # reset autoload progress
    lib = ContentLibrary.new()
    lib.load_files("res://data/content/strangers.json", "res://data/content/connections.json")
    GameState.mark_read("old_man")
    GameState.mark_read("art_student")
    GameState.mark_read("clerk")

func after_each():
    # Leave the real save file fresh so a playtest starts clean.
    GameState.from_dict({})
    GameState.save()

func _make() -> Control:
    var sm = StarMapScript.new()
    add_child_autofree(sm)
    return sm

func test_correct_link_unlocks_connection():
    var sm = _make()
    sm.open(lib)
    sm._on_node_pressed("old_man:oranges")
    sm._on_node_pressed("art_student:sketch")   # edge 1
    sm._on_node_pressed("art_student:sketch")
    sm._on_node_pressed("clerk:pinned")         # edge 2
    sm._on_link_pressed()
    assert_true(GameState.is_connection_unlocked("oranges"))

func test_wrong_link_does_not_unlock():
    var sm = _make()
    sm.open(lib)
    sm._on_node_pressed("old_man:childhand")
    sm._on_node_pressed("clerk:book")           # nonsense edge
    sm._on_link_pressed()
    assert_false(GameState.is_connection_unlocked("oranges"))

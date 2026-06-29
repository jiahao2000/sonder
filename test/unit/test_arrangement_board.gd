extends GutTest

const BoardScript = preload("res://systems/arrangement_board.gd")

func _stranger() -> StrangerData:
    var s := StrangerData.new()
    s.id = "x"
    s.display_name = "测试"
    var a := FragmentData.new(); a.id = "a"; a.text = "A"
    var b := FragmentData.new(); b.id = "b"; b.text = "B"
    var c := FragmentData.new(); c.id = "c"; c.text = "C"
    s.fragments = [a, b, c]
    s.correct_edges = [["a", "b"], ["b", "c"]]
    return s

func _make_board() -> Control:
    var board = BoardScript.new()
    add_child_autofree(board)
    return board

func test_correct_connections_emit_solved():
    var board = _make_board()
    watch_signals(board)
    board.open(_stranger())
    board._on_node_pressed("a")
    board._on_node_pressed("b")   # edge a-b
    board._on_node_pressed("b")
    board._on_node_pressed("c")   # edge b-c
    board._on_read_pressed()
    assert_signal_emitted(board, "solved")

func test_wrong_connections_do_not_solve():
    var board = _make_board()
    watch_signals(board)
    board.open(_stranger())
    board._on_node_pressed("a")
    board._on_node_pressed("c")   # wrong edge a-c
    board._on_read_pressed()
    assert_signal_not_emitted(board, "solved")

func test_toggling_same_pair_removes_edge():
    var board = _make_board()
    board.open(_stranger())
    board._on_node_pressed("a")
    board._on_node_pressed("b")   # add a-b
    board._on_node_pressed("a")
    board._on_node_pressed("b")   # remove a-b
    assert_eq(board.edge_points().size(), 0)

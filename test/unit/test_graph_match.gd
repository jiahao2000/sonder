extends GutTest

func test_identical_edge_matches():
    assert_true(GraphMatch.edges_match([["a", "b"]], [["a", "b"]]))

func test_edges_are_undirected():
    assert_true(GraphMatch.edges_match([["b", "a"]], [["a", "b"]]))

func test_full_set_order_independent():
    var player = [["b", "c"], ["a", "b"]]
    var correct = [["a", "b"], ["b", "c"]]
    assert_true(GraphMatch.edges_match(player, correct))

func test_missing_edge_fails():
    assert_false(GraphMatch.edges_match([["a", "b"]], [["a", "b"], ["b", "c"]]))

func test_extra_edge_fails():
    assert_false(GraphMatch.edges_match([["a", "b"], ["b", "c"]], [["a", "b"]]))

func test_empty_both_matches():
    assert_true(GraphMatch.edges_match([], []))

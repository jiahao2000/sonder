extends GutTest

func test_fragment_holds_fields():
    var f := FragmentData.new()
    f.id = "oranges_bag"
    f.type = "object"
    f.text = "一袋橘子"
    assert_eq(f.id, "oranges_bag")
    assert_eq(f.type, "object")

func test_stranger_holds_fragments_and_edges():
    var s := StrangerData.new()
    s.id = "old_man"
    s.fragments = [FragmentData.new()]
    s.correct_edges = [["a", "b"]]
    assert_eq(s.fragments.size(), 1)
    assert_eq(s.correct_edges[0], ["a", "b"])

func test_connection_holds_edges_and_text():
    var c := ConnectionData.new()
    c.id = "oranges"
    c.correct_edges = [["old_man:bag", "art_student:sketch"]]
    c.intersection_text = "..."
    assert_eq(c.correct_edges.size(), 1)

extends GutTest

var lib: ContentLibrary

func before_each():
    lib = ContentLibrary.new()
    lib.load_files("res://data/content/strangers.json", "res://data/content/connections.json")

func test_three_strangers_loaded():
    assert_eq(lib.strangers.size(), 3)

func test_every_correct_edge_references_real_fragments():
    for s in lib.strangers.values():
        var ids := {}
        for f in s.fragments:
            ids[f.id] = true
        for e in s.correct_edges:
            assert_true(ids.has(e[0]), "%s: edge node %s missing" % [s.id, e[0]])
            assert_true(ids.has(e[1]), "%s: edge node %s missing" % [s.id, e[1]])

func test_every_constellation_is_solvable_with_its_own_edges():
    # The authored solution must validate against itself via the real validator.
    for s in lib.strangers.values():
        assert_true(GraphMatch.edges_match(s.correct_edges, s.correct_edges),
            "%s constellation should validate against itself" % s.id)

func test_connection_refs_point_at_real_fragments():
    var conn: ConnectionData = lib.connections["oranges"]
    for e in conn.correct_edges:
        for node in e:
            var parts: PackedStringArray = node.split(":")
            var sid := parts[0]
            var fid := parts[1]
            assert_true(lib.strangers.has(sid), "unknown stranger %s" % sid)
            var found := false
            for f in lib.strangers[sid].fragments:
                if f.id == fid:
                    found = true
            assert_true(found, "%s has no fragment %s" % [sid, fid])

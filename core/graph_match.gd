class_name GraphMatch

static func _key(a: String, b: String) -> String:
    return a + "|" + b if a < b else b + "|" + a

static func _edge_set(edges: Array) -> Dictionary:
    var s := {}
    for e in edges:
        s[_key(e[0], e[1])] = true
    return s

static func edges_match(player_edges: Array, correct_edges: Array) -> bool:
    var p := _edge_set(player_edges)
    var c := _edge_set(correct_edges)
    if p.size() != c.size():
        return false
    for k in c:
        if not p.has(k):
            return false
    return true

class_name ContentLibrary
extends RefCounted

var strangers: Dictionary = {}     # id -> StrangerData
var connections: Dictionary = {}   # id -> ConnectionData

func parse(strangers_arr: Array, connections_arr: Array) -> void:
    strangers.clear()
    connections.clear()
    for sd in strangers_arr:
        strangers[sd["id"]] = _build_stranger(sd)
    for cd in connections_arr:
        connections[cd["id"]] = _build_connection(cd)

func load_files(strangers_path: String, connections_path: String) -> void:
    var s_arr: Array = _read_json_array(strangers_path)
    var c_arr: Array = _read_json_array(connections_path)
    parse(s_arr, c_arr)

func strangers_in_scene(scene_id: String) -> Array:
    var out: Array = []
    for s in strangers.values():
        if s.scene_id == scene_id:
            out.append(s)
    return out

func _build_stranger(d: Dictionary) -> StrangerData:
    var s := StrangerData.new()
    s.id = d.get("id", "")
    s.display_name = d.get("display_name", "")
    s.scene_id = d.get("scene_id", "")
    s.insight_text = d.get("insight_text", "")
    s.correct_edges = d.get("correct_edges", [])
    var frags: Array[FragmentData] = []
    for fd in d.get("fragments", []):
        var f := FragmentData.new()
        f.id = fd.get("id", "")
        f.type = fd.get("type", "image")
        f.text = fd.get("text", "")
        f.asset_path = fd.get("asset_path", "")
        frags.append(f)
    s.fragments = frags
    return s

func _build_connection(d: Dictionary) -> ConnectionData:
    var c := ConnectionData.new()
    c.id = d.get("id", "")
    c.correct_edges = d.get("correct_edges", [])
    c.intersection_text = d.get("intersection_text", "")
    return c

func _read_json_array(path: String) -> Array:
    var text := FileAccess.get_file_as_string(path)
    var parsed = JSON.parse_string(text)
    return parsed if parsed is Array else []

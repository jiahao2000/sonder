extends GutTest

func _sample_strangers() -> Array:
    return [{
        "id": "old_man",
        "display_name": "提橘子的老先生",
        "scene_id": "subway_car",
        "insight_text": "他还是每周买橘子。",
        "fragments": [
            {"id": "bag", "type": "object", "text": "一袋橘子"},
            {"id": "voicemail", "type": "object", "text": "没听完的语音"}
        ],
        "correct_edges": [["bag", "voicemail"]]
    }]

func _sample_connections() -> Array:
    return [{
        "id": "oranges",
        "intersection_text": "三条人生短暂交叠。",
        "correct_edges": [["old_man:bag", "art_student:sketch"]]
    }]

func test_parse_indexes_strangers_by_id():
    var lib := ContentLibrary.new()
    lib.parse(_sample_strangers(), _sample_connections())
    assert_true(lib.strangers.has("old_man"))
    var s: StrangerData = lib.strangers["old_man"]
    assert_eq(s.display_name, "提橘子的老先生")
    assert_eq(s.fragments.size(), 2)
    assert_eq(s.fragments[0].id, "bag")

func test_parse_indexes_connections():
    var lib := ContentLibrary.new()
    lib.parse(_sample_strangers(), _sample_connections())
    assert_true(lib.connections.has("oranges"))
    assert_eq(lib.connections["oranges"].correct_edges.size(), 1)

func test_strangers_in_scene_filters():
    var lib := ContentLibrary.new()
    lib.parse(_sample_strangers(), _sample_connections())
    assert_eq(lib.strangers_in_scene("subway_car").size(), 1)
    assert_eq(lib.strangers_in_scene("nowhere").size(), 0)

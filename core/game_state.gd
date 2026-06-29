extends Node

signal stranger_read(stranger_id: String)

var _read: Dictionary = {}              # stranger_id -> true
var _connections: Dictionary = {}       # connection_id -> true

func mark_read(stranger_id: String) -> void:
    if _read.has(stranger_id):
        return
    _read[stranger_id] = true
    stranger_read.emit(stranger_id)

func is_read(stranger_id: String) -> bool:
    return _read.has(stranger_id)

func read_count() -> int:
    return _read.size()

func unlock_connection(connection_id: String) -> void:
    _connections[connection_id] = true

func is_connection_unlocked(connection_id: String) -> bool:
    return _connections.has(connection_id)

func to_dict() -> Dictionary:
    return {"read": _read.keys(), "connections": _connections.keys()}

func from_dict(d: Dictionary) -> void:
    _read.clear()
    _connections.clear()
    for id in d.get("read", []):
        _read[id] = true
    for id in d.get("connections", []):
        _connections[id] = true

func save(path: String = "user://sonder_save.json") -> void:
    var f := FileAccess.open(path, FileAccess.WRITE)
    if f == null:
        push_warning("GameState.save: could not open %s" % path)
        return
    f.store_string(JSON.stringify(to_dict()))
    f.close()

func load_game(path: String = "user://sonder_save.json") -> void:
    if not FileAccess.file_exists(path):
        return
    var text := FileAccess.get_file_as_string(path)
    var parsed = JSON.parse_string(text)
    if parsed is Dictionary:
        from_dict(parsed)

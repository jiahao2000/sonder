class_name StrangerData
extends Resource

@export var id: String = ""
@export var display_name: String = ""
@export var scene_id: String = ""
@export var fragments: Array[FragmentData] = []
@export var correct_edges: Array = []   # Array of [frag_id, frag_id]
@export var insight_text: String = ""

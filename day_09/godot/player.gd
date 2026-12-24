extends CharacterBody2D

var peer_id := 1
var tint := Color("#eaa1c7")
var manager: Node
var synchronizer := MultiplayerSynchronizer.new()

func _enter_tree() -> void:
	set_multiplayer_authority(peer_id)
	var config := SceneReplicationConfig.new()
	config.add_property(NodePath(".:position"))
	config.property_set_replication_mode(NodePath(".:position"), SceneReplicationConfig.REPLICATION_MODE_ALWAYS)
	synchronizer.replication_config = config
	synchronizer.root_path = NodePath("..")
	synchronizer.replication_interval = 0.05
	synchronizer.set_multiplayer_authority(peer_id)
	add_child(synchronizer)

func _physics_process(_delta: float) -> void:
	if not is_multiplayer_authority():
		return
	var moving := Input.get_vector("ui_left", "ui_right", "ui_up", "ui_down")
	if manager.testing and manager.test_running and manager.age < 1.8:
		moving = Vector2.RIGHT if peer_id == 1 else Vector2.LEFT
	velocity = moving * 150
	move_and_slide()
	position = position.clamp(Vector2(50, 140), Vector2(910, 550))

func _unhandled_input(event: InputEvent) -> void:
	if is_multiplayer_authority() and event is InputEventMouseButton and event.pressed and event.button_index == MOUSE_BUTTON_LEFT:
		manager.request_throw(peer_id, position.direction_to(get_global_mouse_position()))

func _draw() -> void:
	var ink := Color("#744567")
	for side in [-1, 1]:
		draw_colored_polygon(PackedVector2Array([Vector2(side * 5, -12), Vector2(side * 14, -27), Vector2(side * 19, -6)]), ink)
	draw_circle(Vector2.ZERO, 19, ink)
	draw_circle(Vector2.ZERO, 16, tint)
	for side in [-1, 1]:
		draw_circle(Vector2(side * 6, -2), 2, ink)
		draw_circle(Vector2(side * 10, 5), 3, Color("#f6c0d8"))
	draw_circle(Vector2(0, 4), 2, ink)
	draw_string(ThemeDB.fallback_font, Vector2(-30, 40), str(peer_id), HORIZONTAL_ALIGNMENT_CENTER, 60, 13, ink)

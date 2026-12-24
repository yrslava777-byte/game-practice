extends Node2D

const CAPACITY := 24

class Shot extends Node2D:
	var remaining := 0.0
	var motion := Vector2.ZERO

	func _draw() -> void:
		draw_line(-motion.normalized() * 10, Vector2.ZERO, Color("#c95695"), 3, true)
		draw_circle(Vector2.ZERO, 3, Color("#a963c9"))

var free_shots: Array[Shot] = []
var active: Array[Shot] = []
var peak := 0
var skipped := 0

func _ready() -> void:
	for i in CAPACITY:
		var shot := Shot.new()
		add_child(shot)
		shot.hide()
		free_shots.append(shot)
	Performance.add_custom_monitor("Station/Active bullets", func(): return active.size())

func fire(origin: Vector2, direction: Vector2) -> void:
	if free_shots.is_empty():
		skipped += 1
		return
	var shot: Shot = free_shots.pop_back()
	shot.position = origin
	shot.motion = direction * 530.0
	shot.remaining = 0.9
	shot.show()
	shot.queue_redraw()
	active.append(shot)
	peak = maxi(peak, active.size())

func update(delta: float, targets: Array, on_hit: Callable) -> void:
	for index in range(active.size() - 1, -1, -1):
		var shot := active[index]
		var start := shot.position
		shot.position += shot.motion * delta
		shot.remaining -= delta
		for target in targets:
			if not target.is_queued_for_deletion() and Geometry2D.get_closest_point_to_segment(target.position, start, shot.position).distance_to(target.position) < 18.0:
				on_hit.call(target)
				shot.remaining = 0
				break
		if shot.remaining <= 0:
			shot.hide()
			active.remove_at(index)
			free_shots.append(shot)

func _exit_tree() -> void:
	Performance.remove_custom_monitor("Station/Active bullets")

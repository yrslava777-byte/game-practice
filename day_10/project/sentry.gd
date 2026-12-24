extends Node2D
enum Mode {IDLE, CHASE, ATTACK}

var mode := Mode.IDLE
var facing := Vector2.LEFT
var cooldown := 0.0
var trace := false
var transitions: Array[int] = []

func sees(offset: Vector2, radius: float, fov: float) -> bool:
	var dot := facing.dot(offset.normalized())
	if trace:
		print("to=", offset, " dot=", dot)
	return not offset.is_zero_approx() and offset.length() <= radius and dot >= cos(deg_to_rad(fov * 0.5))

func enter(next: int) -> void:
	mode = next
	transitions.append(next)
	if next == Mode.ATTACK:
		cooldown = 0.0

func exit(previous: int) -> void:
	if previous == Mode.ATTACK:
		cooldown = 0.0

func update(delta: float, target: Node2D, cfg, damage: Callable) -> void:
	var to := target.position - position
	var distance := to.length()
	var next := Mode.IDLE
	if sees(to, cfg.sight_range, cfg.fov_deg):
		next = Mode.ATTACK if distance < 38.0 else Mode.CHASE
	if next != mode:
		exit(mode)
		enter(next)
	if mode != Mode.IDLE and not to.is_zero_approx():
		facing = to.normalized()
		rotation = to.angle()
	if mode == Mode.CHASE:
		position += facing * minf(delta * cfg.enemy_speed, distance)
	elif mode == Mode.ATTACK:
		cooldown -= delta
		if cooldown <= 0.0:
			damage.call(1)
			cooldown = 0.85
	queue_redraw()

func _draw() -> void:
	var color := Color("#c45491") if mode != Mode.IDLE else Color("#8a62ae")
	draw_line(Vector2(-12, 0), Vector2(-24, 5), color, 2.5, true)
	draw_circle(Vector2.ZERO, 14, color, true, -1, true)
	draw_circle(Vector2(1, -10), 6, color, true, -1, true)
	draw_circle(Vector2(1, 10), 6, color, true, -1, true)
	draw_circle(Vector2(2, -10), 3, Color("#f9bfd9"), true, -1, true)
	draw_circle(Vector2(2, 10), 3, Color("#f9bfd9"), true, -1, true)
	draw_circle(Vector2(6, -4), 2, Color("#fff3fa"), true, -1, true)
	draw_circle(Vector2(6, 4), 2, Color("#fff3fa"), true, -1, true)
	draw_circle(Vector2(14, 0), 3, Color("#733958"), true, -1, true)

extends Node2D

const Sentry = preload("res://sentry.gd")
const Pool = preload("res://pool.gd")
const Health = preload("res://health.gd")
const Feedback = preload("res://feedback.gd")
@export var settings: Resource = preload("res://balance.gd").new()

class Pilot extends CharacterBody2D:
	var aim := Vector2.RIGHT
	func _draw() -> void:
		var outline := Color("#774967")
		var fur := Color("#fff1da")
		for side in [-1, 1]:
			var ear := PackedVector2Array([Vector2(side * 5, -10), Vector2(side * 13, -24), Vector2(side * 17, -7)])
			draw_colored_polygon(ear, outline)
			var inner := PackedVector2Array([Vector2(side * 8, -11), Vector2(side * 13, -20), Vector2(side * 15, -9)])
			draw_colored_polygon(inner, Color("#f7b3d2"))
		draw_circle(Vector2.ZERO, 16, outline, true, -1, true)
		draw_circle(Vector2.ZERO, 14, fur, true, -1, true)
		for side in [-1, 1]:
			draw_circle(Vector2(side * 5, -2), 2, outline, true, -1, true)
			draw_circle(Vector2(side * 9, 4), 2.7, Color("#f7b3d2"), true, -1, true)
		draw_circle(Vector2(0, 3), 1.6, outline, true, -1, true)
		draw_arc(Vector2(0, 5), 3, 0, PI, 12, outline, 1.2, true)
		draw_circle(aim * 22, 2.4, Color("#c95695"), true, -1, true)

enum GameState {PLAYING, WON, LOST}
var state := GameState.PLAYING
var pilot := Pilot.new()
var camera := Camera2D.new()
var health := Health.new()
var pool := Pool.new()
var sentries: Array = []
var cells: Array[Vector2] = [Vector2(470, 235), Vector2(700, 430), Vector2(910, 260)]
var hud: Label
var status: Label
var feedback
var elapsed := 0.0
var fire_delay := 0.0
var flash := 0.0
var shots := 0
var moved := 0
var taken := 0
var drill := false
var arena := Rect2(90, 100, 970, 475)

func _ready() -> void:
	for entry in [["left", KEY_A], ["right", KEY_D], ["up", KEY_W], ["down", KEY_S]]:
		if InputMap.has_action(entry[0]):
			continue
		InputMap.add_action(entry[0])
		var key := InputEventKey.new()
		key.physical_keycode = entry[1]
		InputMap.action_add_event(entry[0], key)
	pilot.position = Vector2(225, 325)
	add_child(pilot)
	camera.position = pilot.position
	add_child(camera)
	add_child(pool)
	health.value = settings.health
	add_child(health)
	health.changed.connect(func(_value): flash = 0.22)
	make_hud()
	for point in [Vector2(530, 330), Vector2(810, 250), Vector2(920, 450)]:
		var sentry := Sentry.new()
		sentry.position = point
		sentry.rotation = PI
		sentries.append(sentry)
		add_child(sentry)
	var args := OS.get_cmdline_user_args()
	if "--verify" in args:
		drill = true
		call_deferred("verify")
	elif "--bench-before" in args or "--bench-after" in args:
		drill = true
		call_deferred("benchmark", "--bench-after" in args)

func make_hud() -> void:
	var layer := CanvasLayer.new()
	add_child(layer)
	var panel := ColorRect.new()
	panel.color = Color("#743b68")
	panel.position = Vector2(18, 18)
	panel.size = Vector2(924, 77)
	layer.add_child(panel)
	hud = add_label(layer, Vector2(34, 30), 22, "")
	var health_label := add_label(layer, Vector2(740, 30), 20, "")
	add_label(layer, Vector2(34, 62), 15, "WASD — движение  ·  ЛКМ — конфетти  ·  R — заново  ·  F3 — обзор мышек")
	status = add_label(layer, Vector2(285, 512), 24, "")
	feedback = Feedback.new()
	feedback.health = health
	feedback.label = health_label
	add_child(feedback)

func add_label(layer: CanvasLayer, point: Vector2, font_size: int, value: String) -> Label:
	var label := Label.new()
	label.position = point
	label.add_theme_font_size_override("font_size", font_size)
	label.add_theme_color_override("font_color", Color("#fff6fb"))
	label.text = value
	layer.add_child(label)
	return label

func _unhandled_key_input(event: InputEvent) -> void:
	if event.is_pressed() and not event.is_echo():
		if event.physical_keycode == KEY_R:
			get_tree().reload_current_scene()
		if event.physical_keycode == KEY_F3:
			for sentry in sentries:
				sentry.trace = not sentry.trace

func _physics_process(delta: float) -> void:
	if not drill and state == GameState.PLAYING:
		tick(delta, Input.get_vector("left", "right", "up", "down"), get_global_mouse_position(), Input.is_mouse_button_pressed(MOUSE_BUTTON_LEFT))
	hud.text = "КОШАЧЬЯ ВЕЧЕРИНКА      УКРАШЕНИЯ %d/3       %02d С" % [taken, ceili(maxf(0, settings.round_seconds - elapsed))]
	queue_redraw()

func _process(delta: float) -> void:
	camera.position = smooth_camera(camera.position, pilot.position, delta)
	flash = maxf(0, flash - delta)
	camera.offset = Vector2(sin(elapsed * 100) * flash * 20, 0)

func smooth_camera(start: Vector2, target: Vector2, delta: float) -> Vector2:
	return start.lerp(target, 1.0 - exp(-8.0 * delta))

func move_pilot(direction: Vector2) -> void:
	pilot.velocity = direction * settings.player_speed
	pilot.move_and_slide()
	pilot.position = pilot.position.clamp(arena.position + Vector2(20, 20), arena.end - Vector2(20, 20))

func tick(delta: float, movement: Vector2, target: Vector2, firing: bool) -> void:
	elapsed += delta
	if not movement.is_zero_approx():
		moved += 1
	move_pilot(movement)
	var aim := target - pilot.position
	if not aim.is_zero_approx():
		pilot.aim = aim.normalized()
	pilot.queue_redraw()
	fire_delay -= delta
	if firing and fire_delay <= 0:
		pool.fire(pilot.position, pilot.aim)
		shots += 1
		fire_delay = settings.shot_cooldown
	for sentry in sentries:
		sentry.update(delta, pilot, settings, health.damage)
	pool.update(delta, sentries, remove_sentry)
	for index in range(cells.size() - 1, -1, -1):
		if cells[index].distance_to(pilot.position) < 25:
			cells.remove_at(index)
			taken += 1
			flash = 0.09
	if health.value <= 0 or elapsed >= settings.round_seconds:
		state = GameState.LOST
		status.text = "ПОПРОБУЙ ЕЩЁ РАЗ  ·  R"
	elif cells.is_empty() and pilot.position.distance_to(Vector2(985, 325)) < 45:
		state = GameState.WON
		status.text = "ВЕЧЕРИНКА ГОТОВА!  ·  R"
	if state != GameState.PLAYING:
		print("PLAYTEST result=", GameState.keys()[state], " time=", elapsed, " move_ticks=", moved, " shots=", shots, " pickups=", taken)

func remove_sentry(sentry: Node2D) -> void:
	sentries.erase(sentry)
	sentry.queue_free()

func _draw() -> void:
	draw_rect(Rect2(-2000, -2000, 4000, 4000), Color("#f3d9ee"))
	draw_rect(arena, Color("#fff0f8"))
	for x in range(90, 1061, 32):
		draw_line(Vector2(x, 100), Vector2(x, 575), Color("#f2d9ed"))
	for y in range(100, 576, 32):
		draw_line(Vector2(90, y), Vector2(1060, y), Color("#f2d9ed"))
	draw_rect(arena, Color("#d99bbb"), false, 3)
	draw_rect(Rect2(952, 292, 66, 66), Color("#e179ae") if cells.is_empty() else Color("#ab7896"), false, 3)
	draw_string(ThemeDB.fallback_font, Vector2(953, 281), "СТОЛ", HORIZONTAL_ALIGNMENT_LEFT, -1, 16, Color("#764061"))
	for x in range(120, 1040, 70):
		draw_circle(Vector2(x, 117), 5, Color("#eea6c5"), true, -1, true)
		draw_circle(Vector2(x + 24, 558), 4, Color("#c9a0e9"), true, -1, true)
	for point in cells:
		var color := Color("#b865bf")
		draw_colored_polygon(PackedVector2Array([point, point + Vector2(-14, -8), point + Vector2(-14, 8)]), color)
		draw_colored_polygon(PackedVector2Array([point, point + Vector2(14, -8), point + Vector2(14, 8)]), color)
		draw_circle(point, 4, Color("#e88bb9"), true, -1, true)
	for sentry in sentries:
		if sentry.trace:
			draw_arc(sentry.position, settings.sight_range, sentry.facing.angle() - deg_to_rad(settings.fov_deg / 2), sentry.facing.angle() + deg_to_rad(settings.fov_deg / 2), 24, Color("#e6a56a"), 2, true)

func feedback_label() -> Label:
	var layer := CanvasLayer.new()
	add_child(layer)
	return add_label(layer, Vector2(740, 30), 20, "")

func verify() -> void:
	await get_tree().physics_frame
	var lengths: Array[float] = []
	for diagonal in [false, true]:
		pilot.position = Vector2(225, 200)
		var origin := pilot.position
		Input.action_press("right")
		if diagonal:
			Input.action_press("down")
		for i in 60:
			await get_tree().physics_frame
			move_pilot(Input.get_vector("left", "right", "up", "down"))
		Input.action_release("right")
		Input.action_release("down")
		lengths.append(origin.distance_to(pilot.position))
	print("VECTOR ", lengths)
	assert(absf(lengths[0] - lengths[1]) < 0.02)
	for fps in [30, 144]:
		Engine.max_fps = fps
		var point := Vector2.ZERO
		for i in fps:
			await get_tree().process_frame
			point = smooth_camera(point, Vector2(100, 0), 1.0 / fps)
		print("CAMERA fps=", fps, " x=", point.x)
		assert(absf(point.x - 99.96645) < 0.01)
	Engine.max_fps = 0
	var sentry = sentries[0]
	sentry.trace = true
	sentry.facing = Vector2.RIGHT
	assert(sentry.sees(Vector2(60, 0), settings.sight_range, settings.fov_deg))
	assert(not sentry.sees(Vector2(-60, 0), settings.sight_range, settings.fov_deg))
	assert(not sentry.sees(Vector2.ZERO, settings.sight_range, settings.fov_deg))
	sentry.trace = false
	for offset in [Vector2(80, 0), Vector2(20, 0), Vector2(-80, 0)]:
		pilot.position = sentry.position + offset
		sentry.update(0.0, pilot, settings, func(_amount): pass)
	print("STATE ", sentry.transitions)
	assert(sentry.transitions == [1, 2, 0])
	for tick_index in 600:
		pool.fire(Vector2.ZERO, Vector2.RIGHT)
		pool.update(1.0 / 60.0, [], func(_target): pass)
	print("POOL 10 seconds: peak=", pool.peak, " skipped=", pool.skipped)
	assert(pool.peak == 24 and pool.skipped > 0)
	pool.update(1.0, [], func(_target): pass)
	assert(pool.active.is_empty())
	health.damage(1)
	assert(feedback.hits == 1 and feedback.hud_updates == 2)
	feedback.queue_free()
	await get_tree().process_frame
	assert(health.changed.get_connections().size() == 1)
	var replacement := Feedback.new()
	replacement.health = health
	replacement.label = feedback_label()
	add_child(replacement)
	health.damage(1)
	assert(replacement.hits == 1 and replacement.hud_updates == 2)
	print("OBSERVER disconnected and reattached: one HUD event and one sound")
	for multiplier in [1.0, 0.8, 1.2, 0.8]:
		settings.player_speed = 230 * multiplier
		pilot.position = Vector2(225, 325)
		var count := 0
		while pilot.position.x < 455:
			await get_tree().physics_frame
			move_pilot(Vector2.RIGHT)
			count += 1
		print("BALANCE speed=", settings.player_speed, " seconds=", count / 60.0)
	settings.player_speed = 230
	pilot.position = Vector2(225, 325)
	health.value = settings.health
	taken = 0
	var steps = cells.duplicate()
	steps.append(Vector2(985, 325))
	for destination in steps:
		while pilot.position.distance_to(destination) > 16 and state == GameState.PLAYING:
			await get_tree().physics_frame
			var moving: Vector2 = pilot.position.direction_to(destination)
			tick(1.0 / 60, moving, destination, true)
	assert(state == GameState.WON)
	state = GameState.PLAYING
	elapsed = settings.round_seconds - 0.01
	tick(1.0 / 60, Vector2.ZERO, pilot.position, false)
	assert(state == GameState.LOST)
	print("VERIFY PASS: win and timeout")
	get_tree().quit()

func benchmark(optimized: bool) -> void:
	var temporary: Array[Node2D] = []
	var samples: Array[float] = []
	var peak_nodes := 0
	var peak_memory := 0.0
	if not optimized:
		pool.queue_free()
	var last_frame := Time.get_ticks_usec()
	for tick_index in 720:
		await get_tree().process_frame
		var now := Time.get_ticks_usec()
		var frame_ms := (now - last_frame) / 1000.0
		last_frame = now
		if optimized:
			pool.update(1.0 / 60, [], func(_target): pass)
			pool.fire(Vector2(280, 320), Vector2.RIGHT)
		else:
			if temporary.size() > 0 and tick_index - int(temporary[0].get_meta("born")) >= 54:
				temporary.pop_front().queue_free()
			for active_shot in temporary:
				active_shot.position += active_shot.motion / 60.0
			if temporary.size() < Pool.CAPACITY:
				var shot := Pool.Shot.new()
				shot.position = Vector2(280, 320)
				shot.motion = Vector2(530, 0)
				shot.set_meta("born", tick_index)
				add_child(shot)
				temporary.append(shot)
		if tick_index >= 120:
			samples.append(frame_ms)
			peak_nodes = maxi(peak_nodes, int(Performance.get_monitor(Performance.OBJECT_NODE_COUNT)))
			peak_memory = maxf(peak_memory, Performance.get_monitor(Performance.MEMORY_STATIC))
	var mean_ms: float = samples.reduce(func(total, v): return total + v, 0.0) / samples.size()
	print("BENCH pooled=", optimized, " mean_ms=", mean_ms, " max_ms=", samples.max(), " nodes=", peak_nodes, " memory_bytes=", peak_memory)
	var overlay := CanvasLayer.new()
	add_child(overlay)
	var background := ColorRect.new()
	background.color = Color("#171b30")
	background.position = Vector2(45, 122)
	background.size = Vector2(870, 350)
	overlay.add_child(background)
	add_label(overlay, Vector2(65, 145), 26, "МОНИТОР КАДРА  /  " + ("ПУЛ" if optimized else "СОЗДАНИЕ ПУЛЬ"))
	add_label(overlay, Vector2(65, 195), 19, "Среднее %.2f мс   Максимум %.2f мс   Узлы %d   Память %.2f МиБ" % [mean_ms, samples.max(), peak_nodes, peak_memory / 1048576.0])
	var plot := Line2D.new()
	plot.default_color = Color("#67e6c6")
	plot.width = 2
	for i in samples.size():
		plot.add_point(Vector2(67 + i * 1.36, 445 - 190 * samples[i] / maxf(1, samples.max())))
	overlay.add_child(plot)
	await get_tree().process_frame
	await get_tree().process_frame
	var filename := "after.png" if optimized else "before.png"
	var image := get_viewport().get_texture().get_image()
	if image != null and not image.is_empty():
		image.save_png(ProjectSettings.globalize_path("res://../" + filename))
	var csv := FileAccess.open(ProjectSettings.globalize_path("res://../" + filename.get_basename() + ".csv"), FileAccess.WRITE)
	csv.store_csv_line(PackedStringArray(["frame_ms"]))
	for value in samples:
		csv.store_csv_line(PackedStringArray([str(value)]))
	csv.close()
	get_tree().quit()

extends SceneTree

func _initialize() -> void:
	call_deferred("run_checks")

func run_checks() -> void:
	var requested := int(OS.get_cmdline_user_args()[0])
	Engine.max_fps = requested
	change_scene_to_file("res://main.tscn")
	await scene_changed
	var original = current_scene
	original.drill = true
	await process_frame
	original.camera.position = Vector2(225, 325)
	original.pilot.position = Vector2(525, 325)
	var start := Time.get_ticks_usec()
	var frames := 0
	while Time.get_ticks_usec() - start < 1000000:
		await process_frame
		frames += 1
	var seconds := (Time.get_ticks_usec() - start) / 1000000.0
	print("CAMERA requested=", requested, " actual=", frames/seconds, " camera=", original.camera.position, " target=", original.pilot.position)
	assert(original.camera.position.distance_to(original.pilot.position) < 1)
	original.health.damage(1)
	assert(original.feedback.hud_updates == 2 and original.feedback.hits == 1)
	var old_feedback: WeakRef = weakref(original.feedback)
	reload_current_scene()
	await scene_changed
	var restarted = current_scene
	restarted.drill = true
	await process_frame
	assert(old_feedback.get_ref() == null)
	assert(restarted.health.value == restarted.settings.health)
	assert(restarted.taken == 0 and restarted.cells.size() == 3)
	restarted.health.damage(1)
	assert(restarted.feedback.hud_updates == 2 and restarted.feedback.hits == 1)
	assert(restarted.health.changed.get_connections().size() == 3)
	print("RELOAD PASS: fresh health and cells; one HUD update and one sound callback")
	quit()

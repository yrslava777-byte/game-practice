extends Node2D

const PORT := 7777
const Player = preload("res://player.gd")
var players := Node2D.new()
var spawner := MultiplayerSpawner.new()
var label := Label.new()
var input := LineEdit.new()
var notice := Label.new()
var last_throw := {}
var particles: Array = []
var age := 0.0
var testing := false
var valid_shots := 0
var rejected := 0
var disconnected_seen := false
var started := false
var snapshot_done := false
var test_finished := false
var test_running := false
var test_ready_sent := false
var test_pending := false

func _ready() -> void:
	players.name = "Players"
	add_child(players)
	spawner.name = "MultiplayerSpawner"
	spawner.spawn_path = NodePath("../Players")
	spawner.spawn_function = make_player
	add_child(spawner)
	multiplayer.peer_connected.connect(peer_joined)
	multiplayer.peer_disconnected.connect(peer_left)
	multiplayer.connected_to_server.connect(func(): label.text = "Подключено к серверу")
	multiplayer.connection_failed.connect(func(): label.text = "Не удалось подключиться")
	multiplayer.server_disconnected.connect(func():
		label.text = "Сервер отключился"
		for child in players.get_children():
			child.queue_free()
	)
	make_ui()
	var args := OS.get_cmdline_user_args()
	testing = "--verify-network" in args
	if "--server" in args:
		host_game()
	elif "--join" in args:
		var index := args.find("--join")
		join_game(args[index + 1] if index + 1 < args.size() else "127.0.0.1")

func make_ui() -> void:
	var canvas := CanvasLayer.new()
	add_child(canvas)
	label.position = Vector2(30, 22)
	label.add_theme_font_size_override("font_size", 22)
	label.add_theme_color_override("font_color", Color("#75345e"))
	label.text = "Кошачья вечеринка — игра вдвоём"
	canvas.add_child(label)
	var host := Button.new()
	host.text = "Создать комнату"
	host.position = Vector2(30, 60)
	host.pressed.connect(host_game)
	canvas.add_child(host)
	input.position = Vector2(245, 60)
	input.size.x = 200
	input.text = "127.0.0.1"
	canvas.add_child(input)
	var join := Button.new()
	join.position = Vector2(470, 60)
	join.text = "Подключиться"
	join.pressed.connect(func(): join_game(input.text.strip_edges()))
	canvas.add_child(join)
	notice.position = Vector2(30, 110)
	notice.add_theme_color_override("font_color", Color("#75345e"))
	notice.text = "Стрелки — ходить. ЛКМ — конфетти. Для второго окна укажите 127.0.0.1."
	canvas.add_child(notice)

func host_game() -> void:
	if started:
		return
	var peer := ENetMultiplayerPeer.new()
	var result := peer.create_server(PORT, 8)
	if result != OK:
		label.text = "Порт занят: " + error_string(result)
		return
	started = true
	multiplayer.multiplayer_peer = peer
	spawner.spawn(1)
	label.text = "Сервер запущен. Пригласите второго игрока."
	print("HOST_READY port=", PORT)

func join_game(ip: String) -> void:
	if started:
		return
	var peer := ENetMultiplayerPeer.new()
	var result := peer.create_client(ip, PORT)
	if result != OK:
		label.text = "Ошибка подключения: " + error_string(result)
		return
	started = true
	multiplayer.multiplayer_peer = peer
	label.text = "Подключение..."

func make_player(data: Variant) -> Node:
	var actor := Player.new()
	actor.peer_id = int(data)
	actor.name = str(actor.peer_id)
	actor.manager = self
	actor.position = Vector2(200, 320) if actor.peer_id == 1 else Vector2(700, 320)
	actor.tint = Color("#ffc998") if actor.peer_id == 1 else Color("#cda6ec")
	return actor

func peer_joined(id: int) -> void:
	print("PEER_CONNECTED ", id)
	if multiplayer.is_server():
		spawner.spawn(id)

func peer_left(id: int) -> void:
	print("PEER_DISCONNECTED ", id)
	last_throw.erase(id)
	if multiplayer.is_server():
		var actor := players.get_node_or_null(str(id))
		if actor:
			actor.queue_free()
		disconnected_seen = true

func request_throw(id: int, direction: Vector2) -> void:
	throw_confetti.rpc_id(1, id, direction)

@rpc("any_peer", "call_local", "reliable")
func throw_confetti(id: int, direction: Vector2) -> void:
	if not multiplayer.is_server():
		return
	var sender := multiplayer.get_remote_sender_id()
	if sender == 0:
		sender = multiplayer.get_unique_id()
	var actor := players.get_node_or_null(str(sender))
	if id != sender or actor == null or not direction.is_finite() or direction.length() < 0.1 or direction.length() > 1.01:
		rejected += 1
		print("REJECT sender=", sender, " claimed=", id)
		return
	var now := Time.get_ticks_msec()
	if now - int(last_throw.get(sender, -1000)) < 250:
		rejected += 1
		print("REJECT cooldown sender=", sender)
		return
	last_throw[sender] = now
	valid_shots += 1
	display_confetti.rpc(sender, actor.position, direction.normalized())
	print("ACTION_ACCEPTED sender=", sender)

@rpc("authority", "call_local", "reliable")
func display_confetti(sender: int, origin: Vector2, direction: Vector2) -> void:
	particles.append({"position": origin, "direction": direction, "life": 0.8})
	print("ACTION_VISIBLE receiver=", multiplayer.get_unique_id(), " sender=", sender)

func _process(delta: float) -> void:
	age += delta
	for index in range(particles.size() - 1, -1, -1):
		particles[index].position += particles[index].direction * delta * 300
		particles[index].life -= delta
		if particles[index].life <= 0:
			particles.remove_at(index)
	queue_redraw()
	if testing and started and players.get_child_count() == 2 and not test_ready_sent:
		test_ready_sent = true
		if not multiplayer.is_server():
			announce_ready.rpc_id(1)
	if testing and test_running and not test_finished:
		run_network_check()

@rpc("any_peer", "reliable")
func announce_ready() -> void:
	if multiplayer.is_server() and multiplayer.get_remote_sender_id() != 0 and not test_pending:
		test_pending = true
		await get_tree().create_timer(0.5).timeout
		begin_check.rpc()

@rpc("authority", "call_local", "reliable")
func begin_check() -> void:
	age = 0.0
	test_running = true
	print("CHECK_STARTED receiver=", multiplayer.get_unique_id())

func run_network_check() -> void:
	if age > 2.5 and age < 3.0 and last_throw.get("test_sent", false) == false and players.get_child_count() == 2:
		last_throw["test_sent"] = true
		var own := multiplayer.get_unique_id()
		request_throw(own, Vector2.UP)
		request_throw(own, Vector2.UP)
		if not multiplayer.is_server():
			request_throw(1, Vector2.UP)
	if age > 4 and not snapshot_done and players.get_child_count() == 2:
		snapshot_done = true
		for actor in players.get_children():
			print("SYNC receiver=", multiplayer.get_unique_id(), " actor=", actor.peer_id, " x=", actor.position.x)
			assert(actor.position.x > 400 and actor.position.x < 520)
		if DisplayServer.get_name() != "headless":
			capture.call_deferred()
	if age > 5.5 and not multiplayer.is_server():
		test_finished = true
		multiplayer.multiplayer_peer.close()
		print("CLIENT_EXIT")
		get_tree().quit()
	elif age > 7.5 and multiplayer.is_server():
		test_finished = true
		assert(disconnected_seen)
		assert(players.get_child_count() == 1)
		assert(valid_shots == 2 and rejected >= 1)
		print("NETWORK PASS valid=", valid_shots, " rejected=", rejected, " players_after_disconnect=", players.get_child_count())
		get_tree().quit()

func capture() -> void:
	await RenderingServer.frame_post_draw
	var filename := "host.png" if multiplayer.is_server() else "client.png"
	get_viewport().get_texture().get_image().save_png(ProjectSettings.globalize_path("res://../report/screenshots/" + filename))

func _draw() -> void:
	draw_rect(Rect2(0, 0, 960, 600), Color("#f7ddeb"))
	for x in range(20, 960, 40):
		draw_line(Vector2(x, 150), Vector2(x, 580), Color("#edc4de"))
	for y in range(150, 600, 40):
		draw_line(Vector2(20, y), Vector2(940, y), Color("#edc4de"))
	for particle in particles:
		draw_circle(particle.position, 6, Color("#a65ab5"))

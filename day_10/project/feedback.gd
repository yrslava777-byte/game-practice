extends Node

var health
var label: Label
var audio: AudioStreamPlayer
var hits := 0
var hud_updates := 0

func _ready() -> void:
	audio = AudioStreamPlayer.new()
	var tone := AudioStreamWAV.new()
	var sample := PackedByteArray()
	for i in 2000:
		sample.append(int(128 + sin(i * 0.13) * 55 * (1.0 - i / 2000.0)))
	tone.data = sample
	tone.mix_rate = 22050
	audio.stream = tone
	add_child(audio)
	health.changed.connect(_hud)
	health.changed.connect(_sound)
	_hud(health.value)

func _hud(value: int) -> void:
	hud_updates += 1
	label.text = "ЗДОРОВЬЕ  %02d" % value

func _sound(_value: int) -> void:
	hits += 1
	audio.play()

func _exit_tree() -> void:
	if is_instance_valid(health):
		health.changed.disconnect(_hud)
		health.changed.disconnect(_sound)

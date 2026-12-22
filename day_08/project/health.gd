extends Node
signal changed(value: int)
var value: int

func damage(amount: int) -> void:
	var next := maxi(0, value - amount)
	if next != value:
		value = next
		changed.emit(value)

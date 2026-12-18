"""Generate the original WAV effects for the bakery."""
from math import exp, sin, tau
from pathlib import Path
import random
import struct
import wave

RATE = 22050
OUTPUT = Path(__file__).resolve().parents[1] / "assets"
RANDOM = random.Random(44)


def tone(frequency, time):
    return sin(tau * frequency * time)


def effect(name, time, duration, rumble):
    if name == "purr":
        pulse = (0.50 + 0.50 * tone(26, time)) ** 1.4
        breath = 0.65 + 0.35 * tone(2, time)
        return breath * pulse * (0.46 * tone(92, time) + 0.24 * tone(138, time) + 0.5 * rumble)
    if name == "oven":
        latch = 0.31 * tone(370, time) * exp(-65 * time)
        hinge = 0.31 * tone(105 + 90 * time, time) * exp(-4 * time)
        return latch + hinge + 0.19 * rumble
    if name == "ding":
        return (0.44 * tone(988, time) + 0.18 * tone(1482, time) + 0.1 * tone(2470, time)) * exp(-3 * time)
    if name == "crackle":
        return 0.48 * RANDOM.uniform(-1, 1) * (0.5 + 0.5 * tone(19, time)) ** 3
    if name == "wrong":
        return 0.38 * tone(245 - 350 * time, time)
    if name == "tap":
        return 0.38 * tone(200 - 220 * time, time) + 0.2 * rumble
    notes = ((0, 523), (0.08, 659), (0.16, 784))
    return sum(0.17 * tone(freq, time - start) * exp(-8 * (time - start))
               for start, freq in notes if time >= start)


def write_sound(name, duration):
    samples = bytearray()
    rumble = 0.0
    for i in range(round(RATE * duration)):
        time = i / RATE
        rumble = 0.93 * rumble + 0.07 * RANDOM.uniform(-1, 1)
        envelope = min(time * 120, 1, (duration - time) * 8)
        sample = effect(name, time, duration, rumble) * envelope
        samples.extend(struct.pack("<h", round(30000 * max(-1, min(1, sample)))))
    with wave.open(str(OUTPUT / f"{name}.wav"), "wb") as stream:
        stream.setparams((1, 2, RATE, 0, "NONE", "not compressed"))
        stream.writeframes(samples)


if __name__ == "__main__":
    for effect_name, length in {
        "tap": 0.17, "purr": 2.45, "chime": 0.53, "oven": 0.48,
        "ding": 0.9, "crackle": 0.68, "wrong": 0.27,
    }.items():
        write_sound(effect_name, length)

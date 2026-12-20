"""Generate CoinQuest's original pixel art and sound effects."""
from pathlib import Path
import math
import random
import struct
import wave
from PIL import Image, ImageDraw

root = Path(__file__).resolve().parents[1]
art = root / 'art'
audio = root / 'assets' / 'audio'
art.mkdir(exist_ok=True)
audio.mkdir(parents=True, exist_ok=True)

def sprite(name, paint, size=(32, 32)):
    image = Image.new('RGBA', size)
    paint(ImageDraw.Draw(image))
    image.save(art / (name + '.png'))

def hero(draw, mode, frame=0):
    rise = frame if mode == 'idle' else 0
    draw.rectangle((8, 3 + rise, 23, 24), fill='#1e2736')
    draw.rectangle((9, 6 + rise, 22, 16), fill='#55d9e8')
    draw.rectangle((10, 7 + rise, 21, 12), fill='#a1f5f0')
    draw.rectangle((16, 9 + rise, 21, 14), fill='#203c53')
    draw.rectangle((19, 10 + rise, 20, 11 + rise), fill='white')
    draw.polygon(((8, 16), (25, 16), (24, 19), (9, 20), (5, 23), (4, 20)), fill='#ff8a62')
    draw.rectangle((10, 21, 21, 26), fill='#518bb3')
    draw.rectangle((12, 21, 18, 22), fill='#99b8d7')
    legs = ((9, 27, 14, 30), (18, 26, 24, 31))
    if mode == 'run' and frame:
        legs = ((6, 27, 13, 30), (18, 28, 26, 30))
    if mode == 'jump':
        legs = ((6, 23, 12, 27), (19, 25, 27, 28))
        if frame:
            legs = ((8, 26, 14, 31), (19, 27, 26, 30))
    for leg in legs:
        draw.rectangle(leg, fill='#6ee2df')

def slime(draw, frame):
    top = 7 + frame * 2
    draw.rounded_rectangle((2, top, 29, 30), radius=8, fill='#4a294b')
    draw.rounded_rectangle((4, top, 27, 27), radius=7, fill='#d3639d')
    draw.line((8, top + 5, 20, top + 5), fill='#ff9fbb', width=2)
    draw.rectangle((10, 17, 12, 20), fill='#381d43')
    draw.rectangle((19, 17, 21, 20), fill='#381d43')
    draw.line((14, 23, 17, 23), fill='#381d43', width=2)

def coin(draw):
    draw.ellipse((4, 1, 27, 30), fill='#a55936')
    draw.ellipse((6, 2, 25, 27), fill='#ffcd68')
    draw.ellipse((9, 5, 23, 24), outline='#ffebae', width=2)
    draw.polygon(((16, 7), (20, 14), (16, 21), (12, 14)), fill='#fff4c9')

def tile(draw):
    draw.rectangle((0, 0, 31, 31), fill='#2d335e')
    draw.rectangle((0, 0, 31, 4), fill='#87dbbc')
    draw.rectangle((0, 5, 31, 8), fill='#427e82')
    for x, y in ((5, 12), (21, 18), (12, 26)):
        draw.rectangle((x, y, x + 5, y + 2), fill='#474975')
    draw.line((31, 10, 31, 31), fill='#212541')

def scenery(draw):
    r = random.Random(12)
    for y in range(144):
        t = y / 143
        draw.line((0, y, 255, y), fill=(int(15+37*t), int(20+25*t), int(46+42*t)))
    draw.ellipse((190, 18, 217, 45), fill='#f4d492')
    for _ in range(86):
        x, y = r.randrange(256), r.randrange(8, 108)
        if (x-204)**2 + (y-31)**2 > 230:
            draw.point((x, y), fill=r.choice(('#fbdbb5', '#777ca5', '#b6a4c2')))
    for baseline, color, depth in ((126, '#34395a', 39), (145, '#222944', 28)):
        points = [(x, baseline-r.randrange(depth)) for x in range(-16, 280, 19)]
        draw.polygon(points + [(279, 144), (-16, 144)], fill=color)

sprite('background', scenery, (256, 144))
sprite('platform', tile)
sprite('coin', coin)
for mode in ('idle', 'run'):
    for idx, suffix in enumerate('ab'):
        sprite('player_' + mode + '_' + suffix, lambda d, m=mode, i=idx: hero(d, m, i))
sprite('player_jump_rise', lambda d: hero(d, 'jump'))
sprite('player_jump_fall', lambda d: hero(d, 'jump', 1))
sprite('enemy_a', lambda d: slime(d, 0))
sprite('enemy_b', lambda d: slime(d, 1))

rate = 22050
def save_wave(name, notes, beat, volume):
    frames = bytearray()
    for note in notes:
        frequency = 0 if note is None else 440 * 2 ** ((note - 69) / 12)
        for i in range(round(beat * rate)):
            t = i / rate
            env = min(t / 0.012, 1) * min((beat - t) / 0.045, 1) * math.exp(-t / 0.21)
            phase = math.tau * frequency * t
            value = (math.sin(phase) + 0.24 * math.sin(phase * 2)) * env * volume
            frames.extend(struct.pack('<h', int(value * 32767)))
    with wave.open(str(audio / (name + '.wav')), 'wb') as out:
        out.setparams((1, 2, rate, 0, 'NONE', 'not compressed'))
        out.writeframes(frames)

save_wave('jump', [57, 64, 69], 0.055, 0.43)
save_wave('coin', [76, 83, 88], 0.075, 0.44)
save_wave('hit', [50, 42, 37], 0.09, 0.48)
save_wave('music', [57,64,69,None, 60,64,72,None, 55,62,67,71, 52,59,64,None,
                    57,64,69,76, 60,67,72,76, 55,62,67,71, 52,59,64,None], 0.29, 0.2)

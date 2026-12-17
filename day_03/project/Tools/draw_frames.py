"""Generate original pixel sprites for the Paper2D project."""
from pathlib import Path
import struct
import zlib

SIZE = 32
OUTPUT = Path(__file__).resolve().parents[1] / "ArtSource"


def save_png(name, pixels):
    def chunk(tag, data):
        return struct.pack(">I", len(data)) + tag + data + struct.pack(">I", zlib.crc32(tag + data))

    rows = b"".join(b"\0" + bytes(row) for row in pixels)
    header = struct.pack(">IIBBBBB", SIZE, SIZE, 8, 6, 0, 0, 0)
    (OUTPUT / (name + ".png")).write_bytes(
        b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", header)
        + chunk(b"IDAT", zlib.compress(rows)) + chunk(b"IEND", b"")
    )


def hero(state, frame):
    pixels = [bytearray(SIZE * 4) for _ in range(SIZE)]

    def box(x, y, w, h, color):
        for row in range(y, y + h):
            pixels[row][x * 4:(x + w) * 4] = bytes((*color, 255)) * w

    ink, suit, light = (24, 39, 61), (38, 158, 151), (125, 237, 208)
    if state == "Death":
        y = 16 + frame * 2
        box(7, y, 18, 30 - y, ink)
        box(9, y + 2, 14, 28 - y, (170, 83, 91))
        box(19, y + 3, 3, 2, light)
        return pixels

    bob = (0, 1, 1, 0, 0, 0)[frame]
    box(9, 3 + bob, 14, 18, ink)
    box(11, 5 + bob, 10, 14, suit)
    box(15, 8 + bob, 8, 5, ink)
    box(16, 9 + bob, 6, 3, light)
    box(11, 19 + bob, 11, 5, suit)
    spread = (0, 2, 4, 2, 0, 1)[frame] if state == "Run" else 0
    lift = (4 + frame % 2) if state == "Jump" else 2 if state == "Fall" else 0
    box(10 - spread, 23 - lift, 5, 7, ink)
    box(18 + spread, 23 - lift, 5, 7, ink)
    box(10 - spread, 28 - lift, 5, 2, light)
    box(18 + spread, 28 - lift, 5, 2, light)
    if state == "Fall":
        box(5, 15, 4, 5, light)
    return pixels


def sign():
    pixels = [bytearray(SIZE * 4) for _ in range(SIZE)]
    for y in range(32):
        for x in range(32):
            color = None
            if 14 <= x < 18 and 13 <= y < 31:
                color = (87, 61, 43)
            if 3 <= x < 29 and 5 <= y < 17:
                color = (41, 47, 57)
            if 5 <= x < 27 and 7 <= y < 15:
                color = (230, 169, 71)
            if y == 11 and 9 <= x <= 22 or x - 22 == -abs(y - 11) and abs(y - 11) <= 3:
                color = (41, 47, 57)
            if color:
                pixels[y][4*x:4*x+4] = bytes((*color, 255))
    return pixels


if __name__ == "__main__":
    OUTPUT.mkdir(exist_ok=True)
    for state, count in {"Idle": 4, "Run": 6, "Jump": 4, "Fall": 4, "Death": 4}.items():
        for i in range(count):
            save_png(f"T_Hero_{state}_{i + 1:02}", hero(state, i))
    save_png("T_DirectionSign", sign())

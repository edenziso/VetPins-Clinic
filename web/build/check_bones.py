"""Reconstruct fixed osteology pins from packed triangles in model metres."""
import math
from pathlib import Path
import struct

ROOT = Path(__file__).resolve().parents[2]


def meshes():
    for path in (ROOT / "web/models").glob("*-0-*.bin"):
        data = path.read_bytes()
        offset = 4
        for _ in range(struct.unpack_from("<I", data)[0]):
            size = struct.unpack_from("<I", data, offset)[0]
            offset += 4
            target = data[offset:offset + size].decode().split("|")[0]
            offset += size
            vertices, indices = struct.unpack_from("<II", data, offset)
            offset += 8
            end = offset + 12 * vertices + 4 * indices
            yield target, (data, offset, vertices, indices)
            offset = end
        if offset != len(data):
            raise ValueError(f"Unexpected mesh data in {path.name}")


def check():
    lookup = dict(meshes())
    seen = set()
    errors = []
    for line in (ROOT / "Assets/Resources/Landmarks.txt").read_text().splitlines():
        row = line.split("|")
        key = (row[0], row[1])
        data, start, vertices, indices = lookup[row[0]]
        triangle = int(row[9])
        weights = list(map(float, row[10:13]))
        if key in seen or not 0 <= triangle < indices // 3:
            raise ValueError(f"Duplicate or invalid triangle for {key}")
        if not all(0 <= w <= 1 for w in weights) or abs(sum(weights) - 1) > 1e-6:
            raise ValueError(f"Invalid barycentric weights for {key}")
        ids = struct.unpack_from("<3I", data, start + 12 * (vertices + triangle))
        if max(ids) >= vertices:
            raise ValueError(f"Invalid vertex for {key}")
        points = [struct.unpack_from("<3f", data, start + 12 * i) for i in ids]
        actual = [sum(w * p[axis] for w, p in zip(weights, points)) for axis in range(3)]
        expected = list(map(float, row[13].strip("()").split(",")))
        error = math.dist(actual, expected)
        if not math.isfinite(error) or error > 1e-6:
            raise ValueError(f"Pin drift for {key}: {error} m")
        errors.append(error)
        seen.add(key)
    print(f"{len(seen)} landmarks match stored coordinates. Max drift {max(errors)*1000:.6f} mm.")


if __name__ == "__main__":
    check()

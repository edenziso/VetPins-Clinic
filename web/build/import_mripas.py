"""Run with NumPy and the extracted MRIPAS 171882 directory as argument."""
import hashlib
import struct
import sys
from pathlib import Path

import numpy as np


def scan(part):
    path = next(Path(sys.argv[1]).glob(f'*171882*2022_{part}_scan3D.stl'))
    return np.memmap(path, '3f4,(3,3)f4,u2', 'r', offset=84)['f1']


def simplify(tris):
    # Shared grid in scanner coordinates. Never fit individual parts.
    points = tris.reshape(-1, 3)
    cell = np.rint(points / 0.85).astype(np.int32)
    key = cell @ np.array([1, 1024, 1024**2])
    _, index, count = np.unique(key, return_inverse=True, return_counts=True)
    index = index.ravel()
    vertices = np.column_stack([np.bincount(index, axis) / count for axis in points.T])
    faces = index.reshape(-1, 3)[:, ::-1]
    a, b, c = faces.T
    faces = faces[(a != b) & (a != c) & (b != c)]
    _, unique = np.unique(np.sort(faces, axis=1), axis=0, return_index=True)
    # Provisional mm convention only. Preserve scanner ratios and reflect axes.
    return (-vertices[:, [2, 0, 1]] / 1000).astype('<f4'), faces[unique].astype('<i4')


combined = scan('skull_jaw')
skull = scan('skull')
jaw = scan('jaw')
placed = combined[len(skull):]
assert np.array_equal(combined[:len(skull)], skull)
assert placed.shape == jaw.shape
a, b = [t.reshape(-1, 3).astype(float) for t in (jaw, placed)]
a -= a.mean(0)
b -= b.mean(0)
u, _, vt = np.linalg.svd(a.T @ b)
assert np.linalg.det(u @ vt) > 0.9999
assert np.max(np.linalg.norm(a @ (u @ vt) - b, axis=1)) < .001

data = bytearray(struct.pack('<i', 2))
for name, mesh in [('skull', skull), ('mandible', placed)]:
    key = ('swine.skeletal.' + name).encode()
    v, f = simplify(mesh)
    print(name, len(f), np.ptp(v, axis=0))
    data += struct.pack('<i', len(key)) + key + struct.pack('<ii', len(v), f.size)
    data += v.tobytes() + f.tobytes()
filename = 'swine-0-' + hashlib.sha256(data).hexdigest()[:16] + '.bin'
Path('web/models', filename).write_bytes(data)
print(f'swine-0|{filename}|{len(data)}')

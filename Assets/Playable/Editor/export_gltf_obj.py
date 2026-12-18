"""Convert the two supplied glTF assets to Unity-importable OBJ without extra packages.

Run from the project root with the bundled Python runtime. Original files are untouched.
"""
import base64
import json
import struct
from pathlib import Path

import numpy as np


DTYPES = {5120: np.int8, 5121: np.uint8, 5122: np.int16,
          5123: np.uint16, 5125: np.uint32, 5126: np.float32}
WIDTHS = {"SCALAR": 1, "VEC2": 2, "VEC3": 3, "VEC4": 4}


def export(path):
    path = Path(path)
    source = json.loads(path.read_text(encoding="utf-8"))
    buffers = []
    for item in source["buffers"]:
        uri = item["uri"]
        buffers.append(base64.b64decode(uri.split(",", 1)[1]) if uri.startswith("data:")
                       else (path.parent / uri).read_bytes())

    def accessor(index):
        spec = source["accessors"][index]
        view = source["bufferViews"][spec["bufferView"]]
        dtype = np.dtype(DTYPES[spec["componentType"]]).newbyteorder("<")
        width = WIDTHS[spec["type"]]
        offset = view.get("byteOffset", 0) + spec.get("byteOffset", 0)
        stride = view.get("byteStride", dtype.itemsize * width)
        raw = buffers[view["buffer"]]
        data = np.ndarray((spec["count"], width), dtype=dtype, buffer=raw,
                          offset=offset, strides=(stride, dtype.itemsize))
        return data.copy()

    def matrix(node):
        if "matrix" in node:
            return np.array(node["matrix"], dtype=float).reshape((4, 4), order="F")
        x, y, z, w = node.get("rotation", [0, 0, 0, 1])
        scale = node.get("scale", [1, 1, 1])
        result = np.array([
            [1-2*(y*y+z*z), 2*(x*y-z*w), 2*(x*z+y*w), 0],
            [2*(x*y+z*w), 1-2*(x*x+z*z), 2*(y*z-x*w), 0],
            [2*(x*z-y*w), 2*(y*z+x*w), 1-2*(x*x+y*y), 0],
            [0, 0, 0, 1]], dtype=float)
        result[:3, :3] *= scale
        result[:3, 3] = node.get("translation", [0, 0, 0])
        return result

    output = path.with_suffix(".obj")
    materials = path.with_suffix(".mtl")
    with materials.open("w", encoding="utf-8") as file:
        for i, item in enumerate(source.get("materials", [])):
            file.write(f"newmtl material_{i}\nKd 1 1 1\n")
            index = item.get("pbrMetallicRoughness", {}).get("baseColorTexture", {}).get("index")
            if index is not None:
                image = source["textures"][index]["source"]
                file.write("map_Kd " + source["images"][image]["uri"] + "\n")
            file.write("\n")

    vertex_offset = 0
    uv_offset = 0
    bounds_min = np.array([float("inf")] * 3)
    bounds_max = -bounds_min
    with output.open("w", encoding="utf-8") as file:
        file.write("mtllib " + materials.name + "\n")

        def visit(node_index, parent):
            nonlocal vertex_offset, uv_offset, bounds_min, bounds_max
            node = source["nodes"][node_index]
            world = parent @ matrix(node)
            if "mesh" in node:
                mesh = source["meshes"][node["mesh"]]
                for primitive in mesh["primitives"]:
                    mode = primitive.get("mode", 4)
                    if mode not in (4, 5, 6):
                        continue
                    attributes = primitive["attributes"]
                    vertices = accessor(attributes["POSITION"])
                    uv = accessor(attributes["TEXCOORD_0"]) if "TEXCOORD_0" in attributes else None
                    points = np.c_[vertices, np.ones(len(vertices))] @ world.T
                    bounds_min = np.minimum(bounds_min, points[:, :3].min(axis=0))
                    bounds_max = np.maximum(bounds_max, points[:, :3].max(axis=0))
                    file.write(f"o mesh_{node_index}\n")
                    for point in points:
                        file.write(f"v {point[0]:.6f} {point[1]:.6f} {point[2]:.6f}\n")
                    if uv is not None:
                        for coord in uv:
                            file.write(f"vt {coord[0]:.6f} {1-coord[1]:.6f}\n")
                    file.write(f"usemtl material_{primitive.get('material', 0)}\n")
                    indices = accessor(primitive["indices"]).ravel() if "indices" in primitive else np.arange(len(vertices))
                    if mode == 4:
                        triangles = indices.reshape((-1, 3))
                    elif mode == 5:
                        triangles = [(indices[i], indices[i + 1], indices[i + 2])
                                     if i % 2 == 0 else (indices[i + 1], indices[i], indices[i + 2])
                                     for i in range(len(indices) - 2)]
                    else:
                        triangles = [(indices[0], indices[i], indices[i + 1])
                                     for i in range(1, len(indices) - 1)]
                    for tri in triangles:
                        if len(set(map(int, tri))) < 3:
                            continue
                        a, b, c = (int(v) + vertex_offset + 1 for v in tri)
                        if uv is None:
                            file.write(f"f {a} {b} {c}\n")
                        else:
                            ta, tb, tc = (int(v) + uv_offset + 1 for v in tri)
                            file.write(f"f {a}/{ta} {b}/{tb} {c}/{tc}\n")
                    vertex_offset += len(vertices)
                    if uv is not None:
                        uv_offset += len(uv)
            for child in node.get("children", []):
                visit(child, world)

        for root in source["scenes"][source.get("scene", 0)]["nodes"]:
            visit(root, np.eye(4))
    print(output, vertex_offset, "vertices", "bounds", bounds_min, bounds_max)


if __name__ == "__main__":
    for source_path in (
        "Assets/Outsources/minigun/minigun-m134.gltf",
        "Assets/Outsources/desert-eagle/desert-eagle-mk-xix.gltf",
    ):
        export(source_path)

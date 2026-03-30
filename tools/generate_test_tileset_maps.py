from __future__ import annotations

import re
from dataclasses import dataclass
from pathlib import Path


SCENES_DIR = Path(r"Assets/Scenes/Fases Test Tileset")

GROUND_TILEMAP_ID = 1575756762
GRASS_TILEMAP_ID = 1229762307

TRANSFORM_IDS = {
    "TotemCoruja_1": 624878084,
    "PortalLogico": 719204968,
    "PortalDaNegacao": 1237359434,
    "Ghost": 1704087521,
    "Player": 1756099261,
    "TotemFantasma_1": 1828723121,
    "AreaEntrance": 1997861239,
}


@dataclass(frozen=True)
class MapLayout:
    floor_cells: set[tuple[int, int]]
    grass_cells: set[tuple[int, int]]
    positions: dict[str, tuple[float, float, float]]


def add_rect(cells: set[tuple[int, int]], x1: int, x2: int, y1: int, y2: int) -> None:
    for x in range(min(x1, x2), max(x1, x2) + 1):
        for y in range(min(y1, y2), max(y1, y2) + 1):
            cells.add((x, y))


def add_square(cells: set[tuple[int, int]], cx: int, cy: int, radius: int) -> None:
    add_rect(cells, cx - radius, cx + radius, cy - radius, cy + radius)


def build_conjunction_layout() -> MapLayout:
    floor = set()
    grass = set()

    add_rect(floor, -7, -3, -7, 5)
    add_rect(floor, -7, 7, -1, 3)
    add_rect(floor, -8, -2, 3, 7)
    add_rect(floor, 3, 8, -2, 4)

    add_rect(grass, -6, -4, -6, -4)
    add_rect(grass, -6, -2, 0, 2)
    add_rect(grass, -6, -3, 4, 6)
    add_rect(grass, 4, 6, 0, 2)

    positions = {
        "PortalLogico": (-5.1, -4.8, 0.0),
        "Player": (-6.2, -5.1, 0.0),
        "AreaEntrance": (-6.6, -6.1, 0.0),
        "PortalDaNegacao": (-1.0, 1.1, -0.014852373),
        "Ghost": (-2.8, 2.8, -0.00012267241),
        "TotemCoruja_1": (5.3, 1.3, 0.0),
        "TotemFantasma_1": (-5.0, 5.2, 0.0),
    }
    return MapLayout(floor, grass, positions)


def build_disjunction_layout() -> MapLayout:
    floor = set()
    grass = set()

    add_rect(floor, -2, 2, -8, 3)
    add_rect(floor, -9, 9, 2, 6)
    add_rect(floor, -9, -4, 1, 7)
    add_rect(floor, 4, 9, 1, 7)

    add_rect(grass, -1, 1, -6, -4)
    add_rect(grass, -2, 2, 0, 2)
    add_rect(grass, -7, -5, 3, 5)
    add_rect(grass, 5, 7, 3, 5)

    positions = {
        "PortalLogico": (0.0, -5.4, 0.0),
        "Player": (1.0, -5.6, 0.0),
        "AreaEntrance": (0.2, -6.9, 0.0),
        "PortalDaNegacao": (0.0, 0.9, -0.014852373),
        "Ghost": (-1.8, 1.0, -0.00012267241),
        "TotemCoruja_1": (-6.1, 4.3, 0.0),
        "TotemFantasma_1": (6.1, 4.3, 0.0),
    }
    return MapLayout(floor, grass, positions)


def build_conditional_layout() -> MapLayout:
    floor = set()
    grass = set()

    add_rect(floor, -8, 0, -3, 3)
    add_rect(floor, 0, 4, -2, 2)
    add_rect(floor, 1, 9, 2, 6)
    add_rect(floor, 1, 9, -6, -2)
    add_rect(floor, 6, 10, 3, 7)
    add_rect(floor, 6, 10, -7, -3)

    add_rect(grass, -7, -5, -1, 1)
    add_rect(grass, -1, 2, -1, 1)
    add_rect(grass, 6, 8, 3, 5)
    add_rect(grass, 6, 8, -5, -3)

    positions = {
        "PortalLogico": (-6.0, 0.2, 0.0),
        "Player": (-7.0, -0.6, 0.0),
        "AreaEntrance": (-7.2, -1.6, 0.0),
        "PortalDaNegacao": (-0.4, 0.8, -0.014852373),
        "Ghost": (-2.4, 2.5, -0.00012267241),
        "TotemCoruja_1": (7.0, 4.3, 0.0),
        "TotemFantasma_1": (7.0, -4.2, 0.0),
    }
    return MapLayout(floor, grass, positions)


def build_biconditional_layout() -> MapLayout:
    floor = set()
    grass = set()

    add_rect(floor, -2, 2, -9, -4)
    add_rect(floor, -3, 3, -2, 2)
    for i in range(-5, 6):
        add_square(floor, i, i, 1)
        add_square(floor, i, -i, 1)
    add_rect(floor, -7, -3, 3, 7)
    add_rect(floor, 3, 7, 3, 7)

    add_rect(grass, -1, 1, -7, -5)
    add_rect(grass, -2, 2, -1, 1)
    add_rect(grass, -6, -4, 4, 6)
    add_rect(grass, 4, 6, 4, 6)

    positions = {
        "PortalLogico": (0.0, -6.9, 0.0),
        "Player": (-0.9, -7.4, 0.0),
        "AreaEntrance": (0.0, -8.3, 0.0),
        "PortalDaNegacao": (0.0, 0.9, -0.014852373),
        "Ghost": (-2.3, 2.7, -0.00012267241),
        "TotemCoruja_1": (-5.1, 5.1, 0.0),
        "TotemFantasma_1": (5.1, 5.1, 0.0),
    }
    return MapLayout(floor, grass, positions)


LAYOUTS = {
    "BICONDICIONAL": build_biconditional_layout(),
    "CONJUN": build_conjunction_layout(),
    "DISJUN": build_disjunction_layout(),
    "CONDICIONAL": build_conditional_layout(),
}


def format_float(value: float) -> str:
    text = f"{value:.6f}".rstrip("0").rstrip(".")
    if "." not in text:
        text += ".0"
    return text


def make_ground_tile(x: int, y: int) -> str:
    use_first = (x + y) % 2 == 0
    tile_index = 7 if use_first else 6
    sprite_index = 3 if use_first else 2
    return (
        f"  - first: {{x: {x}, y: {y}, z: 0}}\n"
        f"    second:\n"
        f"      serializedVersion: 2\n"
        f"      m_TileIndex: {tile_index}\n"
        f"      m_TileSpriteIndex: {sprite_index}\n"
        f"      m_TileMatrixIndex: 0\n"
        f"      m_TileColorIndex: 0\n"
        f"      m_TileObjectToInstantiateIndex: 65535\n"
        f"      dummyAlignment: 0\n"
        f"      m_AllTileFlags: 1073741825"
    )


def make_grass_tile(x: int, y: int) -> str:
    variants = [3, 4, 5, 6]
    value = variants[(x - y) % len(variants)]
    return (
        f"  - first: {{x: {x}, y: {y}, z: 0}}\n"
        f"    second:\n"
        f"      serializedVersion: 2\n"
        f"      m_TileIndex: {value}\n"
        f"      m_TileSpriteIndex: {value}\n"
        f"      m_TileMatrixIndex: 0\n"
        f"      m_TileColorIndex: 0\n"
        f"      m_TileObjectToInstantiateIndex: 65535\n"
        f"      dummyAlignment: 0\n"
        f"      m_AllTileFlags: 1073741825"
    )


def tile_block(cells: set[tuple[int, int]], tile_factory) -> tuple[str, tuple[int, int], tuple[int, int]]:
    ordered = sorted(cells, key=lambda item: (item[1], item[0]))
    block = "\n".join(tile_factory(x, y) for x, y in ordered)
    min_x = min(x for x, _ in ordered)
    max_x = max(x for x, _ in ordered)
    min_y = min(y for _, y in ordered)
    max_y = max(y for _, y in ordered)
    origin = (min_x, min_y)
    size = (max_x - min_x + 1, max_y - min_y + 1)
    return block, origin, size


def replace_tiles(doc: str, cells: set[tuple[int, int]], tile_factory) -> str:
    block, origin, size = tile_block(cells, tile_factory)
    doc = re.sub(
        r"(?s)(  m_Tiles:).*?(\n  m_AnimatedTiles:)",
        f"  m_Tiles:\n{block}\\2",
        doc,
        count=1,
    )
    doc = re.sub(
        r"  m_Origin: \{x: [^,]+, y: [^,]+, z: [^}]+\}",
        f"  m_Origin: {{x: {origin[0]}, y: {origin[1]}, z: 0}}",
        doc,
        count=1,
    )
    doc = re.sub(
        r"  m_Size: \{x: [^,]+, y: [^,]+, z: [^}]+\}",
        f"  m_Size: {{x: {size[0]}, y: {size[1]}, z: 1}}",
        doc,
        count=1,
    )
    return doc


def replace_transform_position(doc: str, position: tuple[float, float, float]) -> str:
    x, y, z = position
    return re.sub(
        r"  m_LocalPosition: \{x: [^,]+, y: [^,]+, z: [^}]+\}",
        f"  m_LocalPosition: {{x: {format_float(x)}, y: {format_float(y)}, z: {format_float(z)}}}",
        doc,
        count=1,
    )


def apply_layout(scene_path: Path, layout: MapLayout) -> None:
    text = scene_path.read_text(encoding="utf-8")
    matches = list(re.finditer(r"(?m)^--- !u!(\d+) &(\d+)\n", text))
    if not matches:
        raise ValueError(f"No Unity documents found in {scene_path}")

    preamble = text[: matches[0].start()]
    updated_docs: list[str] = []

    for index, match in enumerate(matches):
        start = match.start()
        end = matches[index + 1].start() if index + 1 < len(matches) else len(text)
        doc = text[start:end]
        class_id = int(match.group(1))
        file_id = int(match.group(2))

        if class_id == 4:
            for name, transform_id in TRANSFORM_IDS.items():
                if file_id == transform_id:
                    doc = replace_transform_position(doc, layout.positions[name])
                    break
        elif class_id == 1839735485:
            if file_id == GROUND_TILEMAP_ID:
                doc = replace_tiles(doc, layout.floor_cells, make_ground_tile)
            elif file_id == GRASS_TILEMAP_ID:
                doc = replace_tiles(doc, layout.grass_cells, make_grass_tile)

        updated_docs.append(doc)

    scene_path.write_text(preamble + "".join(updated_docs), encoding="utf-8")


def pick_layout(scene_path: Path) -> MapLayout:
    upper_name = scene_path.stem.upper()
    for key, layout in LAYOUTS.items():
        if key in upper_name:
            return layout
    raise ValueError(f"Scene name not mapped: {scene_path.name}")


def main() -> None:
    scene_paths = sorted(SCENES_DIR.glob("*.unity"))
    if not scene_paths:
        raise FileNotFoundError(f"No scenes found in {SCENES_DIR}")

    for scene_path in scene_paths:
        layout = pick_layout(scene_path)
        apply_layout(scene_path, layout)
        print(f"Updated {scene_path}")


if __name__ == "__main__":
    main()

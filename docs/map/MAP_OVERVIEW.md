# Map Overview (draft v0.1)

![World map overview](overview_map.svg)

The world is one continuous map, **48 × 20 tiles** (16 px tiles → 768 × 320 px),
travelled **left → right**. The camera follows the player, so only part of it is on screen at a time.

## Route

```
 START (Meadow Home)
   │  walk east along the dirt path
   ▼
 1. Whisper River  ── cross on the stepping stones
   ▼
 2. Ember Woods    ── path turns north; a fire blocks the trail
   ▼
 3. Boulder Pass   ── climb north through the rocks; a boulder blocks the trail
   ▼
 4. Windy Cliffs   ── rope bridge over the sky, wind gusts push you
   ▼
 5. Summit         ── GOAL: the Great Blossom Tree
```

| Zone | Tiles (cols) | Challenge on the map |
|---|---|---|
| 0 Meadow Home | 0–8 | Start flag + home, safe tutorial area |
| 1 Whisper River | 9–14 | Row of stepping stones (`o`) is the only crossing |
| 2 Ember Woods | 15–23 | Burnt forest; a fire (`^`) sits on the path |
| 3 Boulder Pass | 24–31 | Mountain trail; a boulder (`R`) blocks the path |
| 4 Windy Cliffs | 32–39 | Bridge (`=`) across open sky with gusts (`w`) |
| 5 Summit | 40–47 | Goal star (`E`) next to the Great Tree (`G`) |

## Editing the map

The map is plain text in [`overview_map.txt`](overview_map.txt) — one character per tile.
After editing, regenerate the image (Git Bash):

```bash
bash tools/render_map.sh
```

### Tile legend

| Char | Tile | Char | Tile |
|---|---|---|---|
| `.` | grass | `x` | burnt ground |
| `T` | tree | `^` | fire |
| `*` | flowers | `#` | rock wall |
| `H` | home | `_` | gravel |
| `S` | start | `R` | boulder |
| `:` | dirt path | `c` | sky / chasm |
| `~` | water | `w` | wind gust |
| `o` | stepping stone | `=` | rope bridge |
| `G` | Great Tree | `E` | goal |

This is a layout sketch only — final art will be drawn as a Godot TileSet.

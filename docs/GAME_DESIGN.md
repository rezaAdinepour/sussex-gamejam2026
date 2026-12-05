# Game Design Draft (v0.1)

> Working title: **Lantern Trail** — a cosy, single-player, top-down pixel-art adventure for PC.

## 1. Technology choice

| Option | Language | Verdict |
|---|---|---|
| **Godot 4** | **GDScript** (Python-like) | **✅ Chosen** |
| Unity | C# | Heavy for a jam, slow iteration, licensing noise |
| Pygame | Python | No editor, no tilemap tools, you build everything yourself |
| LÖVE2D | Lua | Lightweight but no built-in editor / tilemaps |

**Why Godot 4 + GDScript**

- **Free & tiny** (~100 MB, no account, no license fees) — install and go.
- **GDScript is easy** — reads like Python, fast to learn mid-jam.
- **Built for 2D pixel art** — TileMap/TileSet editor, pixel-perfect camera, nearest-neighbour filtering, `AnimatedSprite2D`.
- **One-click export** to Windows `.exe` (and Web, so judges can play in the browser on itch.io).
- **Git friendly** — scenes and resources are plain-text files.

Target settings: Godot **4.3+**, base resolution **320×180** scaled ×4 to 1280×720, tiles **16×16 px**.

## 2. Concept

You play a small traveller carrying a lantern. Starting from a quiet meadow home,
you walk across a hand-made world to reach the **Great Blossom Tree** at the summit.
Along the way, each region has a gentle elemental challenge — no combat, no game over,
just small puzzles and cosy moments.

**Pillars:** cosy • explore • gentle puzzles • short (10–15 min playthrough)

## 3. The journey (zones in order)

| # | Zone | Element | Challenge (draft) | Reward / new ability |
|---|---|---|---|---|
| 0 | Meadow Home | — | Tutorial: walk, talk, pick up items | Lantern |
| 1 | Whisper River | 💧 Water | Cross the river using stepping stones that rise/sink in a rhythm | Watering can |
| 2 | Ember Woods | 🔥 Fire | Small fires block the path — fill the watering can and put them out | Warm scarf |
| 3 | Boulder Pass | 🪨 Earth | Push boulders (sokoban-style) to clear the mountain trail | Kite |
| 4 | Windy Cliffs | 🌬️ Wind | Cross the rope bridge, timing your steps between wind gusts | — |
| 5 | Summit | ✨ Goal | Light the Great Blossom Tree with your lantern → ending | The end 🌸 |

Each zone's reward is used to solve the next zone, so the world reads as one connected trip.

## 4. Map

See **[map/MAP_OVERVIEW.md](map/MAP_OVERVIEW.md)** for the first overview of the world map.

## 5. Next steps

1. Set up the Godot 4 project skeleton (folders, player scene, camera).
2. Player movement (4-direction, grid-free) + placeholder sprite.
3. Build the map as a TileMap from the overview.
4. Implement the challenges one zone at a time.
5. Art pass, music & SFX, title screen, export.

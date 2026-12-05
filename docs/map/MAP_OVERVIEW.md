# World Map Overview (draft v0.2)

![World map overview](overview_map.svg)

**Side view**, **96 × 24 tiles** (16 px tiles → 1536 × 384 px). There are 6 regions of 16 columns each, travelled **left → right**,
and the route climbs from sea level back up to the clouds, which matches the story of rising home.
In Unity, **1 tile = 1 unit** (PPU 16), so the coordinates map directly onto a Tilemap.

> This is a layout sketch, not final level design. Each region will become 1–2 screens (a screen is 20 × 11.25 tiles at 320×180).

## Route and gates

| # | Region | Cols | What happens on the map | Gate to next |
|---|---|---|---|---|
| 0 | Crash Site Shore | 0–15 | Storm cloud and lightning, sparkle trail, Nim lands in a crater | Run east to the sand |
| 1 | Tide Pools 💧 | 16–31 | Floating stones over the sea, rock shrine holding the **Water** orb | Water grows a vine up to the Crystal Hollow ledge |
| 2 | Crystal Hollow 🪨 | 32–47 | Rising slopes, crystals, the cosy house, hollow of **cracked blocks** with the **Earth** orb | Break cracked blocks to open the way east |
| 3 | Ember Peak 🔥 | 48–63 | Volcano: lava pool (cool it with Water), thorns, braziers, **Fire** orb in the chamber | Light braziers to make an updraft out of the crater |
| 4 | Skyroot Isle 🌬️ | 64–79 | Floating island, great tree with the **Air** orb in its canopy, waterfall, updrafts | Glide and ride updrafts up to the clouds |
| 5 | Cloud Home ☁️ | 80–95 | Night sky, cloud platforms, **Goal**: the cloud family | Ending |

## Editing the map

The source is plain text: [`overview_map.txt`](overview_map.txt), one character per tile.
Regenerate the image in Git Bash:

```bash
bash tools/render_map.sh
```

### Tile legend

| Char | Tile | Char | Tile | Char | Tile |
|---|---|---|---|---|---|
| `.` | sky / empty | `g` | grass ground | `#` | rock (colour per region) |
| `c` | background cloud | `s` | sand | `~` | water |
| `S` | storm cloud | `z` | lightning | `+` | falling sparkle |
| `P` | player start | `-` | ledge platform | `k` | cracked block (Earth) |
| `K` | crystal | `H` | house | `^` | lava |
| `f` | embers | `B` | brazier (Fire) | `v` | thorn vines (Fire) |
| `L` | leaves | `T` | tree trunk | `|` | waterfall |
| `w` | updraft (Air) | `C` | cloud platform | `E` | goal: cloud family |
| `1` | Water orb | `2` | Earth orb | `3` | Fire orb |
| `4` | Air orb | | | | |

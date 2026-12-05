# Art Direction

## Concept art (mood target)

![World concept](concept_world.jpg)

What we take from it:
- **Each element has its own region and light:** warm sunset volcano (Fire), a floating island with a great tree and waterfall (Air/Water), a purple crystal mountain with a cosy house (Earth), and a calm sea with stepping stones linking them.
- **Small companion spirits** (blue water wisp, sun spark, pink heart) work well as NPC guides or as the visual form of each regained element.
- Soft glow, warm and cool light side by side. It feels cosy and never threatening.

## Pixel rules (Unity import settings)

| Setting | Value |
|---|---|
| Tile / sprite grid | **16 × 16 px** |
| Pixels Per Unit | **16** (1 tile = 1 Unity unit) |
| Filter Mode | **Point (no filter)** |
| Compression | **None** |
| Reference resolution | **320 × 180** (Pixel Perfect Camera, upscale ×6 to 1920×1080) |
| Player sprite | 16 × 16 (may overflow to 16 × 24 for squash/stretch frames) |

## Palette

![Palette](palette.svg)

★ = team-picked base colours. The rest are derived from the concept art.

| Role | Hex | Used for |
|---|---|---|
| Water ★ | `#73b4ca` | sea, water power, water orb |
| Nature ★ | `#a2b18a` | grass tops, foliage, earth orb |
| Sand / Light ★ | `#f1d492` | shore, warm highlights, UI text |
| Fire | `#f08a3c` | lava, flames, fire orb |
| Earth | `#8a6f5a` | dirt, rock, wood |
| Air / Cloud | `#eef3f8` | clouds, the player, air orb |
| Crystal | `#a77fd6` | Crystal Hollow |
| Night | `#3b4a8c` | Cloud Home sky, UI panels |

Light and dark variants: shift a colour about ±12% in lightness and a few degrees of hue (warmer for highlights, cooler for shadows).

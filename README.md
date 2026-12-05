# Cloudfall ☁️ (working title)

A cosy 2D elemental adventure platformer for PC, made for the **Sussex Game Jam 2026**.

> A child born from a fallen storm-cloud fragment journeys across a magical world to regain
> **Water, Earth, Fire and Air**, restore balance to nature, and reunite with the cloud it came from.

![Concept art](docs/art/concept_world.jpg)

## World map (draft)

![Map overview](docs/map/overview_map.svg)

## Tech

| | |
|---|---|
| Engine | **Unity 6 LTS** (6000.3.23f1, Unity 6.3 LTS), Universal 2D (URP) template |
| Language | C# |
| Art | 16×16 pixel art, PPU 16, 320×180 reference resolution |
| Packages | Tilemap + Tilemap Extras, 2D Pixel Perfect, Input System, Cinemachine |

## Docs

- [Game design document](docs/GAME_DESIGN.md): story, mechanics, powers, regions, scope
- [Map overview](docs/map/MAP_OVERVIEW.md): world layout and tile legend
- [Art direction](docs/art/ART_DIRECTION.md): palette and pixel import rules
- [Project structure](docs/PROJECT_STRUCTURE.md): Unity folders, naming, git rules for the team
- [Player setup](docs/PLAYER_SETUP.md): build a test scene with Nim in about 10 minutes
- [Water power](docs/WATER_POWER.md): setup and puzzle building guide
- [Earth power](docs/EARTH_POWER.md): stomp, stone blocks, cracked blocks, pressure plates
- [Fire power](docs/FIRE_POWER.md): sparks, braziers, thorns, updrafts, cooling lava
- [Air power](docs/AIR_POWER.md): double jump, glide, gust, windmills, wind zones, finale runes

## Status

- [x] Concept, story, map overview, palette
- [x] Unity-ready repo layout (`.gitignore`, folders)
- [x] Create Unity project (URP 2D) in repo root
- [x] Main level: **Cloudfall → Build Tower Level** (20×40 vertical climb: tutorial, 4 power practices, 4 levels, ending)
- [x] Effects and atmosphere (particles, lights, parallax, post-processing)
- [x] One-click test level: **Cloudfall → Build Test Level** (see [PLAYER_SETUP.md](docs/PLAYER_SETUP.md))
- [x] Player controller scripts (fluid movement, squash & stretch, cosy respawn)
- [x] Element power system + 💧 Water (vines, basins, lifts, flames)
- [x] 🪨 Earth (stomp, stone blocks, cracked blocks, pressure plates)
- [x] 🔥 Fire (sparks, braziers, flame locks, thorns, updrafts, cooling lava)
- [x] 🌬️ Air (double jump, glide, gust, air dash, windmills, wind zones, element runes, puzzle locks)
- [ ] Art, audio, UI, intro and ending
- [ ] Build and submit

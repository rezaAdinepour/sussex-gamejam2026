# Unity Project Structure and Team Rules

## Creating the Unity project (one person, once)

1. Install **Unity 6 LTS (6000.0.x)** via Unity Hub (confirmed team version). **Everyone must use the exact same patch version** (e.g. all on 6000.0.xxf1). Write it here once chosen.
2. Clone this repo.
3. Unity Hub → **New project** → template **Universal 2D** → set *Location* to the folder **containing** the repo and *Project name* to `sussex-gamejam2026`. Unity creates `ProjectSettings/`, `Packages/` etc. in the repo root, next to `Assets/`.
   (If Hub refuses a non-empty folder, create the project elsewhere and move `Assets/`, `Packages/`, `ProjectSettings/` into the repo root.)
4. Package Manager → make sure these are installed: **Input System**, **Cinemachine**, **2D Tilemap Extras**, **2D Pixel Perfect** (included with URP 2D).
5. Project Settings:
   - *Player → Active Input Handling* = **Input System Package (New)** (or *Both*)
   - *Editor → Asset Serialization* = **Force Text** (default)
   - *Version Control* = **Visible Meta Files** (default)
6. Commit `Assets/`, `Packages/`, `ProjectSettings/` (the `.gitignore` already excludes `Library/`, `Temp/`, `Logs/`, `UserSettings/`).

## Folder layout

```
Assets/
  _Project/            ← all our stuff (keeps it apart from imported packages)
    Art/
      Sprites/         player, NPCs, items, VFX
      Tilesets/        16x16 tile sheets + Rule Tiles
      Backgrounds/     parallax layers
    Audio/
      Music/
      SFX/
    Prefabs/           Player, Orbs, Puzzle pieces, Spirits
    Scenes/            Boot, Title, Game, Ending
    ScriptableObjects/ element data, puzzle configs
    Scripts/
      Core/            GameManager, Checkpoints, SceneLoader, Audio
      Player/          PlayerController, PlayerInput, PlayerAnimation
      Elements/        ElementPower (base), WaterPower, EarthPower, FirePower, AirPower
      Puzzles/         Basin, VineSeed, CrackedBlock, PressurePlate, Brazier, Thorns, Updraft, Windmill
      UI/
```

## Conventions

- **Namespace:** `Cloudfall.<Folder>` e.g. `Cloudfall.Player`, `Cloudfall.Elements`
- **Classes, files:** `PascalCase`, one class per file, file name = class name
- **Private fields:** `_camelCase` with `[SerializeField]` for inspector tweaking
- **Sprites:** `sprt_player_idle_0.png`, tiles: `tile_crystal_ground.png`, prefabs: `PF_Brazier`
- Sprite import: **PPU 16, Point filter, Compression None**

## Git workflow (avoid scene conflicts!)

- Pull before you start, commit small and often.
- **Only one person edits a given scene at a time.** Say so in the team chat. Build your work as **prefabs** where possible.
- Each region can live in its own scene (e.g. `Region1_TidePools.unity`) and be loaded additively, so people can work in parallel.
- Always commit the `.meta` file together with its asset.

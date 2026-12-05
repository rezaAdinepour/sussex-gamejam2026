# Player Setup: test scene in about 10 minutes

How to get Nim running and jumping in a greybox scene with the scripts in
`Assets/_Project/Scripts/Player` and `Assets/_Project/Scripts/Core`.


## Quick start: one click
**Main game:** choose **Cloudfall → Build Tower Level (main game)**. It builds `Assets/_Project/Scenes/Tower.unity`
(the 20×40 vertical climb from the team plan; see GAME_DESIGN 4.1) and adds it to Build Settings.
Nim starts with no powers. Press ▶ Play.

**Sandbox:** choose **Cloudfall → Build Test Level** in the top menu bar. It creates `Assets/_Project/Scenes/TestLevel.unity`
with Nim, a follow camera, the respawn message UI and one example of every power and puzzle
(Water → Earth → Fire → Air → finale runes). All four powers are unlocked. Press ▶ Play.

Controls: **A/D** move, **Space** jump (hold to glide in Air form), **J** use power, **Q/E** switch form.
If Unity asks to *Import TMP Essentials*, click it. Running the menu item again rebuilds the scene.

The manual steps below explain how the pieces fit together if you build your own scene.

> Before this, create the Unity project first. See [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md).

## 1. Layers
*Edit → Project Settings → Tags and Layers*: add layers **Ground** and **Player**.

## 2. Ground (Tilemap)
1. *Hierarchy → 2D Object → Tilemap → Rectangular*. Rename the Grid's child to `Ground`, and set its layer to **Ground**.
2. On `Ground` add **Tilemap Collider 2D** with *Composite Operation = Merge*, plus **Composite Collider 2D** (this adds a Rigidbody2D: set its *Body Type = Static*).
   The merged collider stops Nim from catching on the seams between tiles.
3. Paint a floor and a few platforms with any 16×16 tile (a plain square sprite is fine for greybox).

## 3. Player object
1. Create an empty GameObject `Player` (layer **Player**) at a spot above the floor.
2. Add components:
   - **Rigidbody2D**: Dynamic, Gravity Scale left at 1 (the script controls it). Set *Material* to a Physics Material 2D with **Friction 0** so Nim doesn't stick to walls.
   - **CapsuleCollider2D**: size about `0.75 × 0.95` (just under 1 tile), offset `(0, 0.475)`.
   - **PlayerInputReader**, **PlayerController**, **PlayerVisuals**, **PlayerRespawn**
3. Add a child `Visual` with a **SpriteRenderer** using Nim's sprite. Set the sprite's **pivot to Bottom**, PPU 16, and Point filter.
   Drag `Visual` into *PlayerVisuals → Visual Root*.

## 4. Movement settings asset
*Project window → Create → Cloudfall → Player Movement Settings* → save it in `Assets/_Project/ScriptableObjects/`.
- Set **Ground Layers = Ground**.
- Drag it into *PlayerController → Settings*.

If you leave this empty the controller uses built-in defaults, but then the ground check tests every layer.

## 5. Camera (pixel perfect + follow)
1. Select *Main Camera*: add **Pixel Perfect Camera** with *Assets PPU = 16* and *Reference Resolution = 320 × 180*. Set *Crop Frame = None* and *Grid Snapping = Upscale Render Texture* for the crispest pixels.
2. *GameObject → Cinemachine → Targeted Cameras → Follow Camera*. Set *Tracking Target = Player*.
   On its **Position Composer** set *Lookahead Time ≈ 0.2* and a small dead zone, and add the **Cinemachine Pixel Perfect** extension.

## 6. Hazards and checkpoints
- **Pit:** an empty object with a **BoxCollider2D (Is Trigger)** + **Hazard** (*Kind = Fall*). Always sends Nim back ("Watch your step!").
- **Updrafts:** see [FIRE_POWER.md](FIRE_POWER.md).
- **Water, fire, lava, wind:** **Hazard** with *Kind = Element* and the matching *Element*. It only harms the form weak to it (Earth←Water, Water←Fire, Fire←Air). Tick *Harms All Forms* for deadly stuff like deep lava.
- **Messages UI:** Canvas → Panel with **CanvasGroup** + **DefeatMessageUI** → child *TextMeshPro - Text (UI)* assigned to *Text*. Shows Ben's lines when Nim poofs.
- **Form colour:** add **PlayerFormVisuals** to the Player (draw Nim in white so the tint reads).
- **Checkpoint:** an object with a **BoxCollider2D (Is Trigger)** + **Checkpoint** (optionally a sprite to swap when activated).

## 7. Press Play
| Action | Keyboard | Gamepad |
|---|---|---|
| Move | A/D or ←/→ | Left stick / D-pad |
| Jump (hold = higher) | Space | A / Cross |

Select the Player to see the ground-probe gizmo (green = grounded).

## Tuning cheat sheet (in the settings asset, editable live in Play Mode)
| Want… | Change |
|---|---|
| Higher / lower jump | `jumpHeight` (tiles) |
| Snappier jump | lower `timeToApex` |
| Floatier peak | lower `apexGravityMultiplier` |
| Heavier fall | raise `fallGravityMultiplier` |
| Short hops shorter | lower `jumpCutMultiplier` |
| Less slidey | raise `groundDeceleration` |
| More forgiving ledges | raise `coyoteTime` / `jumpBufferTime` |

> Settings changed in Play Mode on a **ScriptableObject asset** are kept after you stop. Note down values you like.

## Hooks for element powers (next step)
`PlayerController` already exposes what the powers need:
- `ExtraAirJumps` → Air double jump
- `FallSpeedOverride` → Air glide
- `AddVelocity(...)` → updrafts, gusts, bounce
- `InputLocked`, `Teleport(...)`, and the `Jumped` / `Landed` events

## Effects and atmosphere (game feel)
The test level also shows the effects layer. It's all code, with no art needed:
- **`Fx`** (`Scripts/Core/Fx.cs`): one-line particle effects (`Fx.Dust`, `Fx.Splash`, `Fx.Steam`, `Fx.Embers`, `Fx.Rubble`,
  `Fx.Sparkle`, `Fx.Poof`, `Fx.Wind`) and screen shake (`Fx.Shake(0.2f)`). Puzzles already call them when they react.
- **`PlayerFx`**: Nim's dust, glide wisps, dash streaks, stomp shake, form-change poof, and a glow tinted to the current form.
- **`LightFlicker`**: soft flicker for URP Light 2D (flames, lava, crystals, runes).
- **`ParallaxLayer`**: background layers that scroll slower than the level, for depth.
- **`AtmosphereDirector`**: blends the sky, horizon glow and global light per region (meadow → water → earth → fire → air → storm).
- Post-processing: a Global Volume with bloom, vignette and colour adjustments (`Assets/_Project/Rendering/TestLevelVolume.asset`).

When Ben's art arrives, replace the generated sprites in `Art/Sprites/Generated` and keep all the components.

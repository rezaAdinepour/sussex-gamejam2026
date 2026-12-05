# 🌬️ Air Power: setup and puzzle guide

Air is the last power, regained at the top of the great tree on **Skyroot Isle**. It's all about movement.
These abilities work **while Nim is in Air form**:

| Ability | Input | Effect |
|---|---|---|
| **Double jump** | Jump again in mid-air | One extra jump per airtime |
| **Glide** | **Hold** jump while falling | Drift down slowly (max fall 2.2 tiles/s) |
| **Gust** | **J** (X / Square) | Burst of wind in front: spins windmills, blows out flames, pushes light objects, wakes Air runes |
| **Air dash** | **J** in the air | Gust + a short horizontal dash (once per jump) |

⚠️ **Air form is weak to Earth** (team decision, which completes Ben's loop Earth ← Water ← Fire ← Air ← Earth):
touching an Earth hazard (crystal spikes, falling rocks, a rockslide) as Air →
*"Nim has been grounded. Air and Earth don't mix!"*. Gusts are also too weak to move heavy stone blocks.

## Scripts

| Script | Folder | Role |
|---|---|---|
| `AirPower` | Elements | Double jump, glide, gust, air dash |
| `IAirReactive` | Elements | Interface: implement it to react to gusts |
| `Windmill` | Puzzles | Spins up with each gust and drives lifts while spinning |
| `WindGust` | Puzzles | Sideways wind zone that blows in a rhythm (Windy Cliffs bridge) |
| `ElementSwitch` | Puzzles | Rune that wakes for one element: Water, Earth, Fire or Air |
| `PuzzleLock` | Puzzles | **Replaces FlameLock.** Opens when its inputs are solved (All / Any) |
| `IPuzzleSignal` | Core | Implemented by Flame, PressurePlate, WaterBasin, Windmill, ElementSwitch |
| `Flame` *(updated)* | Puzzles | Gusts now blow flames out (*Can Be Blown Out*) |

Player change: `PlayerController.ApplyWind(...)` for sideways wind (eases in and out on top of running).

## 1. Player setup
Add **AirPower** to the `Player`. Test with *PlayerElements → Start Unlocked → + Air*.
Select the Player to see the white **gust gizmo** box.

## 2. Puzzle pieces

### Windmill: "blow to lift"
```
Windmill (CircleCollider2D trigger, Windmill)
 └─ Blades (sprite, pivot = centre)
Lift (MovingPlatform: Driven)  → drag into Linked Platforms
```
Each gust adds *Spin Per Gust*. It winds down at *Spin Decay*, so the lift sinks again unless you keep blowing.
*Threshold Only* = the lift goes all the way up once the windmill is spinning fast enough.

### Wind gust zone: "time your steps"
```
Gust (BoxCollider2D trigger over the bridge, WindGust: Wind Speed = -6, Blow 2 s, Calm 2 s)
 ├─ WindParticles  ← Blowing Objects
 └─ AirHazard (trigger + Hazard: Element = Air)  ← Blowing Objects (blows out Fire-form Nim)
```
Give neighbouring zones different *Start Offset* values for a wave pattern. A `PuzzleLock` can **calm** them (*Winds To Calm*).

### Earth hazard (Air's weakness)
Crystal spikes or a rockslide: trigger collider + **Hazard** (*Kind = Element, Element = Earth*). Only Air-form Nim is harmed.

### Element switch and Puzzle lock (finale)
```
Rune_Water (BoxCollider2D, ElementSwitch: Element = Water)
Rune_Earth (BoxCollider2D, ElementSwitch: Element = Earth)   ← stomp next to it
Rune_Fire  (BoxCollider2D, ElementSwitch: Element = Fire)
Rune_Air   (BoxCollider2D, ElementSwitch: Element = Air)
StormHeart (PuzzleLock: Inputs = the 4 runes, Mode = All, Stay Open)
            → On Opened: play the ending (reunite with the cloud family)
```

## 3. Suggested layouts (matches the map)

**Skyroot Isle (earn Air):**
1. Arrive by the Fire updraft from Ember Peak.
2. **Challenge:** climb the great tree on leaf platforms to `Orb_Air` in the canopy.
3. **Teach:** a gap too wide to jump. Double jump. Then a longer one: glide.
4. **Test:** a windmill lift up to the cliff, with a lit torch you must blow out to pass as Water form.

**Windy Cliffs / Cloud Home (finale):**
1. Rope bridge with rhythmic **WindGusts** (Air hazard inside, so don't be Fire).
2. Crystal spikes along the cloud path (Earth hazard, so don't be Air while walking past).
3. **Storm Heart:** four runes, one per element, placed so each needs its own form and some form switching on the way:
   - Water rune behind a flame corridor
   - Earth rune on a ledge reached by gliding
   - Fire rune across a waterfall
   - Air rune at the top of a windmill lift
4. All four lit → the storm calms → **ending**: Nim rises into the clouds and reunites with its family. ☁️

## Making new air-reactive objects
```csharp
using Cloudfall.Elements;
using UnityEngine;

public class WindChime : MonoBehaviour, IAirReactive
{
    public void OnGusted(AirHit hit) => GetComponent<AudioSource>().Play();
}
```

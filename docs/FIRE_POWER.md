# 🔥 Fire Power: setup and puzzle guide

Fire is regained at **Ember Peak**. Nim flicks a fast, almost straight spark.

| Input | Keyboard | Gamepad |
|---|---|---|
| Throw spark | **J** | X / Square |
| Aim up | hold **W / ↑** | stick up |
| Aim down (in the air) | hold **S / ↓** | stick down |

**Form rules (Ben's):**
- ⚠️ **Fire form is weak to Air.** Updrafts and gusts with an Air hazard blow Fire-Nim out: *"Nim's spark has been put out. Fire and Air don't mix!"*
- 🔥 Fire form is **safe in flames** that would turn Water-Nim to steam, so it's useful for walking through burning corridors.
- 💦 Sparks **fizzle in water** (any `Hazard` with Element = Water).

## Scripts

| Script | Folder | Role |
|---|---|---|
| `FirePower` | Elements | Throws `FireSpark`s |
| `FireSpark` | Elements | The projectile, calls `IFireReactive.OnIgnited` on what it hits |
| `IFireReactive` | Elements | Interface: implement it to react to sparks |
| `Flame` *(updated)* | Puzzles | Fires, braziers, torches. Water douses, sparks light. Optional *Burn Duration* |
| `PuzzleLock` | Puzzles | Opens doors and turns on updrafts when its inputs (flames, plates, basins…) are solved |
| `BurnableThorns` | Puzzles | Thorn hedge that burns away, and the fire **spreads** to touching thorns |
| `Updraft` | Puzzles | Rising air that lifts Nim (can be switched on by a PuzzleLock) |
| `CoolableLava` | Puzzles | Water cools lava into a stone platform that melts again after a while |

Player change: `PlayerController.ApplyLift(...)` (used by updrafts, and later by Air) and the player body never sleeps, so trigger zones keep working while Nim stands still.

## 1. Player setup
Add **FirePower** to the `Player`. Leave *Spark Prefab* empty for the placeholder ember. Test with *PlayerElements → Start Unlocked → + Fire*.

## 2. Puzzle pieces

### Brazier (light it)
```
Brazier (BoxCollider2D trigger, Flame: Start Lit = OFF)
 ├─ BowlCold    ← Out Objects
 ├─ FireSprite  ← Lit Objects
 └─ Light2D     ← Lit Objects (optional, URP 2D light)
```
- *Can Be Doused* off = stays lit even if water hits it.
- *Burn Duration* = 5 → **timing puzzle**: light both braziers before the first goes out (throwing another spark tops it up).

### Puzzle lock (both braziers → door / updraft)
Empty object with **PuzzleLock** (*Mode = All*): drag the braziers into *Inputs*, the door (`MovingPlatform`, Driven) into *Linked Platforms*, and/or an `Updraft` into *Linked Updrafts*.

### Thorns (burn the hedge)
Each tile: SpriteRenderer + solid BoxCollider2D (Ground) + **BurnableThorns**. Place them touching; one spark burns the whole hedge (*Spread Radius* 1.1). Add a child trigger **Hazard** if they should sting.

### Updraft (ride the hot air)
```
Updraft (BoxCollider2D trigger, e.g. 2 × 8, Updraft)
 ├─ WindParticles               ← Active Objects
 └─ AirHazard (BoxCollider2D trigger + Hazard: Element = Air)   ← Active Objects
```
The Air hazard is what makes Fire-form dangerous here. Leave it out for a "safe" updraft.

### Cooling lava (Water + Fire combo)
```
LavaTile (BoxCollider2D trigger, CoolableLava)
 ├─ Hot   ← Hot Objects: lava sprite + trigger Hazard (Element = Fire, Harms All Forms)
 └─ Cool  ← Cool Objects: stone sprite + solid BoxCollider2D (Ground)
```
Splash it with Water and it becomes stone for *Cool Duration* seconds, blinking before it melts.

## 3. Suggested Ember Peak layout (matches the map)
1. **Challenge (earn the power):** a lava pool blocks the crater. Cool a path with **Water**, **stomp** (Earth) through a cracked floor into the chamber and grab `Orb_Fire`.
2. **Teach:** a thorn hedge blocks the exit. One spark burns it all.
3. **Form twist:** a corridor of flames. Fire-Nim walks through safely, but Water-Nim would turn to steam.
4. **Test:** two braziers with *Burn Duration* on either side of the chamber, wired to a **PuzzleLock** that turns on an **Updraft** out of the crater.
5. **Form twist (Ben's rule):** the updraft is Air. **Switch away from Fire** before jumping in, or the spark goes out.

## Making new fire-reactive objects
```csharp
using Cloudfall.Elements;
using UnityEngine;

public class IceBlock : MonoBehaviour, IFireReactive
{
    public void OnIgnited(FireHit hit) => Destroy(gameObject); // melts
}
```

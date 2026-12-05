# 🪨 Earth Power: setup and puzzle guide

Earth is regained in **Crystal Hollow**. One button does two things depending on where Nim is:

| Where | Press **J** (X / Square) | Effect |
|---|---|---|
| **In the air** | **Stomp** | Short hang, then slam straight down. The shockwave breaks cracked blocks **under and beside** Nim |
| **On the ground** | **Summon stone** | A 1×1 stone block appears in front of Nim. Only one at a time: summoning again crumbles the old one |

⚠️ **Earth form is weak to Water** (Ben's rule): touching a water `Hazard` (Element = Water) as Earth means
*"Nim has turned to mud. Earth and Water don't mix!"*. Switch form (Q/E) before swimming past waterfalls.

## Scripts

| Script | Folder | Role |
|---|---|---|
| `EarthPower` | Elements | Stomp + summon block |
| `StoneBlock` | Elements | The summoned block: solid, heavy, pushable (optional) |
| `IEarthReactive` | Elements | Interface: implement it to react to the stomp shockwave |
| `CrackedBlock` | Puzzles | Floor or wall block that breaks when stomped (can re-form) |
| `PressurePlate` | Puzzles | Pressed by Nim or a stone block, drives doors and lifts (`MovingPlatform`) |

Player change: `PlayerController.VelocityOverride` lets powers take over movement (used by the stomp, and later by Air dash or cutscenes).

## 1. Player setup
1. Add **EarthPower** to the `Player`.
2. *Block Layer Name* = `Ground` (that layer must be in the movement settings' *Ground Layers* so Nim can stand on blocks).
3. Leave *Block Prefab* empty for a placeholder mossy stone. Test with *PlayerElements → Start Unlocked → + Earth*.
4. Select the Player to see the green **shockwave gizmo** box.

> Blocks snap to the **1-unit tile grid**, so keep the Grid / Tilemap at position (0,0,0).

### Optional: real block prefab
SpriteRenderer (16×16 stone) + **Rigidbody2D** + **BoxCollider2D** (0.98 × 0.98) + **StoneBlock**, layer `Ground`.
Untick *Pushable* if blocks should stay where they're summoned.

## 2. The Earth orb
Same as Water: `Orb_Earth` with **ElementOrb** (*Element = Earth*) and a trigger collider.

## 3. Puzzle pieces

### Cracked block: "stomp through"
GameObject with **SpriteRenderer** (cracked stone), solid **BoxCollider2D** (1×1, layer Ground) and **CrackedBlock**.
- **Floor:** a row of them over a hidden room. Jump, stomp, fall through.
- **Wall:** stack them; Nim must stomp **right next to** the wall (shockwave reaches ~1.3 tiles sideways, 1.2 up).
- *Hits Needed* = 2–3 with *Damage Sprites* for tougher rocks.
- *Regrow After* > 0 makes blocks re-form, useful for one-way drops and timing.

### Pressure plate + door: "hold it open"
```
Plate (BoxCollider2D trigger on top, PressurePlate)
 └─ PlateVisual (sprite)

Door (Rigidbody2D, BoxCollider2D on Ground, MovingPlatform: Mode = Driven, Offset = (0, 3))
```
Drag `Door` into *Linked Platforms*. The door slides up while the plate is pressed.
- *Activated By = StoneOnly* forces the player to use a block.
- *Latch* = stays open after one press (gentler).
- *Invert* = pressing **closes** something (or lowers a lift).

## 4. Suggested Crystal Hollow layout (matches the map)
1. **Challenge (earn the power):** use **Water** to grow a vine up into the crystal shrine, then grab `Orb_Earth`.
2. **Teach stomp:** the shrine floor is cracked. Stomp to drop into the hollow below.
3. **Teach summon:** a ledge one tile too high. Summon a block, jump on it.
4. **Test:** a door held by a *StoneOnly* plate. Summon a block on the plate and walk through. A cracked wall behind the door leads to **Ember Peak**.
5. **Form twist (Ben's rule):** a dripping waterfall over the exit. Switch to Water (or Fire) form before passing, or Earth-Nim turns to mud.

## Making new earth-reactive objects
```csharp
using Cloudfall.Elements;
using UnityEngine;

public class CrystalBell : MonoBehaviour, IEarthReactive
{
    public void OnStomped(EarthHit hit)
    {
        GetComponent<AudioSource>().Play(); // ring when Nim stomps nearby
    }
}
```

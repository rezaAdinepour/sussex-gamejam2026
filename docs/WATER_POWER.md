# 💧 Water Power: setup and puzzle guide

Water is the first power Nim regains, in the **Tide Pools**. It shoots a small blob of water
that reacts with the world.

| Input | Keyboard | Gamepad |
|---|---|---|
| Shoot water | **J** | X / Square |
| Aim up | hold **W / ↑** while shooting | stick up |
| Aim down (in the air) | hold **S / ↓** while shooting | stick down |
| Cycle powers (once you have 2+) | Q / E | LB / RB |

## Scripts

| Script | Folder | Role |
|---|---|---|
| `ElementType` | Elements | Enum: Water, Earth, Fire, Air |
| `ElementPower` | Elements | Base class for all powers (cooldown, unlock, equip) |
| `PlayerElements` | Elements | On the player: unlocked powers, equip, cycle, use |
| `ElementOrb` | Elements | Shrine pickup that unlocks a power |
| `ElementRules` | Elements | Which form is weak to which element (Ben's rules) |
| `PlayerFormVisuals` | Elements | Tints Nim to show its current form |
| `WaterPower` | Elements | Shoots `WaterBlob`s |
| `WaterBlob` | Elements | The projectile, calls `IWaterReactive.OnWatered` on what it hits |
| `IWaterReactive` | Elements | Interface: implement it to make anything react to water |
| `VineSeed` | Puzzles | Seed pod that grows a vine (ladder of leaf platforms) |
| `WaterBasin` | Puzzles | Fills with water and raises linked platforms |
| `MovingPlatform` | Puzzles | Lift / floating stone, *Driven* by a puzzle or *PingPong* on its own |
| `Flame` | Puzzles | Fire blocking the path, put out with water (Fire power re-lights it later) |
| `IMovingGround` | Core | Lets the player ride any moving platform |

## 1. Player setup (add to the existing Player)
1. Add **PlayerElements** and **WaterPower** to the `Player` object.
2. Leave *WaterPower → Blob Prefab* empty for now. A placeholder blob in the team water colour `#73b4ca` is made at runtime.
3. To test without collecting the orb: *PlayerElements → Start Unlocked → + Water*.

### Optional: a real blob prefab
Create a GameObject with **SpriteRenderer** (4×4 or 6×6 px water sprite), **Rigidbody2D**,
**CircleCollider2D** (*Is Trigger*, radius ≈ 0.15) and **WaterBlob**. Save it as `PF_WaterBlob` and assign it.
Add a splash particle prefab to *WaterBlob → Splash Effect*.

## 2. The Water orb (shrine reward)
GameObject `Orb_Water` → **CircleCollider2D (Is Trigger)** + **ElementOrb** (*Element = Water*).
Add a child sprite as *Visual* (it bobs). Use `On Collected` for a jingle or a "Press J" prompt.

## 3. Puzzle pieces

### Vine seed: "grow a ladder"
```
VineSeed (BoxCollider2D trigger, VineSeed script, seed sprite)
 ├─ Stem_0        (sprite only)
 ├─ Leaf_0        (BoxCollider2D, Used By Effector + PlatformEffector2D, layer Ground)
 ├─ Stem_1
 ├─ Leaf_1        (…every ~2 tiles up)
 └─ …
```
- List the children bottom → top in *Vine Parts*. They are hidden until the seed is watered.
- **PlatformEffector2D** with *Use One Way* lets Nim jump up through leaves and land on them.
- Set *Water Needed* to 2–3 for seeds that need several splashes.

### Water basin + lift: "fill it up to rise"
```
Basin (BoxCollider2D, WaterBasin)
 └─ WaterLevel  (sprite, pivot = Bottom)

Lift (Rigidbody2D, BoxCollider2D on Ground layer, MovingPlatform: Mode = Driven, Offset = (0, 4))
```
- Drag `Lift` into *WaterBasin → Linked Platforms*. Each splash raises it by *Fill Per Hit*.
- *Drain Per Second* > 0 + *Lock When Full* off = a **timing puzzle** (fill it, then hurry).
- *Only Move When Full* = the lift waits until the basin is full.

### Floating stones (Tide Pools challenge)
`MovingPlatform` with **Mode = PingPong**, e.g. *Offset = (3, 0)* or *(0, 1.5)*, *Pause At Ends = 0.6*.
Give each stone a different *Start Progress* so they move out of sync. Nim rides them automatically.

### Flame: "put out the fire"
```
Flame (BoxCollider2D, Flame)
 ├─ FlameSprite   ← in Lit Objects
 ├─ Blocker       (BoxCollider2D solid)  ← in Lit Objects
 ├─ Heat          (BoxCollider2D trigger + Hazard: Kind = Element, Element = Fire)  ← in Lit Objects, poofs Water-form Nim
 └─ Smoke         ← in Out Objects
```

## 4. Suggested Tide Pools layout (matches the map)
1. **Challenge (earn the power):** cross the sea on 3 *PingPong* stones to reach the rock shrine and touch `Orb_Water`.
2. **Teach:** a dry seed right outside the shrine. Splash it and a short vine grows to the exit ledge.
3. **Test:** a basin with a lift to the cliff top. The last seed sits on the lift, so you must ride up and then grow the vine into **Crystal Hollow**.

## Making new water-reactive objects
```csharp
using Cloudfall.Elements;
using UnityEngine;

public class Sponge : MonoBehaviour, IWaterReactive
{
    public void OnWatered(WaterHit hit)
    {
        transform.localScale *= 1.1f; // grows when wet
    }
}
```
Any collider on that object (or its children) that the blob touches will trigger it.

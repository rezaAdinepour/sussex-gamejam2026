# Game Design Document (v0.2)

> **Working title: _Cloudfall_**
> A cosy 2D elemental adventure platformer. A child born from a fallen storm-cloud fragment
> journeys across a magical world to regain Water, Earth, Fire and Air, restore balance to nature,
> and reunite with the cloud it came from.

---

## 1. Technology

| | |
|---|---|
| Engine | **Unity 6 LTS** (6000.3.23f1, Unity 6.3 LTS), *Universal 2D* (URP) template |
| Language | **C#** |
| Key packages | 2D Tilemap + Tilemap Extras (Rule Tiles), 2D Pixel Perfect (URP), Input System, Cinemachine, 2D Animation |
| Platform | Windows PC (Web build optional for itch.io) |
| Version control | Git + GitHub (Unity `.gitignore`, YAML scenes) |

Unity was chosen so the whole team can work in one engine (a teammate already uses Unity).

---

## 2. Story

1. **A storm rages** over the sky kingdom of the clouds.
2. **Lightning strikes** the Cloud Family.
3. A small **fragment splits off and falls**, and loses all its elemental powers on the way down.
4. It lands in a crater on the shore and becomes **Nim**, a small cloud child (our player).
5. Nim's goal: **regain the four element powers** and become strong enough to rise back into the sky to its **cloud family**.
6. Along the way Nim helps the world. Each region has fallen out of balance since the storm, and each regained power helps restore it.

**Tone:** cosy, hopeful, no game-over screens. Mistakes just poof Nim back to the last checkpoint with a short, gentle message (see 3.3).

---

## 3. Core gameplay

**Genre:** exploration platformer with environmental puzzles.

### 3.1 Fluid movement (the main feel target)
- Acceleration and deceleration curves (not instant start and stop)
- **Variable jump height** (release jump early = short hop)
- **Coyote time** (~0.1 s) and **jump buffering** (~0.1 s)
- Gentle apex hang (lower gravity at the top of a jump), faster fall
- Squash and stretch on jump and land, dust puffs
- Camera: Cinemachine follow with look-ahead and soft dead zone

### 3.2 Element powers
Nim starts with only run and jump. Each region gives one power, and later regions use all the powers collected so far.

| Power | How it's earned | What it does | Puzzle uses |
|---|---|---|---|
| 💧 **Water**: *Splash* | Tide Pools shrine | Shoots a water blob | Grow seed pods into **vine ladders**, fill basins to **raise floating platforms**, douse fires |
| 🪨 **Earth**: *Stone* | Crystal Hollow shrine | In the air: stomp. On the ground: summon one stone block | **Break cracked blocks**, hold down **pressure plates**, block-as-platform |
| 🔥 **Fire**: *Ember* | Ember Peak shrine | Throw a spark | **Burn thorn vines**, **light braziers** (open doors), heat air into **updrafts** |
| 🌬️ **Air**: *Gust* | Skyroot Isle shrine | Double jump, glide, push | Ride **updrafts**, spin **windmills**, push objects from a distance |

**Combos (later puzzles):** Water + Fire on lava = cooled stone platform • Fire + Air = updraft • Earth + Water = mud that sticks blocks • all four = the final storm.

### 3.3 Element forms and weaknesses (Ben's idea)
The power Nim has equipped is also its **form**: Nim's colour changes to match (water blue, earth green, fire orange, air white).
Each form is **weak to one element**. Touching it poofs Nim back to the last checkpoint with one of Ben's messages:

| Form | Weak to | Example message |
|---|---|---|
| 🪨 Earth | 💧 Water (pools, rain, waterfalls) | *"Nim has turned to mud. Earth and Water don't mix!"* |
| 💧 Water | 🔥 Fire (flames, lava, embers) | *"Nim has turned to steam. Water and Fire don't mix!"* |
| 🔥 Fire | 🌬️ Air (gusts, updrafts, wind tunnels) | *"Nim's spark has been put out. Fire and Air don't mix!"* |
| 🌬️ Air | 🪨 Earth (crystal spikes, falling rocks) | *"Nim has been grounded. Air and Earth don't mix!"* (team decision) |
| Falling | always | *"Nim forgot to jump. Watch your step!"* |

This turns **switching forms (Q/E)** into the core puzzle skill: *which form do I need to be in right now?*
- Walking through a waterfall? Don't be Earth. Use Water (or Fire) form.
- A corridor of flames? Douse them from a distance with Water, then switch to Earth to walk through.
- Riding an updraft? Switch away from Fire first.
- Late puzzles chain switches mid-jump (e.g. shoot water as Water → switch to Earth to stomp → switch to Air to glide over a fire pit).

Message lines are editable in a `DefeatMessages` asset. The originals are in [`Ben/GameJam26DeathMessage.txt`](../Ben/GameJam26DeathMessage.txt).

### 3.4 Controls (Input System; keyboard and gamepad)
| Action | Keyboard | Gamepad |
|---|---|---|
| Move | A / D or ← / → | Left stick / D-pad |
| Jump | Space | A / Cross |
| Use power | J | X / Square |
| Cycle power | Q / E | LB / RB |
| Interact | W / ↑ | Y / Triangle |

---

## 4. World and progression

The world is one connected side-view journey, rising from the shore at sea level back up to the clouds.

| # | Region | Theme | Challenge to earn power | Puzzles using power | Gate to next region |
|---|---|---|---|---|---|
| 0 | **Crash Site Shore** | stormy beach, crater | Tutorial: run, jump, wall-hop | none | walk east to the sea |
| 1 | **Tide Pools** 💧 | calm sea, stepping stones | Platform across moving stones to the sea shrine | Fill basin to raise a platform | Grow a vine up the cliff into Crystal Hollow |
| 2 | **Crystal Hollow** 🪨 | purple crystals, cosy house | Use Water vines to climb into the crystal shrine | Smash cracked walls, stone block on pressure plate | Cracked wall opens the tunnel to Ember Peak |
| 3 | **Ember Peak** 🔥 | volcano, sunset, fire temple | Cool the lava with Water and stomp through with Earth to reach the shrine | Burn thorns, light 2 braziers | Lit braziers heat the air into an updraft to the floating island |
| 4 | **Skyroot Isle** 🌬️ | floating island, great tree, waterfall | Climb the great tree to the shrine in its canopy | Glide gaps, ride updrafts | Gust-powered rise into the clouds |
| 5 | **Cloud Home** ☁️ | night sky, moon, cloud family | Final puzzle combining all 4 elements to calm the storm | — | **Ending:** reunite with the family |

Map layout: see **[map/MAP_OVERVIEW.md](map/MAP_OVERVIEW.md)**.

### 4.1 The Tower (team level plan, main game)
The team's paper plan: one vertical level **20 blocks wide** (one 320 px screen) and **40 blocks tall**,
with 16×16 px blocks. Every level combines the powers learned so far. Nim fell from the storm cloud
and climbs back up to it. Built by **Cloudfall → Build Tower Level (main game)** (`Scenes/Tower.unity`).

| Height (blocks) | Band | What happens |
|---|---|---|
| 40+ | Roof | The golden sky: Nim's cloud family and the ending |
| 33–40 (7) | Level 4: The Storm Heart | Crystal spikes (Earth), wind (Air), 4 runes woken by each element, then an updraft through the storm hatch |
| 30–33 (3) | Power 4: Air | Orb, then double jump over the lip |
| 24–30 (6) | Level 3: Ember Steps | Light brazier A, cool the lava (Water), stomp a tunnel (Earth), light brazier B (Fire), then ride the updraft (not as Fire!) |
| 21–24 (3) | Power 3: Fire | Orb, then burn the thorn wall |
| 15–21 (6) | Level 2: The Muddy Tunnel | Swamp puddle (Earth form melts), stomp tunnel (Earth), vine ladder (Water) |
| 12–15 (3) | Power 2: Earth | Orb, then a stone block on the plate opens the hatch |
| 6–12 (6) | Level 1: Splash & Sprout | Douse the fire wall, fill the basin, ride the lift |
| 3–6 (3) | Power 1: Water | Orb, then grow the vine past the lip |
| 0–3 (3) | Tutorial | Move and jump |

- Each band's exit is a gap in the floor above, alternating right and left, so the path zig-zags upward.
- 5 hidden **cloud wisps** (collectibles), plus a title card for each area and an ending screen with the wisp count.
- Each band has its own sky and light colour, and its own ambient particles (fireflies → leaves → dust → embers → wind → storm → sunset).

### 4.2 Competitive layer (speedrun-friendly)
- **Timer** starts when Nim first moves and stops at the family. The **poof** (defeat) counter sits under it.
- **Splits** at every area title, shown green or red against your best split there.
- **Personal best**, a **local top-5 leaderboard** (time, poofs, wisps, date), and **NEW PERSONAL BEST!** on the ending screen.
- **Rank** from three goals: under 5:00, 10 poofs or fewer, every cloud wisp.
  0–3 goals met = *Little Puff* → *Brave Drizzle* → *Storm Climber* → *Cloud Champion*.
- **Quick restart:** R (or gamepad Select) restarts the run instantly.
- Saved with PlayerPrefs (`RunStats`, `RunHUD`, `EndingUI`).

### 4.3 Humanising Nim and the world
- **Nim's face** (`NimFace`): separate eye sprites that blink, look where Nim moves, go wide near anything that
  would poof the current form, squint happily at wisps and orbs, spin dizzy after a respawn, and doze off when idle.
- **Nim's voice** (`NimVoice`): short, warm thoughts in a speech bubble on arriving somewhere new, gaining a power,
  finding a wisp, getting back up (with milestones at 5/10/20/40 poofs), napping, and seeing the family again.
- **Critters** (`Critter`): a frog, a mole, a salamander and a bird. Each hops about, turns to look at Nim, and gives a hint first, then a bit of chat.
  The bird's last line hints that the family has been looking for Nim.

### Companion spirits (optional, from the concept art)
Each shrine releases a small spirit that follows Nim and shows the active power: a **blue water wisp**, a **stone sprite**, a **sun spark**, and a **wind puff**. A **pink heart spirit** at Cloud Home represents the family.

---

## 5. Art and audio
- 16×16 pixel art, PPU 16, point filtering. See **[art/ART_DIRECTION.md](art/ART_DIRECTION.md)** for palette and rules.
- Audio: soft lo-fi or acoustic loop per region. Element SFX: splash, thud, crackle, whoosh.

---

## 6. Jam scope

**Must have (MVP)**
- Player controller with the fluid movement above
- 4 powers, each with at least 1 puzzle
- 6 short regions (1–2 screens each), checkpoints
- Title screen + ending scene

**Nice to have**
- Companion spirits, power combos, collectibles (dew drops), parallax backgrounds, story intro cutscene

**Cut if late**
- Gamepad remapping, save system, extra puzzles

---

## 7. Production plan (step by step)
1. ✅ Concept, story, map overview
2. 🟡 Unity project setup: repo layout ✅, Unity project to be created from the Universal 2D template
3. ✅ Player controller scripts (movement, visuals, respawn): see [PLAYER_SETUP.md](PLAYER_SETUP.md)
4. ⬜ Tilemap + Region 0–1 greybox
5. ✅ Power system (`ElementPower`, `PlayerElements`, orbs) + Water and its puzzles: see [WATER_POWER.md](WATER_POWER.md)
6. ✅ Earth, Fire, Air + their puzzles scripted: see [EARTH_POWER.md](EARTH_POWER.md), [FIRE_POWER.md](FIRE_POWER.md), [AIR_POWER.md](AIR_POWER.md)
7. ⬜ Art pass, audio, UI, intro/ending
8. ⬜ Polish, build, submit

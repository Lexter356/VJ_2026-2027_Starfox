# Starfox 3D — Project plan (Jun Zhe Xia & Daiwei Chen)

Guide document: architecture, task split and checklist. All code is written by us.

Repo layout:
```
VJ_2026-2027_Starfox/      <- git repo root (GitHub: Lexter356/VJ_2026-2027_Starfox)
├── PLAN.md, info.txt      <- docs
├── Starfox/               <- Unity project (Unity 6000.6.9f1, URP)  -> becomes "Projecte/" in the zip
└── Binari/                <- builds (git-ignored)
```

---

## 0. Setup

1. Both use **Unity 6000.6.9f1** exactly (check the lab PCs too).
2. Windows: **Smart App Control must be OFF**, otherwise Windows blocks Unity's compiled scripts.
3. Project lives on the **Windows disk**, never inside WSL.
4. Settings: Asset Serialization = Force Text, Version Control = Visible Meta Files, Active Input Handling = Input System (new).
5. **Merge rule:** never both edit the same `.unity` scene at once. Each person works in their own test
   scene or in prefabs; only one person touches `Level.unity` per day. Pull before opening Unity, commit
   + push when you close it.

---

## 1. Architecture (what each script is responsible for)

Write these yourselves — this is the "what", not the "how".

| Script | Responsibility | Key ideas to research |
|---|---|---|
| `RailMover` | Moves an empty "rail" object forward along +Z at constant speed. Camera and player are **children** of it. | `Transform.Translate`, `Time.deltaTime` |
| `PlayerController` | WASD moves the ship in **local X/Y** inside a clamped rectangle; ship tilts (bank/pitch) toward movement. | `Mathf.Clamp`, `Quaternion.Slerp`, local vs world position |
| `PlayerAim` | Mouse position → ray from camera → point at fixed distance ahead; ship nose looks at it. Draw a crosshair (UI) there. | `Camera.ScreenPointToRay`, `Transform.LookAt` |
| `PlayerWeapons` | LMB: laser (fire rate, level 1/2/3 = single/double/blue). RMB: bomb (limited count, explodes with area damage). | object pooling, `Physics.OverlapSphere` |
| `BarrelRoll` | Double-tap A/D (or Q/E) → 360° roll over ~0.4 s, invulnerable during it, cooldown. | coroutines, flag read by `Health` |
| `Health` (shared) | HP, `TakeDamage`, invulnerability, death event. Used by player, enemies, boss. | C# `event`/`UnityEvent` |
| `PlayerState` | Shield, lives, bombs, laser level. Resets laser level on death. | |
| `GameManager` (singleton) | Lives, current checkpoint, respawn, game over / win, cheat keys **0–3**, ESC → menu. | `SceneManager`, `DontDestroyOnLoad` |
| `Checkpoint` | Trigger on the rail path: stores rail Z position + plays feedback. | `OnTriggerEnter` |
| `Spawner` / level layout | Enemies activate when the rail reaches their Z (avoid everything running from the start). | distance check vs rail Z |
| `EnemyBase` + 3 enemies | e.g. **Turret** (static, aims & shoots), **Swooper** (flies a curve across screen), **Kamikaze** (charges player). | inheritance, `Vector3.MoveTowards` |
| `Boss` | Phases (HP thresholds), weak points, attack patterns. Rail stops at boss arena. | state machine (enum + switch) |
| `PickupDrop`, `Pickup` | Selected enemies drop a Supply Ring, Laser Upgrade or Bomb Refill. The item moves into a reachable lane and stays there until collected or missed. | `Health.onDeath`, `OnTriggerEnter` |
| `MovingHazard`, `ShipCollision` | Obstacles slide horizontally or vertically, rotate around Z, or combine vertical movement with rotation. Collisions cause damage, knockback and camera shake. | Kinematic rigidbodies, `OnTriggerStay` |
| `HUD` | Shield bar, lives, bombs, boss HP bar. | uGUI + TextMeshPro, or UI Toolkit |
| `AudioManager` | Music per scene + SFX one-shots. | `AudioSource.PlayOneShot` |
| `CameraShake`, `HitFlash` | Game feel. | |

Scenes: `MainMenu`, `Level`, `Credits` (+ optional `GameOver`/`Victory` panels inside Level).

Level ≈ 5 min: at rail speed *v*, length = v × 300 s (e.g. 40 u/s → ~12 000 units). Checkpoints at ~1/3 and ~2/3, boss at the end.

---

## 2. Sprints (≈ 1 week each)

Status: ✅ done · 🔄 in progress · ⬜ to do. Updated 2026-12-14. Deadline: **2026-12-18** (feature freeze 2026-12-16).

| Sprint | Jun Zhe | Daiwei | Done when… |
|---|---|---|---|
| **1. Core flight** | ✅ RailMover, PlayerController (WASD + tilt), PlayerAim, crosshair | ✅ Greybox level (cubes) 0–2 min, 🔄 Trello board ([card draft](TRELLO.md), online setup pending) | ✅ Fly the rail with WASD + mouse aim |
| **2. Combat** | ✅ PlayerWeapons (laser + bomb + explosion), ✅ BarrelRoll, ✅ shot layers, ✅ **Health** *(moved from Daiwei)*, ✅ lasers/bombs call `TakeDamage`, ✅ **Turret** enemy + enemy bullets *(moved from Daiwei)*, ✅ **Swooper** | ✅ **Kamikaze** charging enemy | ✅ Shoot and kill 2 enemy types, take damage |
| **3. Game loop** | ✅ GameManager, ✅ checkpoints, ✅ cheat keys 0–3, ✅ Health, lives, respawn on death, game over, ✅ key 0 reloads the scene, ✅ on respawn / keys 1–3: revive enemies after the checkpoint, reset bombs | ✅ 3rd enemy (Sprint 2), ✅ 3 pickups and laser reset, ✅ moving obstacles and collision feedback | ✅ Lose life → respawn at checkpoint, game over → menu |
| **4. Boss + UI** | ✅ Boss (rail stops, 2 phases with smooth speed change, victory sequence → credits), ✅ MainMenu, ✅ Credits, ✅ pause menu (ESC: Resume / Main Menu), ✅ game state (Playing / Dying / Won: first event decides) *(moved from Daiwei)* | ✅ HUD (shield, lives, bombs) *(done by Jun Zhe)*, ✅ laser level + pickup messages | ✅ Full run start → boss → win |
| **5. Art & feel** | ✅ Particle explosions (flash + fire + sparks + smoke, scaled by radius), ✅ laser hit sparks, ✅ pickup burst + spin, ✅ checkpoint burst + HUD message, ✅ death/respawn fade + Game Over screen + teleport fade, ✅ boss HP bar *(Jun Zhe)*, ✅ camera shake + knockback *(Daiwei)* | ✅ pickup models, ⬜ ship/enemy/boss models (Blockbench/MagicaVoxel or credited asset pack), ⬜ skybox, ⬜ **music + SFX (none in the game right now)** | No entity "just disappears" |
| **6. Ship it** | ⬜ Full playthrough + bug hunt (2026-12-15/16), ⬜ remove K test key, ⬜ .exe build, ⬜ demo.avi (OBS + HandBrake ≤150 MB) | ⬜ **Level extended to ~5 min** (team, currently ~2 min), ⬜ Memòria | ⬜ Zip ready (2026-12-18) |

### Sprint 1 · Greybox

Open [Level](Starfox/Assets/Scenes/Level.unity) and edit the sections in [Greybox.prefab](Starfox/Assets/Objects/Greybox/Greybox.prefab). At 30 units per second, each section takes 80 seconds.

| Time | Rail Z | Section | Layout |
|---|---|---|---|
| 0–80 s | 0–2400 | Part 1 | Open lane with kerbs |
| 80–160 s | 2400–4800 | Part 2 | Columns, overhead barriers and moving hazards |
| 160–240 s | 4800–7200 | Part 3 | Covered corridor leading to the boss |

Keys 1 and 2 jump to the checkpoint gates at Z = 2400 and 4800. Key 3 jumps to Z = 7170. Key 0 reloads the level.

### Sprint 2 · Combat

| Enemy | Count | HP | Behaviour |
|---|---:|---:|---|
| Turret | 8 | 30 | Tracks the ship and fires every 1.5 s while in range. |
| Swooper | 12 | 20 | Weaves across the lane and fires once per pass. |
| [Striker](Starfox/Assets/Objects/Striker.prefab) | 1 | 20 | Yellow Swooper variant. Flies straight at 50 units/s without shooting. |
| [Kamikaze](Starfox/Assets/Objects/Kamikaze.prefab) | 14 | 20 | Pulses for 0.9 s, locks the ship's X/Y and charges once. Contact costs 20 shield points. |

The yellow Striker starts at Z = 180. Its overrides are `Speed = 50`, `Weave Amplitude = 0` and `Fire Distance = 0`.

The first red drone starts at Z = 100. A drone or Swooper takes two level-1 laser hits. A turret takes three. To dodge a drone, move sideways after the second pulse or press Q/E just before impact. The three sections contain 11, 11 and 12 regular enemies. Keys 1 and 2 jump to the later sections. The boss has 300 HP.

### Sprint 3 · Pickups and moving obstacles

Open [Level](Starfox/Assets/Scenes/Level.unity) and press Play. Shoot the first red drone and stay in the centre to collect the blue Laser Upgrade. The HUD should show LASER 2. Thirteen enemies have a `PickupDrop` component. Set its prefab and X/Y lane in the Inspector to change a drop. Only a kill triggers a drop.

Each [pickup prefab](Starfox/Assets/Objects/Loop/) keeps the `Pickup` script and sphere trigger on its root. To change the artwork, replace the mesh and material on the `Model` child. Scale the ring to the trigger diameter (2.7 units) and offset the child so the mesh bounds and trigger share a centre.

| Pickup | Effect | First source |
|---|---|---|
| [Laser Upgrade](Starfox/Assets/Objects/Loop/Laser%20Upgrade.prefab) with two blue beams | Single shot → twin shots → blue twin shots. Each beam deals 10 damage at levels 1–2 and 20 at level 3. | Kamikaze 100 |
| [Supply Ring](Starfox/Assets/Objects/Loop/Supply%20Ring.prefab) with a green heart | Restores up to 25 shield points, capped at 100. | Kamikaze 200 |
| [Bomb +1](Starfox/Assets/Objects/Loop/Bomb%20Refill.prefab) with a red bomb icon | Adds one bomb. | Turret at Z = 410 |

Passing a checkpoint keeps the upgrades. Death or keys 1–3 clear loose pickups and projectiles, restore three bombs and reset the laser to level 1.

Parts 2 and 3 share the [Moving Hazard prefab](Starfox/Assets/Objects/Greybox/Moving%20Hazard.prefab). Duplicate an instance and choose its `Motion` in the Inspector.

- `Vertical` moves up and down. `Amplitude` sets the distance above and below the starting height. `Period` sets the seconds per cycle.
- `Rotate` spins around the local Z axis. `Rotation Speed` is in degrees per second. Use a negative value to reverse direction.
- `Vertical And Rotate` combines both movements.
- `Horizontal` slides left and right along X. In `Greybox > Part 3 > Horizontal Hazard`, the pillar moves from X = −6 to X = 6 and back every 4 seconds. Press 2 to start at the checkpoint, 120 units before the pillar.

Hitting a solid obstacle costs 20 shield points, pushes the ship back and shakes the camera for 0.2 s. A barrel roll protects against the hit.

**Interfaces agreed between us** (so our scripts fit together):
- `Health` (on the player and on every enemy): `TakeDamage(int amount)`, `Heal(int amount)`, `ResetHealth()`, and an `onDeath` event set in the Inspector. Ignores damage while the object's `BarrelRoll.isRolling` is true.
- `GameManager`: `PlayerDied()` (called by the player's `onDeath`), `TeleportTo(index)`, `Respawn()`.
- **On respawn** (death or keys 1–3): health full, 2 s invulnerability, bombs back to `startBombs` (3), laser upgrade lost (PDF rule), enemies after the checkpoint revived, enemy bullets removed. Key 0 reloads the whole scene. `PlayerWeapons.ResetWeapons()` is where weapon resets go.
- Layers: `Player` (ship), `PlayerShots` (lasers, bombs), `Enemy` (enemies), `EnemyShots` (enemy bullets). Shots never hit their own side or each other. Bombs only damage `Default` + `Enemy`.
- Enemies: root object on layer `Enemy` with `Health` (its `onDeath` → the enemy's own `Die()`), find the player with `GameObject.FindWithTag("Player")`, die with an explosion + `SetActive(false)` (not `Destroy`, so checkpoints can revive them). Every enemy goes inside the `Enemies` object in the scene; reset any state (e.g. starting position) in `OnEnable()`, which runs each time it's revived. Enemy bullets: `EnemyBullet` prefab on `EnemyShots`.

**Keep evidence for the report as you go:** Trello screenshots per sprint, weekly meeting notes
(date, decisions, who does what), git log graph, Gantt chart.

---

## 3. Requirements checklist (from the PDF)

### Basic (4 pts) — missing basics = 0
- [ ] Level ~5 min, similar to Starfox 64
- [x] 2 checkpoints, respawn there if destroyed
- [x] Decorative elements (buildings…), some collidable → damage
- [ ] Boss at the end, must be defeated to win
- [x] Shield points; 0 → lose a life → respawn at last checkpoint
- [ ] Rail shooter: movement limited in X/Y around a straight Z rail
- [x] Mouse aims, WASD moves
- [x] LMB lasers, RMB bombs
- [x] 3 enemies with different behaviours
- [x] 3 pickups dropped by enemies: Supply Ring (+shield), Laser Upgrade (lost on death), Bomb Refill (+1)
- [x] A couple of obstacles to dodge
- [x] Barrel roll with brief invulnerability
- [x] HUD: shield, lives, bombs, laser level and pickup messages
- [ ] Return to main menu from game
- [ ] 3 screens: menu, play, credits
- [ ] Sound and music
- [x] Keys 0/1/2/3 → start, checkpoint 1, checkpoint 2, boss
- [x] Hold Left Shift to move the rail at 10x speed in the Unity Editor or a Development Build. Release to resume normal flight.

### Interactivity & art (4 pts)
- [ ] Every interaction has sound + visual (particles/animation): hits, pickups, deaths, checkpoints
- [ ] No instant disappear / instant level reset (fade, explosion, respawn animation)
- [ ] Game feel: banking, screen shake, hit-stop, muzzle flash, speed lines
- [ ] Consistent art style everywhere (pick one: low-poly / voxel)

### Memòria (2 pts) — see PDF section 3
- [ ] Title page (FIB + UPC logos), index, page numbers, justified text, ≤1.5 spacing, no blank pages
- [ ] Every figure numbered, captioned, referenced in text
- [ ] Sections: El Joc · Descripció (instructions, window diagram, flow chart, every entity with image) · Metodologia · Conclusions · Bibliografia (with one-line description each — **list every tutorial used**)

### Delivery `NomCognoms.zip`
- [ ] `info.txt` (names) · `memoria.pdf` · `Binari/` (build) · `Projecte/` (**without `Library/`**, unused store assets removed) · `demo.avi` (~1 min, ≤150 MB)

---

## 4. Rules to remember
- Tutorials/courses OK for **learning**, must be cited in the bibliography. **No copied code.**
- Every bug found by the professors costs points → keep a bug list, test with cheat keys.

# Fantasy Dungeon — Free Top-Down Pixel-Style RPG Kit (Unity)

![Characters](media/roster_animated.gif)

**100% free** top-down **pixel-style** RPG asset pack by **Nika Studio** — 18 animated characters, 224 item icons, dungeon tileset, VFX, UI kit and **35 C# scripts (full RPG kit incl. shop, equipment, abilities, minimap, status effects, procedural dungeon generator)** + a playable demo.

> **Honest note on the art:** the sprites are HD *pixel-style* (AI-assisted, hand-curated — fully disclosed), not strict grid pixel art. If you need classic 1px-grid sprites, this isn't that. The value here is the complete, style-consistent kit that runs out of the box — ideal for prototyping and game jams.

➡ **[Download the full pack FREE on itch.io](https://nikastudio.itch.io/fantasy-dungeon-top-down-pixel-rpg-asset-pack-unity-6-urp)** ⬅

## The C# systems (this repo)
| Script | What it does |
|---|---|
| `TopDownCharacterController` | 8-direction movement (walk/run), dual input support |
| `Health` | HP + hurt/death triggers + events + i-frames + damage numbers |
| `EnemyAI` | Chase + attack the Player |
| `PlayerCombat` | Melee attack with animation |
| `PlayerDodge` | Dodge-roll with invulnerability frames |
| `InventorySystem` + `ItemSO` | Slot inventory + ScriptableObject items |
| `LootSystem` | Weighted loot tables + drops + pickups |
| `StatsSystem` | HP/MP/XP/Level with auto level-up |
| `FloatingDamageNumbers` | Zero-dependency floating combat text |
| `InteractionSystem` | E-key interaction (chests, NPCs, doors) |
| `EnemySpawner` | Wave-based spawning |
| `DialogueRunner` | Typewriter dialogue box |
| `SaveSystem` | JSON save/load (position, HP, stats, inventory) |

All systems are dependency-free, work with both Unity Input systems, and ship pre-wired in the pack's demo scenes.

## Quick start
1. Get the full pack (sprites + animators + prefabs + demos) free on itch.
2. Or drop these scripts into any Unity 6 project — they are self-contained.
3. See `SETUP.md` in the pack for the 5-minute guide.

## License
Scripts: MIT (see LICENSE). Art assets (in the pack): free for commercial use **with credit** — "Assets by Nika Studio".

Sprite art is AI-assisted (Higgsfield) and hand-curated; **all code is human-made.**

— Discord + feedback survey: links on the itch page. Help shape the next (XXXXL) pack!

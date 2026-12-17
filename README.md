# Ninja Harvest

**Farm by day, defend by night.**

A 2D top-down pixel art game made in Unity for CSE 4213 Game Programming (final project, 2D track).
A young ninja grows crops during the day and protects them, and the magic sunflower at the centre of the farm,
from monsters at night. Survive five nights and defeat the Giant Raccoon to make the sunflower bloom.

- **Engine:** Unity 6.3 LTS (6000.3.30f1), Universal Render Pipeline (2D), Input System, Cinemachine
- **Platform:** Windows
- **Scene:** `Assets/Scenes/SampleScene.unity`

## How to play

1. Start the game from **Play** in the main menu.
2. **Day (60 s):** plant seeds on the farmland, harvest grown crops, sell them at the shop, and spend gold on seeds,
   weapons, potions and fence upgrades. Damaged fences can be repaired during the day.
3. **Night (120 s):** monsters arrive in waves. Bears eat crops and attack the player; spiders steal crops and run
   away. Keep them away from the crops and the sunflower.
4. **Win:** survive all 5 nights and defeat the Giant Raccoon boss on the final night.
   **Lose:** the player dies or the magic sunflower is destroyed.

### Controls

| Key | Action |
|---|---|
| WASD / Arrow keys | Move |
| Shift | Sprint (uses stamina) |
| Space | Dodge roll (uses stamina, short invulnerability) |
| Left click | Sword attack |
| Right click | Throw shuriken towards the mouse |
| E | Plant / harvest, open the shop, repair a fence |
| Q | Drink a potion |
| 1 - 8 | Select a hotbar item |
| Esc | Pause |

The controls are also listed in **Settings** in the game.

## Features by grading criterion

| Criterion | What is in the game | Where |
|---|---|---|
| **NPC / AI** | Three enemy types, each with its own state machine. **Bear:** Wander, SeekFood, Eat, Chase, Attack, Leave; picks food with a utility score (value / (1 + distance)). **Spider:** Idle, Seek, Steal, Flee; steals a crop and runs off the map. **Giant Raccoon boss:** Intro, Telegraph, Jump, Land, Recover, Enraged (coroutine state machine, enraged at 50% HP). Line of sight with `Physics2D.Raycast`. A* pathfinding on the tilemap grid, where fences cost extra so monsters decide whether to go around or break through. Spawn points are checked with a breadth-first search so every monster can reach the sunflower. All monster values live in ScriptableObjects. | `Scripts/Enemy/BearAI.cs`, `SpiderAI.cs`, `RaccoonBossAI.cs`, `MonsterVision.cs`, `PathGrid.cs`, `PathMover.cs`, `MonsterSpawner.cs`, `MonsterData.cs`, `Data/Monsters` |
| **Controls and feel** | Input System actions, sprint with stamina, dodge roll with input buffer and invulnerability frames, weapon swing, camera shake on hits and boss landings, hit flash and hit effects, in-game hints with arrows that point to off-screen targets. | `Scripts/Player`, `Core/CameraShake.cs`, `Effects`, `UI/TutorialHints.cs` |
| **Game loop and state** | Main menu, day/night cycle, 5 nights, win and lose conditions, pause menu, game over and victory screens with a run summary, restart and return to menu. A central `GameManager` owns the game state and raises events. | `Scripts/Core/GameManager.cs`, `GameStats.cs`, `VictoryCinematic.cs`, `UI/GameOverUI.cs`, `UI/PauseMenuUI.cs`, `UI/MainMenuUI.cs` |
| **Level design** | One hand-built tilemap level (farm, house, shop, stone paths, pond and forest). Nights get harder: more monster waves each night and a boss on the last night. Players are guided with arrows and visual prompts rather than long text. | `Scenes/SampleScene.unity`, `MonsterSpawner` night table |
| **Physics** | Rigidbody2D movement, colliders and triggers, layers for player, enemies, obstacles and fences. Shurikens use circle casts so fast projectiles do not pass through enemies. Interactive objects: fences, crops, sunflower, shop, projectiles, the boss shockwave. | `Combat/Projectile.cs`, `Farming/FenceSegment.cs`, `Combat/Health.cs` |
| **UI / HUD** | Health, stamina and sunflower health bars, gold, day/night label, hotbar, weapon and shuriken slots, boss health bar, shop with tabs. The HUD updates through C# events, not every frame. Menus work with mouse and keyboard (a button is selected when each menu opens). | `Scripts/UI` |
| **Visuals** | Animator controllers for the player (idle, walk, attack, roll, harvest in four directions), monsters and the boss (idle, charge, jump, attack, gold enraged variant), red damage flash, particle effects, day/night lighting with 2D lights, a magic glow when the sunflower blooms, damaged crops turn pale. Consistent pixel art style. | `Animations`, `Core/DayNightLighting.cs`, `Farming/Sunflower.cs` |
| **Audio** | Menu, day, night and boss music; sound effects for combat, farming, shop and UI; music and sound volume sliders in Settings (saved between sessions). | `Scripts/Audio`, `Audio` |
| **Architecture** | Small single-purpose components, ScriptableObjects for crops, items, weapons, fences and monsters, events for communication between systems, an `IDamageable` interface for anything that can take damage. | `Scripts`, `Data` |
| **Build** | Windows build. | Delivered separately as a zip |

## Project structure

```
Assets/
  Scripts/    Audio, Combat, Core, Effects, Enemy, Farming, Items, Player, Shop, UI
  Data/       ScriptableObject assets (crops, items, weapons, fences, monsters)
  Prefabs/    Monsters, boss, crops, fences, shuriken, effects
  Animations/ Animator controllers and clips
  Art/        Project-specific sprites
  Audio/      Music, sound effects, jingles
  ThirdParty/ Ninja Adventure asset pack
```

## Testing shortcuts

To test later nights quickly, these keys work in the Unity editor and in development builds
(or when the game is started with the `-devkeys` launch option). They do nothing in a normal build.

| Key | Action |
|---|---|
| F1 | End the current day or night |
| F2 | Add 100 gold |
| F3 | Damage the three fence pieces closest to the player |

## Credits

- **Art, music, sound effects and font:** [Ninja Adventure Asset Pack](https://pixel-boy.itch.io/ninja-adventure-asset-pack)
  by [Pixel-boy](https://pixel-boy.itch.io/) and AAA, released under CC0 1.0.
- Game design and code: written for this course.

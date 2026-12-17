# Collect & Escape

A first-person 3D horror / stealth game made with **Unity 6 (6000.4.0f1)** for the 3D Game Basics final project.

Find every key in the dark, open the exit gate and escape before the timer runs out, while ghosts hunt you by sight and sound.

- **Team:** <Solo Lev>
- **Members:** Vu Minh Kien
- **Gameplay video:** <https://youtu.be/4Wyxc4qOaWQ>

## Play the game (no Unity needed)

1. Open the `GameBuild` folder.
2. Run `CollectAndEscape.exe` (Windows 64-bit). Keep all files in the folder together.

## Controls

| Input | Action |
|---|---|
| W A S D | Move |
| Mouse | Look |
| Left Shift | Sprint |
| F | Flashlight on / off |
| Esc | Pause / resume |
| R | Restart after winning or losing |
| Left mouse button | Click menu buttons |

Keys are picked up by walking into them. There is no interact key.

## Levels

| | Level 1 - Abandoned House | Level 2 - Dark Maze |
|---|---|---|
| Keys | 5 | 8 |
| Ghosts | 2 | 3 |
| Time | 4:00 | 8:00 |

## Features

- First-person controller (Input System, CharacterController), sprint, flashlight
- Ghost AI: vision cone, hearing, line-of-sight raycasts, Patrol / Chase / Search state machine
- Maze ghosts use breadth-first-search path-finding along corridors
- Locked exit gate with emission / colour change, countdown timer, win / lose, pause, restart, next level
- Dynamic lighting: shadow-casting flashlight, flickering lamps, fog
- Main menu with volume sliders and English / Tieng Viet language switch (saved with PlayerPrefs)
- All sounds generated in code, no imported audio, models or textures

## Open the project in Unity

1. Install **Unity 6000.4.0f1** (Unity Hub).
2. Clone this repository and add the folder in Unity Hub.
3. Open the scene `Assets/Scenes/MainMenu.unity` and press Play.

Scenes (in build order): `MainMenu`, `Level1`, `Level2`.

## Code overview (`Assets/Scripts`)

| Script | Purpose |
|---|---|
| `PlayerController` | Movement, mouse look, flashlight |
| `GameManager` | Rules, timer, HUD, pause, win / lose, scene flow |
| `Collectible`, `ExitGate`, `ExitZone` | Keys, gate, level exit |
| `EnemyAI` | Level 1 ghost (waypoints) |
| `MazeGhost`, `MazeGrid` | Level 2 ghost and BFS path-finding |
| `FlickerLight` | Flickering lamps |
| `Sfx` | Procedural sound effects |
| `GameSettings`, `Loc`, `LocalizedLabel` | Volume and language settings |
| `MainMenu`, `UiFactory` | Menu and UI builder |

## Credits

Unity 6, URP, Input System, TextMeshPro (Liberation Sans font bundled with it). No other external assets.

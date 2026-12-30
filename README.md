# Galaxy Strike

A 3D rail shooter made with Unity 6. The ship follows a scripted flight path over an alien valley while you dodge the hills, aim the lasers and take down enemy waves, with the crew talking to you over the radio.

![Firing at an enemy wave](docs/screenshots/3.jpg)

| Enemy wave ahead | Radio dialogue during the flight |
| :---: | :---: |
| ![Enemy wave](docs/screenshots/1.jpg) | ![Dialogue](docs/screenshots/2.jpg) |

## How to play

| Control | Action |
| --- | --- |
| Arrow keys | Move the ship |
| Mouse | Aim the crosshair |
| Left mouse button or Space | Fire the lasers |

Hitting the terrain or an enemy destroys the ship and restarts the level.

## What is inside

- **Timeline-driven level.** The flight path, enemy waves and dialogue are sequenced with Unity Timeline and signals.
- **Ship control.** Movement is clamped to the screen, and the ship pitches and rolls with the input (`PlayerMovement.cs`).
- **Aiming.** The mouse position is projected into the world and both lasers turn towards it (`PlayerWeapon.cs`).
- **Enemies.** Lasers are particle systems. Each enemy counts particle hits, then explodes and adds to the score (`Enemy.cs`, `Scoreboard.cs`).
- **Radio dialogue.** Character portraits and subtitles advance from Timeline signals (`DialogueLines.cs`).

**Built with** Unity 6, C#, URP, Input System, Timeline, Terrain Tools, TextMesh Pro.

## Open the project

1. Install **Unity 6000.3.8f1** from Unity Hub.
2. Clone the repository and add the folder in Unity Hub.
3. Open `Assets/Scenes/MainLevel.unity`.

> **About the art and audio.** The ships, characters, voice lines, music, skybox, trees and terrain samples come from GameDev.tv course packs and Asset Store packs. They are licensed for use in the game but not for redistribution, so they are **not** in this repository. A fresh clone has all the code, scenes, prefabs and settings, but models, textures and sounds will show as missing until those packs are imported.

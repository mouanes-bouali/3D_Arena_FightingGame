# Samurai Monkey

Samurai Monkey is a Unity third-person arena-fighting prototype focused on character combat, movement, and enemy behavior. It is an evolving project, so features and controls may change.

## Features

- Combat systems for attacks, defense, hit detection, and character stats
- Player movement, including running, jumping, and dashing
- Enemy behavior using state machines and a shared blackboard
- Free-look, lock-on, and cinematic camera modes
- Character HUD, visual effects, and audio

## Requirements

- Unity **6000.0.52f1**
- Unity Hub

The project uses the Universal Render Pipeline. Unity will resolve the required packages from `Packages/manifest.json` when the project is opened.

## Open the project

1. Clone the repository:

   ```sh
   git clone https://github.com/mouanes-bouali/3D_Arena_FightingGame.git
   ```

2. In Unity Hub, choose **Add** and select the cloned project folder.
3. Open it with Unity **6000.0.52f1**.
4. Open `Assets/Scenes/SampleScene.unity`.

## Project structure

Gameplay scripts are under `Assets/Codes/`, organized by responsibility:

| Folder | Responsibility |
| --- | --- |
| `AI/` | Enemy decision-making, states, and blackboard |
| `Camera/` | Camera managers and camera modes |
| `Character/` | Character setup, animation, and shared character behavior |
| `Combat/` | Attacks, defense, and hit detection |
| `Core/` | Shared core types |
| `Input/` | Player and AI input handling |
| `Interfaces/` | Shared gameplay interfaces |
| `Movement/` | Movement, jumping, dashing, and related actions |
| `Player/` | Player controller and player-specific combat/stats |
| `UI/` | HUD, menus, and match/death screens |
| `VFX_Audio/` | Character effects and sound |
| `_Glue/` | Shared events and action-state coordination |

## Input

Input uses Unity's Input System. The input callback implementation is in `Assets/Codes/Input/PlayerInput.cs`. The repository contains multiple `.inputactions` assets; `Assets/JammoActions.inputactions` includes the `Run`, `LockOn`, `Charge`, and `Block` actions referenced by `PlayerInputHandler`. Check the `PlayerInput` component in the scene you use to confirm which action asset is assigned.

## Architecture

`Assets/Codes/ARCHITECTURE.md` describes the current code organization. The documents in `docs/` describe proposed architecture and planned refactoring; treat them as future direction rather than a guarantee that every proposed rule is implemented today.

# Samurai Monkey

Samurai Monkey is a third-person arena fighter prototype built with Unity. The project focuses on character combat, movement, and enemy behavior.

## What is in the project

- Combat systems for attacks, defense, hit detection, and character stats
- Player movement, including running, jumping, and dashing
- Enemy behavior built around state machines and a shared blackboard
- Free-look, lock-on, and cinematic camera modes
- Character HUD, visual effects, and audio

Gameplay code is grouped by area under `Assets/Codes/` (`Character`, `Combat`, `Movement`, `AI`, `Input`, `Camera`, and `UI`).

## Open the project

1. Clone the repository:

   ```sh
   git clone https://github.com/mouanes-bouali/3D_Arena_FightingGame.git
   ```

2. In Unity Hub, add the cloned folder and open it with **Unity 6.0.52f1**. The project uses the Universal Render Pipeline; Unity will resolve the packages listed in `Packages/manifest.json`.
3. Open `Assets/Scenes/SampleScene.unity`.

## Input

Input is handled with Unity's Input System. The action asset is `Assets/InputSystem_Actions.inputactions`, and gameplay callbacks are in `Assets/Codes/Input/PlayerInput.cs`.

## Architecture notes

The code is organized by gameplay subsystem rather than Unity package. `docs/NEW_ARCHITECTURE.md` describes the direction of the architecture, and `docs/REFACTOR_PLAN.md` tracks planned cleanup and restructuring; treat those documents as plans, not a claim that every target rule is already implemented.

This is an evolving prototype, so features and controls may change as development continues.

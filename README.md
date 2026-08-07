# 🥷 Samurai Monkey — 3D Arena Fighting Game

A 3D arena fighting game built in **Unity** featuring a samurai character ("Sanzuko") with a full combat system, enemy AI, and package-based architecture.

> **Note:** This is a Unity project. Open it with **Unity Editor** (see [Requirements](#requirements)).

---

## 🎮 Features

- **Combat System** — Attacks, blocks, parries, hit detection, posture & spirit mechanics
- **Enemy AI** — FSM + Blackboard driven AI with attack/defend decision making
- **Movement** — Walk, run, dash (spirit-consuming), jump, rotation
- **Character Stats** — Health, Posture, Spirit managed via `CharacterBase`
- **VFX & Audio** — Particle effects, hit-stop, sound banks
- **UI** — Health bar, spirit gauge, posture bar, HUD
- **Camera** — Free-look, lock-on, and cinematic modes (Strategy pattern)

---

## 📁 Project Structure

```
3D_Arena_FightingGame/
├── Assets/
│   ├── Codes/              # All game scripts (organized by feature)
│   │   ├── _Glue/          # Events + permissions (CharacterEvents, ActionChecker)
│   │   ├── Character/      # CharacterBase, StunManager, ComponentsManager
│   │   ├── Combat/         # CombatSystem, CombatLogic, DefendHandler, HurtBox
│   │   ├── Movement/       # PlayerMovementController, DashLogic, JumpLogic
│   │   ├── AI/             # AIBrain, BlackBoard, CombatStatesFSM, MovementStatesFSM
│   │   ├── Input/          # IInputHandler, PlayerInput
│   │   ├── Camera/         # CameraManager, CameraMode strategies
│   │   ├── Interfaces/     # ICombatant, IHealth, IMovable, IAttackDirection
│   │   ├── VFX_Audio/      # CharacterVFX, VFXBank, SoundBank
│   │   └── UI/             # CharacterHUD, HUDRenderer, HUDManager
│   ├── Scenes/             # Unity scenes
│   ├── Prefabs/            # Reusable prefabs
│   ├── Materials/          # Materials & shaders
│   └── ...                 # Art, models, textures, audio
├── Packages/               # Unity package manifest
├── ProjectSettings/        # Unity project settings
└── docs/                   # Architecture & refactor documentation
```

---

## 🚀 Getting Started

### Requirements

- **Unity** 2021.3 LTS or newer (HDRP recommended)
- **Git** (for cloning)

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/mouanes-bouali/3D_Arena_FightingGame.git
   ```

2. **Open in Unity**
   - Launch Unity Hub
   - Click **Add** → select the project folder
   - Open with a compatible Unity version

3. **Open a scene**
   - Navigate to `Assets/Scenes/`
   - Open the main arena scene (or `Main Menu.unity`)

4. **Play** ▶

---

## 🎮 Controls

| Action | Input |
|--------|-------|
| Move | WASD / Left Stick |
| Attack | Mouse Left / X |
| Block / Parry | Mouse Right / B |
| Dash | Space / A |
| Jump | Space (double-tap for dash) |
| Lock-on | Q / Right Stick Click |

> Input bindings are defined in `Assets/InputSystem_Actions.inputactions`.

---

## 🏗️ Architecture

The project follows a **package-based architecture** with strict dependency rules:

- **`CharacterBase`** owns only health, posture, and spirit values
- **`StunManager`** is the single source of stun/death state
- **`CharacterEvents`** (static event bus) handles all cross-system communication
- **`ActionChecker`** is the only permission system
- **`IInputHandler`** is used for ALL input (player vs AI)
- **`ComponentsManager`** is the only place that enables/disables components

### Design Patterns

| Pattern | Usage |
|---------|-------|
| **Observer** | `CharacterEvents` static event bus |
| **Strategy** | `IInputHandler` (player vs AI), `CameraMode` (FreeLook, LockOn, Cinematic) |
| **Factory** | `CharacterBootstrap` + `CharacterProfile` ScriptableObjects |
| **FSM** | `CombatStatesFSM`, `MovementStatesFSM` |
| **Blackboard** | `BlackBoard` class for AI shared data |
| **Component** | `Ability` abstract class for pluggable abilities |

See **[docs/NEW_ARCHITECTURE.md](docs/NEW_ARCHITECTURE.md)** for the full architecture documentation.

---

## 📚 Documentation

| Document | Description |
|----------|-------------|
| [docs/NEW_ARCHITECTURE.md](docs/NEW_ARCHITECTURE.md) | Target package-based architecture & dependency rules |
| [docs/REFACTOR_PLAN.md](docs/REFACTOR_PLAN.md) | Incremental refactor plan (6 phases) |
| [.cursor/rules/samurai-monkey-architecture.mdc](.cursor/rules/samurai-monkey-architecture.mdc) | Architecture rules & code quality goals |

---

## 🛠️ Development

### Adding a New Character

1. Create a `CharacterProfile` ScriptableObject
2. Implement `CharacterBase` (or extend an existing one)
3. Wire up via `CharacterBootstrap`
4. Add animations, VFX, and audio via the event bus

### Adding a New Ability

1. Create a class extending `Ability`
2. Implement `Init(CharacterBase)`, `Tick()`, and optional hooks
3. Register it in the character's ability runner

### Adding a New Enemy

1. Create an AI state machine (extend `AIState`)
2. Add states to `CombatStatesFSM` / `MovementStatesFSM`
3. Configure via `BlackBoard` and `CharacterProfile`

---

## 🧹 Code Quality Rules

- **No `Debug.Log`** calls in committed code
- **No duplicate** `isDead`/`isStunned` booleans — use `StunManager`
- **No direct** references to `PlayerInputHandler` — use `IInputHandler`
- **No ad-hoc** action gating — use `ActionChecker`
- **Event subscriptions** must be stored and unsubscribed in `OnDestroy`

---

## 📄 License

This project is for educational/portfolio purposes. Third-party assets (models, textures, audio) retain their respective licenses.

---

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/your-feature`)
3. Commit your changes (`git commit -m 'Add some feature'`)
4. Push to the branch (`git push origin feature/your-feature`)
5. Open a Pull Request
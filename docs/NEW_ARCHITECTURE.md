# Samurai Monkey — Target Architecture

This document describes the package-based layout, dependency rules, and how systems communicate.

---

## 0. Current Layout (Assets/Codes) — Package Folders

Scripts are grouped by feature under **Assets/Codes/**:

| Package | Contents |
|--------|----------|
| **_Glue/** | **Events + permissions only:** CharcterEvents, PlayerActionChecker, ActionState |
| **Character/** | CharacterBase, CharacterProfile, StunManager, ComponentsManager, AnimationController, CharacterBootstrap, Senzuko, SenzukoAnimationController |
| **Combat/** | CombatSystem, CombatLogic, DefendHundler, DirectionReader, HurtBox |
| **Movement/** | PlayerMovmentController (thin; uses MoveLogic, DashLogic, JumpLogic), MoveLogic, DashLogic, JumpLogic, PlayerMovment (IMovable), PlayerAttack, glitch (Dash), Projectile, ShootingHundler, AttackHundler |
| **Input/** | InputHandler (IInputHandler), PlayerInput |
| **AI/** | AiBrain, BlackBoard, States, CombatStates, MovmentState, AICombatDecider, AiInput |
| **Camera/** | CameraManager, BotCameraManager, ICameraManager, CameraMode, FreeLookCameraMode, LockOnCameraMode, CinematicCameraMode |
| **Interfaces/** | IAttackDirection, ICombatant, Ihealth, Imovable |
| **VFX_Audio/** | CharacterVFX, SanzukoVFX, VFXBank, Sounds/ (PlayerS, Arena) |
| **UI/** | CharcterHud, HUDRenderer, HudManager, MatchManger |

- **_Glue** is minimal: only the event bus and action-permission system. Camera, Interfaces, Bootstrap, and Match live in their own packages.
- **Movement** uses SRP: MoveLogic (walk/run), DashLogic (dash/cooldown), JumpLogic (jump/gravity). PlayerMovmentController keeps all [SerializeField] and orchestrates these three.
- Empty folders (events, HUD, VFX, EnemieAI) have been removed.

---

## 1. Target Folder Structure (Future / Features)

```
Assets/
├── Features/
│   ├── Character/           ← Core (others depend on this)
│   │   ├── CharacterBase.cs
│   │   ├── CharacterProfile.cs
│   │   ├── StunManager.cs
│   │   ├── ComponentsManager.cs
│   │   ├── AnimationController.cs
│   │   └── (concrete: Senzuko.cs, SenzukoAnimationController.cs)
│   │
│   ├── Combat/
│   │   ├── CombatSystem.cs
│   │   ├── CombatLogic.cs
│   │   ├── DefendHandler.cs
│   │   ├── DirectionReader.cs
│   │   └── HurtBox.cs
│   │
│   ├── Movement/
│   │   ├── PlayerMovementController.cs
│   │   ├── PlayerMovementLogic.cs
│   │   ├── DashHandler.cs
│   │   ├── GroundChecker.cs
│   │   ├── MovementFSM.cs
│   │   └── Dash.cs (hologram VFX for dash)
│   │
│   ├── AI/
│   │   ├── AIBrain.cs
│   │   ├── BlackBoard.cs
│   │   ├── AICombatDecider.cs
│   │   ├── AIInputHandler.cs
│   │   ├── States.cs (abstract)
│   │   ├── CombatStatesFSM.cs + (IdleC, EngagingC, AttackingC, …)
│   │   └── MovementStatesFSM.cs + (IdleM, MovingM, BackingOffM, …)
│   │
│   ├── VFX_Audio/
│   │   ├── CharacterVFX.cs
│   │   ├── CharacterAudio.cs
│   │   ├── SanzukoVFX.cs
│   │   ├── HitStop.cs
│   │   ├── SoundBank.cs (ScriptableObject)
│   │   ├── VFXBank.cs (ScriptableObject)
│   │   ├── FightingMap.cs
│   │   └── BlossomForestMap.cs (and other arenas)
│   │
│   └── UI/
│       ├── CharacterHUD.cs
│       ├── HUDRenderer.cs
│       ├── HUDManager.cs
│       ├── HealthBar.cs (optional split)
│       ├── SpiritGauge.cs (optional split)
│       └── PostureBar.cs (optional split)
│
└── _Glue/
    ├── GameEvents.cs              ← was CharacterEvents (single event hub)
    ├── CharacterBootstrap.cs      ← wires profile → all systems
    ├── CharacterCombatBridge.cs   ← exposes Character stats to Combat
    ├── CharacterVFXBridge.cs      ← passes profile data to VFX/Audio
    ├── IInputHandler.cs
    ├── PlayerInputHandler.cs      ← lives here; only _Glue references it by type
    ├── ICameraManager.cs
    ├── CameraMode.cs
    ├── FreeLookCameraMode.cs
    ├── LockOnCameraMode.cs
    ├── CinematicCameraMode.cs
    ├── PlayerCameraManager.cs
    ├── BotCameraManager.cs
    ├── ActionChecker.cs
    ├── ActionState.cs
    └── (shared enums: AttackDirection, AttackType, etc.)
```

**Note:** Interfaces and shared enums used by multiple features live in **_Glue** so no feature depends on another feature’s namespace. Camera is in _Glue because it is used by both Movement and AI and stays strategy-based (CameraMode).

---

## 2. Dependency Rules

- **Character** has **no** references to other features. Other packages reference Character (e.g. CharacterBase, CharacterProfile) or _Glue only.
- **Combat** may reference: Character (for stats), _Glue (GameEvents, IInputHandler, ActionChecker, enums). No Movement, AI, UI, VFX_Audio.
- **Movement** may reference: Character (for stats), _Glue (GameEvents, ICameraManager, ActionChecker, IInputHandler). No Combat, AI, UI, VFX_Audio.
- **AI** may reference: Character (for stats), Combat (to trigger attacks via same GameObject or bridge), Movement (to move via same GameObject or bridge), _Glue (GameEvents, ActionChecker, IInputHandler). Prefer interfaces/bridges so AI doesn’t depend on concrete CombatSystem/Movement types if possible.
- **VFX_Audio** and **UI** reference **only** _Glue (GameEvents and optional bridges). They do **not** reference Character, Combat, Movement, or AI by type; they react to events and, if needed, receive data via bridges (e.g. CharacterVFXBridge).

```
                    ┌─────────────────────────────────────────┐
                    │                  _Glue                   │
                    │  GameEvents, Bridges, IInputHandler,    │
                    │  ActionChecker, Camera, Bootstrap       │
                    └───────────────────┬─────────────────────┘
                                        │
         ┌───────────────────────────────┼───────────────────────────────┐
         │                              │                               │
         ▼                              ▼                               ▼
┌─────────────────┐           ┌─────────────────┐           ┌─────────────────┐
│   Character     │           │     Combat      │           │    Movement      │
│ (core stats,    │ ◄─────────│ (attacks,       │           │ (walk, dash,     │
│  stun, anim)    │           │  block, parry)   │           │  jump, rotate)   │
└────────┬────────┘           └────────┬────────┘           └────────┬────────┘
         │                             │                             │
         │                    ┌────────┴────────┐                     │
         │                    │       AI        │◄────────────────────
         │                    │ (FSM+Blackboard)│
         │                    └────────┬────────┘
         │                             │
         └─────────────────────────────┼─────────────────────────────┘
                                      │
                    ┌─────────────────┴─────────────────┐
                    ▼                                   ▼
           ┌─────────────────┐                 ┌─────────────────┐
           │   VFX_Audio     │                 │       UI         │
           │ (events only)   │                 │ (events only)    │
           └─────────────────┘                 └─────────────────┘
```

All cross-package communication goes through **_Glue** (GameEvents + bridges). Arrows mean “can reference” or “gets data via _Glue”.

---

## 3. How Communication Works

### 3.1 Event bus (Observer)

- **GameEvents** (in _Glue) is the **single** static event hub (current CharacterEvents).
- Any feature can **raise** events (e.g. OnAttack, OnDash, OnHit, OnPostureBroken).
- Any feature can **subscribe** in its own classes and **unsubscribe** in OnDestroy.
- No feature holds a direct reference to another feature’s MonoBehaviour or manager for the purpose of “telling it something”; they use events.

### 3.2 Bridges (when data is needed)

- **CharacterCombatBridge:** _Glue component that has a reference to CharacterBase (or profile) and exposes to Combat only what it needs (e.g. deflect window, damage values). Combat asks the bridge, not CharacterBase directly, if we want strict package boundaries.
- **CharacterVFXBridge:** _Glue component that receives CharacterProfile (or clip/prefab lists) and provides them to VFX_Audio so that VFX/Audio don’t depend on Character or ScriptableObject assets directly.
- **CharacterBootstrap:** In _Glue; runs once per character. Reads CharacterProfile and wires Character, Combat, Movement, Camera, and optionally bridges. No feature knows about Bootstrap except at startup.

### 3.3 Input (Strategy)

- **IInputHandler** is in _Glue. **PlayerInputHandler** and **AIInputHandler** implement it.
- Combat and Movement **only** use **IInputHandler** (PeekInput / ConsumeInput). They never reference **PlayerInputHandler** by type.

### 3.4 Permissions and component control

- **ActionChecker** (in _Glue) is the **only** place that gates “can attack”, “can block”, “can dash”, etc.
- **ComponentsManager** (in Character) is the **only** place that enables/disables component scripts (used by StunManager for stun/death).

---

## 4. Design Patterns in This Layout

| Pattern    | Where it appears |
|-----------|-------------------|
| **Observer** | GameEvents in _Glue; all features subscribe/publish. |
| **Strategy** | IInputHandler (player vs AI), CameraMode (FreeLook, LockOn, Cinematic). |
| **Factory** | CharacterBootstrap + CharacterProfile ScriptableObjects in _Glue. |
| **FSM** | CombatStatesFSM, MovementStatesFSM in AI; optional MovementFSM in Movement. |
| **Blackboard** | BlackBoard in AI (shared data for AI states). |
| **Component** | Ability abstract class (in Character or _Glue); pluggable abilities (e.g. Senzuko charge, Shadow Step). |

---

## 5. Single-Source Rules (Unchanged)

| Rule | Meaning |
|------|--------|
| **CharacterBase** | Owns only health, posture, spirit. No combat/movement logic. |
| **StunManager** | Only source of IsStunned / IsDead. Everyone else reads from StunManager (via CharacterBase or events). |
| **GameEvents** | Only way to say “something happened” across packages. |
| **ActionChecker** | Only way to decide “can this character do X?”. |
| **IInputHandler** | Only way to get input; no direct reference to PlayerInputHandler in features. |
| **ComponentsManager** | Only place that enables/disables components (for stun/death). |

---

## 6. Summary

- **Features/** = six packages: Character, Combat, Movement, AI, VFX_Audio, UI. Each is self-contained.
- **_Glue/** = events, bridges, Bootstrap, input, camera, ActionChecker, shared types. All cross-package wiring lives here.
- **Communication:** events for “when” and “what happened”; bridges for “what data does this package need.”
- **Dependencies:** Character is the core; Combat and Movement depend on Character + _Glue; AI depends on Character, Combat, Movement (prefer interfaces/bridges), and _Glue; VFX_Audio and UI depend only on _Glue and events.

This is the architecture that will be implemented step by step according to `docs/REFACTOR_PLAN.md`.

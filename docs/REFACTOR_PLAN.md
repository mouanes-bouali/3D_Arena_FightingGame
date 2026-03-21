# Samurai Monkey — Refactor Plan

This plan moves the codebase toward the architecture in `.cursor/rules/samurai-monkey-architecture.mdc` **without breaking existing behaviour**. Each phase is incremental; we split, move, and introduce bridges rather than rewrite.

---

## Phase 1 — Quick wins (no structure change)

**Goal:** Clean up invariants and noise; no file moves yet.

| Task | What | Why |
|------|------|-----|
| 1.1 | Remove all `Debug.Log` (and trim `Debug.LogWarning`/`Debug.LogError` to real errors only) | Rule: cleaner code; no console spam. |
| 1.2 | Confirm **StunManager** is sole source of stun/death | CharacterBase already delegates to `stunManager`; ensure no other class caches or sets `isDead`/`isStunned`. |
| 1.3 | **CombatSystem defend flow:** Gate defend so we never start a new direction-read coroutine while one is active; use `isReadingDefend` + a small timer so we don’t spam coroutines | Rule: “timer gate must be respected”. |
| 1.4 | **Event unsubscribes:** Replace lambda subscriptions (e.g. in CombatSystem `Start()`, CharacterBase `Start()`) with named handlers and unsubscribe in `OnDestroy` | Prevents leaks and rule violation. |

**Deliverable:** Same behaviour, no Debug.Log, defend flow under control, clean event lifecycle.

---

## Phase 2 — Extract shared contracts and events (_Glue)

**Goal:** Centralise what packages will depend on; still under `Assets/Codes/`.

| Task | What | Why |
|------|------|-----|
| 2.1 | Create **Assets/Codes/_Glue/** (or **Assets/_Glue/**). Move or copy **CharacterEvents** into _Glue as the single event hub (rename to **GameEvents** in the rule if desired; otherwise keep name, just own it in _Glue). | Single place for “game events”; all packages reference _Glue for events. |
| 2.2 | Keep **IInputHandler**, **CameraMode**, **CharacterProfile**, **CharacterBase** (and interfaces like **IHealth**, **ICombatant**, **IMovable**) in a clear “core” area (e.g. **Codes/Character** + **Codes/Interfaces**). Ensure no feature references another feature’s concrete types except via interfaces/events. | Low coupling; Strategy/Factory stay clear. |

**Deliverable:** _Glue folder exists; events and core contracts live in one place; no new cross-feature concrete refs.

---

## Phase 3 — Split large classes (reduce size, keep behaviour)

**Goal:** Smaller, single-responsibility classes without changing runtime behaviour.

| Task | What | Why |
|------|------|-----|
| 3.1 | **CombatSystem:** Extract “attack direction + arrow UI” into a small helper or **DirectionReader** usage only; extract “hit resolution” (parry/block/damage) into a **HitResolver** or pure **CombatLogic** method called from CombatSystem. CombatSystem stays the controller that wires input → direction → CombatLogic and HurtBox. | Readable; testable logic. |
| 3.2 | **PlayerMovmentController:** Extract dash application (spirit + movement) into a **DashHandler** (Strategy or small class) used by the controller; keep rotation/camera in controller or a small **RotationHandler**. | Aligns with rule “DashHandler — dash logic with spirit consumption”. |
| 3.3 | **CharacterBase:** Keep only health/posture/spirit and event raising; ensure any “action gating” goes through **ActionChecker** only. If there’s still logic that belongs in StunManager or ComponentsManager, move it there. | Character package owns only core stats; StunManager and ComponentsManager own their responsibilities. |

**Deliverable:** CombatSystem, PlayerMovmentController, CharacterBase are thinner and delegate to focused classes.

---

## Phase 4 — Introduce Features folder and packages

**Goal:** Mirror the rule’s package layout under **Assets/Features/**; move code by feature, not by type.

| Task | What | Why |
|------|------|-----|
| 4.1 | Create **Assets/Features/Character/** and move CharacterBase, CharacterProfile, StunManager, ComponentsManager, AnimationController (and abstract base). Update namespaces if used. | Character package is the core others depend on. |
| 4.2 | Create **Assets/Features/Combat/** and move CombatSystem, CombatLogic, DefendHandler, DirectionReader, HurtBox. Fix references to Character (via interfaces/CharacterBase) and CharacterEvents (_Glue). | Combat depends only on Character + events. |
| 4.3 | Create **Assets/Features/Movement/** and move PlayerMovmentController, PlayerMovementLogic, Dash (from glitch.cs), and any movement-related helpers (e.g. DashHandler if created in Phase 3). Camera modes stay in a shared or Camera package. | Movement depends on Character + events. |
| 4.4 | Create **Assets/Features/AI/** and move AiBrain, BlackBoard, States, CombatStatesFSM, MovementStatesFSM, all state classes, AICombatDecider, AIInputHandler. They keep using IInputHandler, CombatSystem (or interface), and Character stats via CharacterBase/events. | AI package depends on Combat, Movement, Character via interfaces/events. |
| 4.5 | Create **Assets/Features/VFX_Audio/** and move CharacterVFX, SanzukoVFX, VFXBank, SoundBank, FightingMap, BlossomForestMap, map/arena sound classes. All reaction via CharacterEvents only. | VFX_Audio depends only on events. |
| 4.6 | Create **Assets/Features/UI/** and move CharacterHUD, HUDRenderer, HUDManager. Subscriptions only to CharacterBase/CharacterEvents. | UI depends only on events. |
| 4.7 | Keep **_Glue/** under Assets (e.g. **Assets/_Glue/** or **Assets/Features/_Glue/**) with CharacterEvents (or GameEvents) and any tiny bridges (e.g. CharacterCombatBridge if we inject stats into Combat). | Single place for events and bridges. |

**Deliverable:** Layout matches the rule; each package is self-contained; communication only via CharacterEvents and _Glue bridges.

---

## Phase 5 — Bridges and final decoupling

**Goal:** Any remaining “feature A needs data from feature B” goes through _Glue.

| Task | What | Why |
|------|------|-----|
| 5.1 | **CharacterCombatBridge:** If Combat needs CharacterBase stats (e.g. deflect window, damage), a bridge in _Glue can hold a reference to CharacterBase and expose only what Combat needs (or inject at init). CombatSystem talks to the bridge, not to CharacterBase directly if we want strict package boundaries. | Decouple Combat from Character type if desired. |
| 5.2 | **CharacterVFXBridge:** If VFX/Audio need CharacterProfile (e.g. clips, prefabs), a bridge in _Glue can pass profile data once; VFX_Audio stays event-driven for “when” and bridge for “what”. | Same idea for VFX_Audio. |
| 5.3 | **CharacterBootstrap:** Lives in _Glue or Character; it wires profile → Character, Combat, Movement, and optionally bridges. No feature knows about Bootstrap except _Glue/startup. | Factory stays in one place; no circular refs. |

**Deliverable:** No direct cross-package concrete dependencies; all wiring in _Glue and Bootstrap.

---

## Phase 6 — Component pattern (Ability) and polish

**Goal:** Extensibility without editing core classes.

| Task | What | Why |
|------|------|-----|
| 6.1 | Introduce **Ability** abstract class (e.g. in Character or _Glue): Init(CharacterBase), Tick(), optional OnAttack/OnDefend. Character or a small “AbilityRunner” calls abilities from CharacterBase. Senzuko’s spirit charging / Shadow Step / Demon Form can become Ability implementations. | Rule: “Component pattern → Ability abstract class”; extensible. |
| 6.2 | Optional: **MovementFSM** (Idle, Walk, Run, Jump, Fall, Dash) for player movement instead of ad-hoc flags, to mirror AI FSM and simplify state. | Consistency with design pattern; clearer state. |
| 6.3 | Final pass: remove dead code, ensure no Debug.Log, double-check event unsubscribes and StunManager as single source. | Matches “What Needs Cleaning” and code quality goals. |

**Deliverable:** Abilities are pluggable; movement optionally FSM-based; codebase aligned with rule and patterns.

---

## Order of execution (summary)

1. **Phase 1** — Cleanup (logs, defend gate, event unsubscribes).  
2. **Phase 2** — _Glue + central events and contracts.  
3. **Phase 3** — Split CombatSystem, PlayerMovmentController, CharacterBase.  
4. **Phase 4** — Create Features/* and move files by package.  
5. **Phase 5** — Add bridges in _Glue.  
6. **Phase 6** — Ability pattern + MovementFSM (optional) + polish.

**Constraints (do not break):**

- Do NOT rename [SerializeField] fields, Animation Event method names, or CharacterProfile field names.  
- Keep IInputHandler for all input; do not reference PlayerInputHandler by type in features.  
- ActionChecker remains the only permission system; ComponentsManager the only place that enables/disables components.

---

## Current state (brief)

- **Codes/** has Character, Player (MonoBehaviours, Input, Logic), EnemieAI, Camera, HUD, VFX, events, Interfaces, Sounds.  
- CharacterBase already uses StunManager as single source for IsStunned/IsDead.  
- Many Debug.Log calls; some lambda event subscriptions; CombatSystem is large and has defend coroutine flow.  
- No _Glue folder yet; no Features package layout yet.

This plan is the “what we will do” to get from current state to the architecture in the rule, step by step.

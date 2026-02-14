# Sanzukoo Game Architecture

## Overview
This document explains the new structured architecture for the Sanzukoo game project.

## Architecture Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                         GameObject                          │
│                    (Player in Scene)                        │
└─────────────────────────────────────────────────────────────┘
                              │
                              │ Attached Components:
                              ▼
        ┌─────────────────────────────────────────────┐
        │        PlayerController (MonoBehaviour)     │
        │  ► The ONLY script you attach to player ◄   │
        │  • Orchestrates all systems                 │
        │  • Handles input routing                    │
        │  • Manages animations                       │
        │  • Controls character controller            │
        └─────────────────────────────────────────────┘
                              │
                    ┌─────────┴─────────┐
                    │                   │
                    ▼                   ▼
        ┌───────────────────┐   ┌─────────────────┐
        │ SanzukoCharacter  │   │ PlayerInput     │
        │   (Entity)        │   │    Handler      │
        │                   │   │                 │
        │ • Character data  │   │ • Input events  │
        │ • Implements IFs  │   │ • Input data    │
        └───────────────────┘   └─────────────────┘
                    │
        ┌───────────┴───────────┐
        │                       │
        ▼                       ▼
┌──────────────────┐    ┌──────────────────┐
│ PlayerMovement   │    │ PlayerCombat     │
│     Logic        │    │     Logic        │
│                  │    │  (To implement)  │
│ • Pure logic     │    │                  │
│ • No Unity refs  │    │ • Pure logic     │
│ • Testable       │    │ • No Unity refs  │
└──────────────────┘    └──────────────────┘
```

## Core Concepts

### 1. Entity System (Abstract Base)
**File:** `Assets/Codes/Core/Entity.cs`

```csharp
public abstract class Entity : MonoBehaviour
```

**Purpose:**
- Base class for ALL game entities (player, enemies, NPCs, bosses)
- Provides shared functionality: health, damage, death
- Forces implementation of Update/FixedUpdate loops

**Why Abstract?**
- You never instantiate an "Entity" directly
- Forces each character to implement their own behavior
- Ensures consistency across all game characters

### 2. Character Implementation (Sanzuko)
**File:** `Assets/Codes/Player/SanzukoCharacter.cs`

```csharp
public class SanzukoCharacter : Entity, IMovable, ICombatant, Ihealth
```

**Purpose:**
- Represents the main character "Sanzuko"
- Inherits health/damage/death from Entity
- Implements game interfaces (movement, combat, health)
- Contains logic components (movement, combat)

**Key Features:**
- Holds references to logic classes
- Implements interface methods
- Acts as data container and interface bridge

### 3. Single Controller Pattern
**File:** `Assets/Codes/Player/PlayerController.cs`

```csharp
public class PlayerController : MonoBehaviour
```

**Purpose:**
- **The ONLY MonoBehaviour you attach to your player GameObject**
- Orchestrates all player systems
- Routes input to appropriate logic
- Manages Unity-specific concerns (CharacterController, Animator)

**Benefits:**
- Single point of control
- Easy to enable/disable player
- Clean inspector (no clutter)
- All systems accessible from one place

### 4. Stats System (ScriptableObject)
**File:** `Assets/Codes/Player/SanzukoStats.cs`

```csharp
[CreateAssetMenu]
public class SanzukoStats : ScriptableObject
```

**Purpose:**
- Centralized character statistics
- Easy to tweak in Inspector
- Can create multiple stat variants (Easy Mode, Hard Mode, etc.)
- Reusable across different instances

**How to Use:**
1. Right-click in Project → Create → Sanzukoo → Character Stats → Sanzuko
2. Assign the created asset to SanzukoCharacter's `stats` field
3. Tweak values in Inspector

## Interfaces

### IMovable
- Contract for anything that can move
- Used by: Player, Enemies, NPCs

### ICombatant
- Contract for anything that can fight
- Used by: Player, Enemies

### Ihealth
- Contract for anything with health
- Used by: Player, Enemies, Destructible objects

## How to Set Up Your Player

1. **Create Player GameObject** in scene
2. **Attach these components:**
   - `PlayerController` ← The main one
   - `SanzukoCharacter` ← Auto-required
   - `CharacterController` ← Auto-required
   - `PlayerInputHandler` ← Auto-required
   - `Animator`

3. **Configure Inspector:**
   - Create a SanzukoStats asset
   - Assign it to SanzukoCharacter
   - Assign CameraSystem to PlayerController
   - Assign Dash visuals if you have them

4. **Done!** Everything works through PlayerController

## Benefits of This Architecture

### 🎯 Separation of Concerns
- **Logic** (PlayerMovementLogic) = Pure C#, testable
- **Data** (SanzukoCharacter) = Character state and properties
- **Control** (PlayerController) = Unity orchestration
- **Input** (PlayerInputHandler) = Input events

### 🔧 Easy to Extend
Want to add a new enemy?
```csharp
public class GoblinEnemy : Entity, ICombatant, IMovable, Ihealth
{
    // Implement interfaces
    // Add AI logic
}
```

Want to add a new ability?
- Create `PlayerAbilityLogic.cs` (pure logic)
- Reference it in `SanzukoCharacter`
- Route input in `PlayerController`

### 🧪 Testable
- Logic classes have no Unity dependencies
- Can unit test movement calculations
- Can test combat logic independently

### 📦 Maintainable
- Each file has ONE responsibility
- Easy to find what you need
- Changes don't cascade everywhere
- Clear inheritance hierarchy

### 🔄 Reusable
- Entity base can be used for ALL characters
- Interfaces ensure compatibility
- Stats can be shared/cloned

## File Structure

```
Assets/
└── Codes/
    ├── Core/
    │   └── Entity.cs                    # Abstract base
    │
    ├── Player/
    │   ├── PlayerController.cs          # MAIN CONTROLLER
    │   ├── SanzukoCharacter.cs          # Character implementation
    │   ├── SanzukoStats.cs              # Stats ScriptableObject
    │   │
    │   ├── Logic/
    │   │   ├── PlayerMovementLogic.cs   # Pure movement logic
    │   │   └── PlayerCombatLogic.cs     # Pure combat logic
    │   │
    │   ├── Input/
    │   │   └── PlayerInputHandler.cs    # Input handling
    │   │
    │   └── MonoBehaviours/
    │       └── [Old files - can be removed]
    │
    └── Interfaces/
        ├── IMovable.cs
        ├── ICombatant.cs
        └── Ihealth.cs
```

## Migration from Old Code

### Old Way (Multiple Scripts):
```
Player GameObject:
├── PlayerMovementMono
├── PlayerAttack
├── PlayerInputHandler
├── PlayerHealth
└── ... more scripts
```

### New Way (Single Script):
```
Player GameObject:
├── PlayerController       ← ONLY THIS ONE
├── SanzukoCharacter       ← Auto-added
├── CharacterController    ← Auto-added
└── PlayerInputHandler     ← Auto-added
```

## Next Steps

### To Complete the Migration:

1. ✅ Movement system (Done)
2. ⏳ Combat system
   - Create `PlayerCombatLogic.cs`
   - Implement attack chains
   - Add to SanzukoCharacter
   - Route input in PlayerController

3. ⏳ Health/Damage system
   - Already implemented in Entity base
   - Add UI health bar
   - Add damage effects

4. ⏳ Enemy system
   - Create enemy classes extending Entity
   - Implement AI logic
   - Use same interfaces

5. ⏳ Boss system
   - Create boss classes extending Entity
   - Add phase systems
   - Special abilities

## Best Practices

### DO:
✅ Keep logic classes pure C# (no MonoBehaviour)
✅ Use interfaces for shared behavior
✅ Make stats configurable via ScriptableObjects
✅ Use PlayerController for ALL Unity interactions
✅ Extend Entity for new characters

### DON'T:
❌ Attach multiple behavior scripts to player
❌ Put Unity-specific code in logic classes
❌ Hardcode stats in code
❌ Bypass the controller to access systems directly
❌ Create MonoBehaviours for pure logic

## Questions?

- **"Where do I add new player abilities?"**
  → Create new logic class, add to SanzukoCharacter, route in PlayerController

- **"How do I make an enemy?"**
  → `class Enemy : Entity, IMovable, ICombatant, Ihealth`

- **"Can I have multiple characters?"**
  → Yes! Create `WarriorCharacter`, `MageCharacter`, etc., all extending Entity

- **"Where do animations go?"**
  → PlayerController handles all animation calls

- **"How do I test movement?"**
  → Directly test PlayerMovementLogic in unit tests (no Unity needed!)

## Example: Adding a New Enemy

```csharp
public class GoblinEnemy : Entity, ICombatant, IMovable, Ihealth
{
    [SerializeField] private GoblinStats stats;
    
    private EnemyMovementLogic movementLogic;
    private EnemyAI aiLogic;
    
    protected override void Awake()
    {
        base.Awake();
        movementLogic = new EnemyMovementLogic();
        aiLogic = new GoblinAI();
    }
    
    protected override void HandleUpdate()
    {
        aiLogic.Update();
        // AI decides what to do, then uses interfaces
    }
    
    // Implement IMovable, ICombatant, Ihealth...
}
```

That's it! Same pattern, different character. 🎮

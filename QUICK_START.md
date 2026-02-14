# 🚀 Quick Start Guide - New Architecture

## What You Need to Know

Your game now has a **professional architecture** with:
- ✅ Single controller (PlayerController)
- ✅ Entity inheritance system
- ✅ Separated logic/data/control
- ✅ Easy to extend for enemies/bosses

## Visual Architecture

```mermaid
graph TD
    A[Player GameObject] --> B[PlayerController<br/>The ONE Script]
    B --> C[SanzukoCharacter<br/>Entity]
    B --> D[PlayerInputHandler]
    C --> E[PlayerMovementLogic<br/>Pure C# Logic]
    C --> F[PlayerCombatLogic<br/>Pure C# Logic]
    C --> G[SanzukoStats<br/>ScriptableObject]
    
    style B fill:#4CAF50,color:#fff
    style C fill:#2196F3,color:#fff
    style E fill:#FF9800,color:#fff
    style F fill:#FF9800,color:#fff
    style G fill:#9C27B0,color:#fff
```

## Setup in 3 Steps

### Step 1: Attach Controller
```
Select Player GameObject
→ Add Component
→ Search "PlayerController"
→ Add it
```

### Step 2: Create Stats
```
Project Window (Right-click)
→ Create
→ Sanzukoo
→ Character Stats
→ Sanzuko
→ Name it "SanzukoStats"
```

### Step 3: Assign Stats
```
Select Player GameObject
→ Find "Sanzuko Character" component
→ Drag SanzukoStats to "Stats" field
→ Assign Camera System reference
→ Done!
```

## Key Concepts

### Entity (Base Class)
```csharp
public abstract class Entity : MonoBehaviour
{
    // Health, damage, death
    // All characters inherit this
}
```

### SanzukoCharacter (Your Player)
```csharp
public class SanzukoCharacter : Entity, IMovable, ICombatant
{
    // Implements interfaces
    // Contains logic components
}
```

### PlayerController (Orchestrator)
```csharp
public class PlayerController : MonoBehaviour
{
    // Routes input → logic
    // Manages animations
    // Controls physics
}
```

## Benefits

| Old Way | New Way |
|---------|---------|
| 5+ scripts on player | 1 script (PlayerController) |
| Logic mixed everywhere | Clean separation |
| Hard to test | Testable pure logic |
| Copy-paste for enemies | Inherit from Entity |
| Messy inspector | Clean inspector |

## Next: Add an Enemy

```csharp
public class GoblinEnemy : Entity, IMovable, ICombatant
{
    [SerializeField] private GoblinStats stats;
    private EnemyAI ai;
    
    protected override void HandleUpdate()
    {
        ai.Think();
        ai.Act();
    }
    
    // Implement interfaces...
}
```

**Same pattern, different character!** 🎮

## Full Documentation

- **Architecture Details:** `Assets/Codes/ARCHITECTURE.md`
- **Implementation Guide:** `IMPLEMENTATION_SUMMARY.md`

## Common Tasks

### Access Player Health
```csharp
PlayerController player = GetComponent<PlayerController>();
int health = player.GetCharacter().CurrentHealth;
```

### Damage Player
```csharp
player.GetCharacter().TakeDamage(10);
```

### Disable Player Control
```csharp
player.DisableController();
```

### Add New Ability
1. Create logic class (`MyAbilityLogic.cs`)
2. Add to `SanzukoCharacter`
3. Route input in `PlayerController`

---

**Ready to build! 🚀**

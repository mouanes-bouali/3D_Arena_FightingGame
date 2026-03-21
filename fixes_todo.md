# AI Attack System Fixes - Todo List

## Overview
Applying all fixes to resolve AI attack system issues where AttackingC.Exit() was clearing AttackPressed before CombatSystem.Update() could read it.

## Fixes Applied ✅

### [x] FIX 1 - CombatStates.cs AttackingC ✅
- Replaced entire AttackingC class with clean version
- Removed AttackPressed clearing from Exit()
- Added timeout safety net (2f)

### [x] FIX 2 - AIBrain.cs Update() ✅
- Replaced entire Update() method
- Moved ClearOneFrameInputs to end of Update()
- Ensured input cleared after both systems tick

### [ ] FIX 3 - Script Execution Order ⚠️
- **NOTE**: This requires manual Unity Editor configuration:
  - Edit → Project Settings → Script Execution Order
  - Add AIInputHandler → set to -10
  - Add AiBrain → set to -20  
  - Add CombatSystem → set to 0 (default)

### [x] FIX 4 - CombatStates.cs EngagingC ✅
- Replaced entire EngagingC class with clean version
- Fixed decision timer logic with mode-based ranges
- Improved state transitions (posture break punishment, charge logic)

### [x] FIX 5 - BlackBoard.cs ✅
- Removed thoughtAboutAttacking field
- Removed all references to it

### [x] FIX 6 - BlackBoard.cs Attack Range ✅
- Changed playerInAttackRange threshold from 5f to 3f

### [x] FIX 7 - CombatSystem.cs Parry Window ✅
- PARRY_PRESS_WINDOW was already correctly set to 0.25f

### [x] FIX 8 - CombatSystem.cs Attack Logic ✅
- isAttacking = true is correctly placed before AI/player branch check

### [x] FIX 10 - CombatSystem.cs Defend Arrow ✅
- Replaced AI defend rendering path with direction change check
- Added proper formatting and structure

### [x] FIX 11 - AiBrain.cs UpdateMode() ✅
- mySpiritLow was already not used as mode trigger (only hpRatio and posture broken)
- Mode switching logic is correct

## Implementation Notes
- Do NOT rename any [SerializeField] fields
- Do NOT rename AE_ animation event methods
- Do NOT modify CharacterBase health/posture/spirit methods
- Report any null reference risks found
# Emberfall Implementation Plan (Scaffold → Playable Loop)

## Goal
Deliver a vertical-slice MVP loop: **Hub → Dungeon Run (10–12 rooms) → Boss (Ashfang) → Victory/Death → Return to Hub**.

## Build Order (Step-by-Step)

### Phase 0 — Project Skeleton + Standards
1. Create Unity project folders, base scenes, and script namespaces.
2. Add `GameFlowManager`, `DungeonRunManager`, `RoomController` stubs.
3. Add core data/system stubs (`Health`, `CombatController`, `LootGenerator`, `InventoryManager`, `XPManager`).
4. Define coding conventions:
   - Namespace: `Emberfall.Core`
   - One MonoBehaviour per file
   - Public API minimal, serialized fields for tuning

**Exit criteria:** Project compiles with all core stubs in place.

### Phase 1 — Player Combat Foundation
1. Implement `PlayerController` movement and facing.
2. Implement `CombatController` 3-hit combo timing and damage windows.
3. Add dash with temporary invulnerability hooks.
4. Integrate `Health` damage/death events.

**Exit criteria:** Player can move, attack, dash, and kill a test dummy.

### Phase 2 — Enemy AI + Room Completion
1. Implement `EnemyAIBase` state loop (Idle/Chase/Attack/Recover/Dead).
2. Implement enemy variants:
   - `EnemyGrunt`: melee chase + swing
   - `EnemyArcher`: standoff + projectile cadence
   - `EnemyBrute`: slow wind-up heavy hit
3. Implement `RoomController` wave spawning and alive-enemy tracking.
4. Door unlock trigger on room clear.

**Exit criteria:** Clearing a room reliably unlocks progression.

### Phase 3 — Run Generation + Progression
1. Implement `DungeonRunManager` room sequence generation (10–12 rooms).
2. Add branching/special room tags (combat, chest, shrine, boss).
3. Implement `LootGenerator` drops and rarity/affix rolls.
4. Implement `InventoryManager` add/equip/remove and stat hooks.
5. Implement `XPManager` XP gain, level thresholds, level-up options.

**Exit criteria:** A full non-boss run grows player power through loot + XP.

### Phase 4 — Boss and End States
1. Implement `BossAshfangController` phases + core mechanics (slam/charge/adds).
2. Integrate boss room into run flow.
3. Implement `GameFlowManager` transitions for victory/death and return to hub.

**Exit criteria:** Full loop playable from hub start to run end and back.

### Phase 5 — UX, Balance, and Stability
1. Hook basic HUD (health, XP, cooldowns, room progress).
2. Add hit feedback, floating numbers, and placeholder SFX/VFX.
3. Tune numbers for time-to-kill, incoming damage, and pacing.
4. Run QA checklist and fix blockers/perf issues.

**Exit criteria:** Stable MVP loop matching GDD done criteria.

---

## Suggested Order of Engineering Tickets
1. Skeleton compile pass (done in this scaffold pass)
2. Player movement + health + melee hit confirm
3. Enemy base + one enemy (Grunt)
4. Room clear loop
5. Dungeon sequence + room transitions
6. Loot + inventory stat effect
7. XP + level-up picks
8. Archer + Brute behaviors
9. Boss Ashfang phase 1
10. Victory/death flow + return to hub
11. Balance and polish pass

## Integration Notes
- Keep systems event-driven where possible (`Health.OnDied`, room clear callbacks).
- Defer heavy data architecture until combat feel is validated.
- Keep all MVP values serialized for rapid tuning in Inspector.

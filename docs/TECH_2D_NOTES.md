# TECH_2D_NOTES

## Scope
This note tracks the active 2D combat conversion architecture in `EmberfallUnity/Assets/Scripts` and current stability gaps.

## Current 2D Combat Architecture

### Player + Hit Detection
- `PlayerController2D.cs`
  - Reads `Horizontal` / `Vertical` input.
  - Drives `Rigidbody2D.linearVelocity` in `FixedUpdate`.
  - Triggers primary attack via `CombatController2D.TryAttack()` on `Fire1`.
- `CombatController2D.cs`
  - Cooldown-gated combo chain (`maxComboSteps`, `comboResetSeconds`).
  - Melee detection uses `Physics2D.OverlapCircleAll` from a directional swing center.
  - Deduplicates multi-collider targets per swing (HashSet) before applying damage.

### Damage + Death
- `Health2D.cs`
  - Wraps existing `Health` system for 2D callers.
  - Converts 2D hit direction into `DamageInfo` and delegates to `Health.ApplyDamage`.
  - Exposes `OnDied`/`OnHealthChanged` passthrough events.

### Enemy Base + Room Flow
- `EnemyAIBase2D.cs`
  - Target acquisition by Player tag fallback.
  - Distance gates: idle out of range, chase in detection range, attack in attack range.
  - Uses desired velocity in `Update`, applies movement in `FixedUpdate` for smoother/stabler physics behavior.
  - Includes attack lock support for telegraphed attacks (`SetAttackLock`).
- `RoomController2D.cs`
  - Spawns wave roots and counts `EnemyAIBase2D` children.
  - Assigns player target to each spawned enemy.
  - Progresses wave/room on enemy death callbacks.

## 2D Enemy Variants

### Implemented
- `EnemyGrunt2D.cs`
  - Contact/melee damage at close range.
  - Added defensive distance recheck before applying damage.

- `EnemyBrute2D.cs` (new)
  - Heavy telegraphed melee variant.
  - Windup with scale/color telegraph, then short-radius slam using Physics2D overlap.
  - Uses attack lock during windup so chase/attack logic does not jitter.
  - Deduplicates multi-collider hits per slam.

### Not Yet Implemented
- Dedicated 2D ranged archetype (archer projectile behavior).
- Boss-grade 2D attack patterns.

## Remaining Gaps / Risks
1. **Layer discipline**: both player and enemy attacks rely on configured `targetLayers`; incorrect layer masks can produce friendly-fire or no-hit cases.
2. **Obstacle-aware chase**: current base chase is direct velocity pursuit (no pathfinding / obstacle avoidance).
3. **Telegraph visuals**: brute telegraph currently uses transform scale + SpriteRenderer color only.
4. **Authoring consistency**: some project docs still reference older `unity/Scripts` paths; 2D runtime lives in `Assets/Scripts`.
5. **No automated tests yet**: verification remains Unity play-mode/manual checks.

## Recommended Next 2D Steps
1. Add `EnemyArcher2D` with projectile prefab + travel lifetime + hit layer filtering.
2. Add minimal `ContactFilter2D`/NonAlloc path for high-density fights.
3. Introduce optional separation steering to reduce enemy stacking near player.
4. Build a dedicated 2D playtest scene/prefab set and lock test layers by convention.

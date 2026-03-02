# POLISH NOTES — Pass 1 (2026-02-27)

## Scope
This pass focused on *feel polish without over-scope* for the current playable prototype scene.

## Camera
Implemented `SmoothFollowCamera` with:
- Damped follow (`followDamping = 8`)
- Deadzone-lite (`deadzone = 0.35, 0.35`) to reduce micro-jitter
- Optional X/Z clamp support (off by default in generated playtest)
- Optional shake impulse channel (`AddShakeImpulse`)

### Why
- Damping + deadzone improves motion readability and lowers visual noise.
- Shake is lightweight and decays fast to avoid motion sickness / overemphasis.

## Combat Feel
Updated `CombatController` tuning:
- `attackCooldown = 0.20` (from 0.25)
- `comboResetSeconds = 0.75` (from 0.90)
- `attackRange = 1.75` (from 1.6)
- Combo scaling kept light via `comboDamageBonus = 2`
- Added contextual damage payload (`DamageInfo`) with hit direction + knockback force
- Added optional camera shake impulse on landed hit (`cameraShakeOnHit = 0.08`)

Added `EnemyHitFeedback`:
- Flash-on-hit (`flashDuration = 0.08`)
- Tiny knockback from incoming hit direction

### Why
- Faster cadence and shorter reset window make combo chaining feel more responsive.
- Small knockback + flash adds impact feedback without introducing heavy VFX dependencies.

## Enemy Readability
Updated `EnemyAIBase` to add pre-attack telegraph:
- Windup delay (`attackWindupSeconds = 0.22`)
- Brief scale-up pulse (`telegraphScaleMultiplier = 1.1`)
- Color shift to warn of imminent hit (`telegraphColor` red tint)

### Why
- Telegraph gives fair reaction affordance while keeping enemy logic simple.

## HUD
Added runtime `PlaytestHUD`:
- HP text + HP bar
- Current wave text
- Run state text (`Hub/InRun/Victory/Death`)
- Attack cooldown text (`Ready` or seconds remaining)

HUD auto-wires references at runtime (player health, room controller, flow manager, combat).

## Flow State Clarity
Updated `GameFlowManager`:
- Added `OnStateChanged` event for clean HUD updates
- Explicit state emission from `SetState(...)`

Updated `RoomController`:
- Added `OnWaveChanged` event
- Exposed `ActiveWaveNumber` and `TotalWaveCount`

## Scene Builder Integration
Updated playtest scene generator to include:
- Smooth follow camera + player target assignment
- Combat controller → camera shake hook wiring
- Enemy hit feedback on generated enemies/boss
- Runtime HUD root (`PlaytestHUD`)

Menu path unchanged:
- `Emberfall/Playtest/Create Minimal Playtest Scene`

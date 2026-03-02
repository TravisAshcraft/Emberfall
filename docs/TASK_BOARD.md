# Emberfall Task Board (Live)

## Status Key
- TODO
- IN_PROGRESS
- DONE
- BLOCKED

---

## Priority Pivot â€” 2D Playable Slice
- [x] DONE Add 2D player controller (`PlayerController2D`) using `Rigidbody2D`
- [x] DONE Add 2D combat controller (`CombatController2D`) using `Physics2D.OverlapCircleAll`
- [x] DONE Add health reuse adapter (`Health2D`) on top of existing `Health`
- [x] DONE Add 2D enemy base + grunt (`EnemyAIBase2D`, `EnemyGrunt2D`)
- [x] DONE Add 2D wave/room control (`RoomController2D`)
- [x] DONE Add 2D run state manager (`GameFlowManager2D`) with victory/death states
- [x] DONE Add orthographic follow camera (`TopDownCamera2D`)
- [x] DONE Add 2D playtest scene menu command (`Emberfall/Playtest/Create 2D Playtest Scene`)
- [x] DONE Add OnGUI 2D HUD for HP/wave/state/cooldown (`PlaytestHUD2D`)
- [ ] TODO Replace temporary generated visuals with production sprites/animations
- [ ] TODO Add authored enemy variants in 2D (archer/brute/boss behavior parity)

## Milestone 1 â€” Combat Foundation
- [x] DONE Player controller (top-down movement)
- [x] DONE Camera follow + bounds (smooth follow + deadzone-lite + optional clamp in playtest builder)
- [x] DONE Basic attack 3-hit combo
- [ ] IN_PROGRESS Dash with i-frames
- [ ] TODO Cleave skill + cooldown
- [x] DONE Health/damage/death pipeline
- [ ] TODO Floating damage numbers
- [x] DONE Lightweight hit feedback placeholders (enemy flash + tiny knockback + optional camera shake hook)

## Milestone 2 â€” Enemy & Room Slice
- [x] DONE Enemy AI state machine base
- [x] DONE Grunt behavior
- [ ] IN_PROGRESS Archer behavior
- [ ] IN_PROGRESS Brute behavior
- [x] DONE Spawn waves per room
- [x] DONE Room clear detection + door unlock
- [ ] TODO Mini-map prototype

## Milestone 3 â€” Run Generator + Progression
- [ ] IN_PROGRESS Dungeon sequence generator (10-12 rooms)
- [ ] TODO Chest + shrine interactions
- [ ] IN_PROGRESS Loot item data model
- [ ] TODO Affix roll system
- [ ] IN_PROGRESS Inventory + equip
- [ ] IN_PROGRESS XP + level up options
- [x] DONE Hub scene + run launch

## Milestone 4 â€” Boss Loop Completion
- [ ] IN_PROGRESS Boss arena + Ashfang controller
- [ ] TODO Boss mechanics (slam/charge/adds)
- [ ] TODO Victory screen + rewards
- [ ] TODO Death screen + return to hub
- [ ] TODO Save/load profile (basic)
- [ ] TODO Balance pass + tuning pass

## Milestone 5 â€” UI/UX Pass 1 (MVP)
- [x] DONE UI pass-1 documentation (`docs/UI_SPEC.md`, `docs/UI_FLOW.md`, `docs/UI_TASKS.md`)
- [x] DONE HUD runtime shell (HP text/bar, wave, run state, attack cooldown text)
- [ ] TODO Skill cooldown indicators + potion charge UI binding
- [ ] TODO Inventory panel + equip interactions
- [ ] TODO Item tooltip + side-by-side compare deltas
- [ ] TODO Minimap room-state rendering (discovered/cleared/current)
- [ ] TODO Pause/settings/confirm-return modal flow
- [ ] TODO Death screen implementation + summary binding
- [ ] TODO Victory screen implementation + rewards binding
- [ ] TODO UI state manager (panel stack + input ownership)
- [ ] TODO Resolution/UI scale validation (1080p/1440p/21:9)

## Milestone 6 â€” Playtest Readiness
- [x] DONE Editor menu automation to generate a minimal playable test scene
- [x] DONE Runtime auto-wiring for wave templates (no manual drag-drop for wave list)
- [x] DONE Playtest setup guide (`docs/PLAYTEST_SETUP.md`)
- [x] DONE First-pass QA checklist (`docs/TEST_CHECKLIST.md`)
- [x] DONE 2D playtest scene generation (`Playtest_2D_Auto.unity` via menu command)
- [ ] TODO Add archer/brute/boss real attack behaviors (currently placeholder for non-grunt variants)

## Role Assignments
- ForgeCore: gameplay code, systems, AI
- Gridline: UX flows, HUD, inventory UX
- SignalForge: store copy/devlogs/community beats
- Jarvis/Tc: integration, QA, planning, acceptance

## Notes
- 2026-02-27 scaffold pass created compile-safe script stubs and architecture docs.
- 2026-02-27 combat-slice pass filled minimal playable logic for player movement, combo melee, health/death, enemy AI chase/attack, grunt damage, wave spawning/clear events, and game-flow run state transitions.
- 2026-02-27 UI/UX pass-1 planning docs added (`UI_SPEC.md`, `UI_FLOW.md`, `UI_TASKS.md`) and Milestone 5 UI implementation backlog expanded.
- 2026-02-27 playtest-readiness pass added editor scene builder automation, runtime wave auto-wiring, and operator docs (`PLAYTEST_SETUP.md`, `TEST_CHECKLIST.md`).
- 2026-02-27 polish pass added smooth follow camera, attack telegraph, enemy hit feedback, runtime HUD shell, and playtest scene auto-wiring for those systems.
- 2026-02-27 ForgeCore 2D combat stability pass: improved Physics2D melee reliability (deduped overlap hits), stabilized 2D enemy movement via FixedUpdate velocity application, and added `EnemyBrute2D` telegraphed heavy melee behavior.
- 2026-02-27 late-night pivot pass added a dedicated 2D top-down runtime lane and one-click 2D playtest scene builder for immediate gameplay iteration.


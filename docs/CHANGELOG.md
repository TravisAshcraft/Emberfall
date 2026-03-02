# Changelog

All notable changes to Emberfall are tracked here.

## [Unreleased]

### Added
- Playtest scene generator menu flow (`Emberfall/Playtest/Create Minimal Playtest Scene`) that auto-creates a minimal playable combat scene.
- Runtime HUD shell (`PlaytestHUD`) for HP, wave, run state, and attack cooldown.
- Smooth follow camera (`SmoothFollowCamera`) with damping/deadzone and optional shake.
- Enemy hit feedback (`EnemyHitFeedback`) and lightweight attack telegraph readability in base AI.
- Player-facing playtest docs: `PLAYTEST_SETUP.md`, `TEST_CHECKLIST.md`, `POLISH_NOTES.md`, and `PLAYTEST_FEEDBACK_FORM.md`.

### Changed
- Combat feel tuning: faster attack cadence/combo reset and slightly larger hit range.
- Damage pipeline upgraded with contextual `DamageInfo` (direction/knockback/source) while preserving compatibility.
- Room/game flow now emits cleaner events for UI (`OnWaveChanged`, `OnStateChanged`).
- Playtest scene builder now auto-wires camera follow/shake hooks, enemy feedback, and HUD root.

### Known Gaps
- Archer/brute/boss attack kits are still placeholder-level compared with grunt loop.
- Unity operator must still regenerate scene from menu and manually press Play.

---

## 2026-02-27 (Initial implementation summary)

### Foundation + Slice
- Project scaffold, gameplay architecture docs, and compile-safe core script set created.
- Minimal playable loop implemented: player movement, combo melee, enemy chase/attack, health/death, room wave clear, and run state transitions.

### UI/UX + Readiness
- Pass-1 UI spec/flow/tasks documented and MVP backlog established.
- Playtest automation/docs added to reduce manual setup and speed validation.

### Feel Polish Pass 1
- Camera smoothing, hit feedback, telegraphing, and basic runtime HUD integrated for clearer combat readability.

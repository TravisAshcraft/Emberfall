# Progress Log

## 2026-02-27
- Approved GDD v0.1
- Created BlueStorage project root
- Added initial docs and task board
- Next step: scaffold Unity project + combat foundation
- Created `docs/IMPLEMENTATION_PLAN.md` with phase-by-phase build order from skeleton to full hub→run→boss→hub loop.
- Created `unity/ProjectScaffold.md` describing Unity folder layout, scene architecture, and runtime responsibility split.
- Created C# compilable stubs in `unity/Scripts/`:
  - `PlayerController.cs`
  - `CombatController.cs`
  - `Health.cs`
  - `EnemyAIBase.cs`
  - `EnemyGrunt.cs`
  - `EnemyArcher.cs`
  - `EnemyBrute.cs`
  - `RoomController.cs`
  - `DungeonRunManager.cs`
  - `LootGenerator.cs`
  - `InventoryManager.cs`
  - `XPManager.cs`
  - `BossAshfangController.cs`
  - `GameFlowManager.cs`
- Updated `docs/TASK_BOARD.md` statuses to `IN_PROGRESS` for scaffolded systems and added scaffold-pass notes.

### 2026-02-27 13:55 CST — Combat Slice Pass (direct implementation)
Implemented compile-safe, minimal playable combat loop for core scripts:

- `unity/Scripts/PlayerController.cs`
  - Added combat input bridge (`Fire1`) into `CombatController.TryAttack()`.
  - Added last move direction tracking and smooth facing update.
- `unity/Scripts/CombatController.cs`
  - Implemented cooldown-gated attack flow.
  - Implemented lightweight 3-step combo state with reset timer.
  - Implemented melee hit detection via `Physics.OverlapSphere` and `Health.ApplyDamage`.
  - Added gizmo radius visualization for tuning.
- `unity/Scripts/Health.cs`
  - Implemented centralized death handler with events.
  - Added optional destroy-on-death behavior.
  - Added `ResetHealthToFull()` for run reset.
- `unity/Scripts/EnemyAIBase.cs`
  - Implemented minimal FSM behavior: idle/chase/attack/dead transitions.
  - Added target acquisition fallback by Player tag.
  - Implemented chase movement and attack cooldown gating.
  - Implemented death handling (disable collider, notify room, disable AI).
- `unity/Scripts/EnemyGrunt.cs`
  - Implemented direct melee contact damage against target `Health`.
- `unity/Scripts/RoomController.cs`
  - Implemented encounter start/reset and wave instantiation.
  - Implemented enemy counting from spawned wave roots.
  - Implemented target assignment for spawned enemies.
  - Implemented room-cleared event emission for progression.
- `unity/Scripts/GameFlowManager.cs`
  - Wired manager references and event subscriptions.
  - Implemented run start/reset behavior and room encounter start.
  - Implemented room-clear progression into next room or victory.
  - Implemented player death -> run failure transition.

Docs updated for this pass:
- `docs/TASK_BOARD.md` (promoted relevant items to DONE)
- `docs/RUN_STATUS.md` (quick current snapshot)

Manual verification targets for Unity editor playtest:
1. Player moves with WASD/arrow input.
2. Fire1 triggers combo hits and damages nearby enemies.
3. Grunt chases and damages player in attack range.
4. Enemy death decrements room alive count.
5. Wave advances when alive count reaches zero.
6. Room clear emits event and advances run flow.
7. Player death sets game flow to `Death`.

### 2026-02-27 13:56 CST — UI/UX Pass 1 (documentation + planning)
Added MVP-aligned UI/UX design and implementation planning docs (no Unity editor required):

Files added:
- `docs/UI_SPEC.md`
  - Defines pass-1 UI behavior for HUD, inventory, tooltip compare, minimap, menus, and death/victory screens.
  - Includes UI state priority, interaction rules, and MVP scope guardrails.
- `docs/UI_FLOW.md`
  - Maps player UI flows from hub → run → combat → inventory → death/victory → hub.
  - Documents branch behavior (pause, inventory, modal priority, transition checklist).
- `docs/UI_TASKS.md`
  - Creates prioritized backlog (P0/P1/P2) with explicit acceptance criteria for implementation.

Files updated:
- `docs/TASK_BOARD.md`
  - Added **Milestone 5 — UI/UX Pass 1 (MVP)** with explicit UI implementation tasks and statuses.
  - Marked UI docs task as `DONE` and left runtime implementation items as `TODO`.
  - Added notes entry recording this UI planning pass.

Next implementation steps (recommended order):
1. Implement runtime HUD shell and data bindings (HP/potion/cooldowns/objective/XP).
2. Implement inventory panel + equip interactions, then tooltip compare.
3. Implement pause/settings + confirm-return flow.
4. Implement death and victory screens with summary/reward data binding.
5. Implement minimap room-state rendering.
6. Add UI state manager and run resolution/UI-scale validation pass.

### 2026-02-27 15:58 CST — Playtest Readiness Pass
Implemented project-side automation and docs to reduce manual Unity setup for first playable validation.

Code changes:
- Added editor automation:
  - `unity/Scripts/Editor/PlaytestSceneBuilderEditor.cs`
    - Menu: `Emberfall/Playtest/Create Minimal Playtest Scene`
    - Auto-creates a clean playable test scene (`Assets/Scenes/Playtest_Auto.unity`) with camera, light, ground, player, managers, spawn point, and two wave templates.
    - Auto-configures short run length (`minRooms/maxRooms = 2`) and game-flow auto-run start for quick pass/fail loops.
- Added runtime auto-wiring helper marker:
  - `unity/Scripts/PlaytestWaveTemplate.cs`
- Updated runtime wiring behavior:
  - `unity/Scripts/RoomController.cs`
    - In `Awake`, auto-populates `wavePrefabs` from child `PlaytestWaveTemplate` objects if list is empty.
    - Preserves existing manual list behavior when explicit wave refs are already assigned.
  - `unity/Scripts/GameFlowManager.cs`
    - Added serialized `autoStartRunOnPlay` option and guarded one-shot start behavior for generated playtest scene.

Docs added:
- `docs/PLAYTEST_SETUP.md`
- `docs/TEST_CHECKLIST.md`

Known limitations (not hidden):
- Archer, brute, and boss attack implementations are still placeholders; generated playtest focuses on movement/combat loop using grunt behavior + boss HP target.
- Unity operator still must click menu item to generate/rebuild scene and manually press Play.

### 2026-02-27 16:15 CST — Feel Polish Pass 1
Implemented vertical-slice feel upgrades while keeping code lightweight and compile-safe:

Code changes:
- Added `Assets/Scripts/SmoothFollowCamera.cs`
  - Damped follow, deadzone-lite behavior, optional world clamp, optional shake impulse.
- Added `Assets/Scripts/EnemyHitFeedback.cs`
  - Flash-on-hit + tiny knockback reaction from hit direction.
- Added `Assets/Scripts/PlaytestHUD.cs`
  - Runtime HUD shell with HP text/bar, wave text, game-flow state text, attack cooldown text.
- Updated `Assets/Scripts/Health.cs`
  - Added contextual damage payload (`DamageInfo`) and `OnDamaged` event while preserving `ApplyDamage(int)` compatibility.
- Updated `Assets/Scripts/CombatController.cs`
  - Tuned cadence/combo timing for responsiveness.
  - Added hit-context delivery, knockback force, and optional camera shake hook on landed hits.
- Updated `Assets/Scripts/EnemyAIBase.cs`
  - Added simple pre-attack telegraph/windup visual via scale/color pulse.
- Updated `Assets/Scripts/EnemyGrunt.cs`
  - Uses contextual damage payload and small contact knockback.
- Updated `Assets/Scripts/RoomController.cs`
  - Added wave progress APIs/events (`ActiveWaveNumber`, `TotalWaveCount`, `OnWaveChanged`) for HUD readability.
- Updated `Assets/Scripts/GameFlowManager.cs`
  - Added state-change event (`OnStateChanged`) for clean hub/run/death/victory HUD updates.
- Updated `Assets/Scripts/Editor/PlaytestSceneBuilderEditor.cs`
  - Scene generation now includes smooth-follow camera wiring, enemy feedback components, and runtime HUD root.

Docs changes:
- Updated `docs/TASK_BOARD.md`
- Updated `docs/RUN_STATUS.md`
- Added `docs/POLISH_NOTES.md` (tuning values + rationale)

### 2026-02-27 23:22 CST — SignalForge Playtest Comms Pass
Added concise player-facing feedback and change-tracking artifacts for upcoming 2D playtests.

Docs added:
- `docs/PLAYTEST_FEEDBACK_FORM.md`
  - 5-minute tester form with quick ratings, friction tags, and a copy/paste bug report template.
- `docs/CHANGELOG.md`
  - Initial changelog scaffold with `[Unreleased]` sections (`Added`, `Changed`, `Known Gaps`) plus an initial 2026-02-27 summary.

Docs updated:
- `docs/PROGRESS_LOG.md`
  - Logged this SignalForge pass and deliverables.

### 2026-02-27 23:22 CST — ForgeCore 2D Combat Stability Pass
Implemented compile-safe updates focused on Physics2D hit reliability, enemy movement/attack stability, and one additional 2D behavior variant.

Code files changed:
- `EmberfallUnity/Assets/Scripts/CombatController2D.cs`
  - Kept Physics2D overlap-based melee and added per-swing dedupe to avoid multi-collider double damage.
- `EmberfallUnity/Assets/Scripts/EnemyAIBase2D.cs`
  - Stabilized movement by writing desired velocity in `Update` and applying it in `FixedUpdate`.
  - Added attack lock helper (`SetAttackLock`) for telegraphed attacks.
  - Added default Rigidbody2D safety setup (`freezeRotation`, `gravityScale=0`).
- `EmberfallUnity/Assets/Scripts/EnemyGrunt2D.cs`
  - Added final distance recheck before applying hit damage.
- `EmberfallUnity/Assets/Scripts/EnemyBrute2D.cs` (new)
  - Added heavy telegraphed melee enemy variant (windup + slam radius damage via Physics2D).
  - Includes slam hit dedupe and attack-lock integration.

Docs files changed:
- `docs/TECH_2D_NOTES.md` (new architecture + gap analysis)
- `docs/TASK_BOARD.md` (status updates for brute and attack behavior backlog)
- `docs/PROGRESS_LOG.md` (this entry)

Manual test steps (Unity Play Mode):
1. Spawn player with `PlayerController2D` + `CombatController2D` + `Health2D` and one enemy with `Health2D`.
2. Ensure melee swings damage target once per attack even when enemy has multiple colliders.
3. Place `EnemyGrunt2D` with `Rigidbody2D`; verify chase is smooth and stops jittering near attack range.
4. Confirm grunt only damages when still in effective range.
5. Place `EnemyBrute2D` and verify: telegraph windup (scale/color), movement pause during windup, then slam damage in front radius.
6. Kill enemies and verify `RoomController2D.RegisterEnemyDeath()` still advances wave/room state.

### 2026-02-27 23:22 CST — Gridline 2D HUD Compatibility Pass
Implemented a compile-safe 2D-focused HUD adjustment while preserving existing playtest HUD behavior.

Code updated:
- `EmberfallUnity/Assets/Scripts/PlaytestHUD.cs`
  - Added dual-source wiring for both 3D and 2D runtime components:
    - `Health` / `Health2D`
    - `RoomController` / `RoomController2D`
    - `CombatController` / `CombatController2D`
  - Kept `OnGUI` rendering path for low-risk integration during active conversion.
  - Tuned readability for combat scans (larger text, stronger panel contrast, explicit READY state, HP bar color ramp).

Docs added:
- `docs/UI_2D_NOTES.md`
  - Captures HUD UX decisions for top-left placement, hierarchy, font sizing, contrast, and combat clarity rationale.

Docs updated:
- `docs/TASK_BOARD.md`
  - Marked 2D HUD compatibility/readability task as DONE under Milestone 5.


### 2026-02-27 23:21 CST — 2D Pivot Pass (playable top-down slice)
Implemented a focused 2D gameplay lane to resume active development with immediate playable iteration.

Code added/updated (Assets/Scripts):
- Added `PlayerController2D.cs` (Rigidbody2D top-down movement + Fire1 bridge)
- Added `CombatController2D.cs` (2D melee checks with `Physics2D.OverlapCircleAll` + cooldown/combo)
- Added `Health2D.cs` (adapter/reuse over existing `Health`)
- Added `EnemyAIBase2D.cs` (detect/chase/attack/death loop in 2D)
- Added `EnemyGrunt2D.cs` (contact melee damage)
- Added `RoomController2D.cs` (wave spawn, alive tracking, clear event)
- Added `GameFlowManager2D.cs` (InRun/Victory/Death state handling)
- Added `TopDownCamera2D.cs` (orthographic follow)
- Added `PlaytestHUD2D.cs` (OnGUI HP/wave/state/cooldown)
- Added `Editor/PlaytestSceneBuilder2DEditor.cs`
  - Menu item: `Emberfall/Playtest/Create 2D Playtest Scene`
  - Output scene: `Assets/Scenes/Playtest_2D_Auto.unity`

Playable loop covered by this pass:
1. Player moves in 2D plane.
2. Player attacks with melee cooldown/combo.
3. Enemies chase player and apply contact damage.
4. Enemy death decrements wave alive count.
5. Wave progression clears into run completion.
6. Player death changes flow state to Death.
7. All waves cleared changes flow state to Victory.

Manual Unity actions still required (explicit):
- Trigger the menu item to generate the scene.
- Open generated scene and press Play.
- Allow Unity import/recompile to finish after script changes.

Not claimed/left for follow-up:
- Production art/animation integration in 2D.
- 2D parity for advanced enemy variants and boss kits.
- Dedicated death/victory screen UI beyond HUD state readout.

## 2026-03-02 2D Dash Pass (Deadnode)
- Implemented dash in PlayerController2D (Space key, distance/duration/cooldown tunables).
- Added player i-frames during dash (iFrameDuration, default 0.2s).
- Wired damage ignore during i-frames in Health2D.ApplyDamage.
- Updated PlaytestHUD2D with Dash cooldown readout.
- Next: Unity playtest validation + tuning dash feel against enemy attack cadence.

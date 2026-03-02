# PLAYTEST_2D_SETUP

## Goal
Get a playable 2D top-down Emberfall slice running as fast as possible.

## Preconditions
- Unity project opens successfully: `EmberfallUnity`
- Scripts have finished compiling (no red compile errors in Console)

## Click-by-click setup
1. Open Unity and load project:
   - `/Volumes/BlueStorage/Projects/Emberfall/EmberfallUnity`
2. In Unity top menu, click:
   - `Emberfall` → `Playtest` → `Create 2D Playtest Scene`
3. Wait for confirmation in Console:
   - `[Emberfall] 2D Playtest scene created at Assets/Scenes/Playtest_2D_Auto.unity`
4. In Project window, open scene:
   - `Assets/Scenes/Playtest_2D_Auto.unity`
5. Press **Play**.

## Controls
- Move: `WASD` or Arrow Keys
- Attack: `Left Mouse` / `Fire1`

## What to verify (acceptance checks)
1. **Movement:** Player moves smoothly in XY plane.
2. **Attack:** Fire1 triggers melee; close enemies lose HP/die.
3. **Enemy AI:** Enemies detect, chase, and hit player.
4. **Wave progression:** After all enemies in wave die, next wave spawns.
5. **Victory state:** After all waves are cleared, state shows `Victory`.
6. **Death state:** If player HP reaches 0, state shows `Death`.
7. **HUD updates:** OnGUI HUD updates HP, wave, state, and attack cooldown live.

## Scene makeup (auto-generated)
- `Player2D` with:
  - `Rigidbody2D`, `CircleCollider2D`
  - `Health`, `Health2D`
  - `PlayerController2D`, `CombatController2D`
- `RunManagers2D` with:
  - `RoomController2D`, `GameFlowManager2D`
  - wave templates and spawn point
- `Main Camera` with:
  - Orthographic camera
  - `TopDownCamera2D` follow script
- `PlaytestHUD2D` with OnGUI status display

## Known limitations in this pass
- Uses generated placeholder visuals (quads) instead of final sprites/animations.
- No dedicated death/victory full-screen UI yet (state visible in HUD).
- Focused only on core loop (move/attack/chase/hit/wave clear/death/victory).

## Troubleshooting
- If menu item is missing:
  - Wait for compile to complete, then re-open Unity menu.
- If scene does not appear:
  - Check Console for compile errors and re-run menu command.
- If player does not attack:
  - Confirm input mapping includes `Fire1` (default Unity input manager).
- If enemies do not chase:
  - Ensure generated scene includes `RoomController2D` and that Play Mode is active.

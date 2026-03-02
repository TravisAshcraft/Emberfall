# Emberfall Playtest Setup (Unity)

This setup creates a **minimal playable combat scene** with player movement/attack, enemy chase/damage, wave clear progression, and run victory/death state transitions.

## Prereqs
- Unity Editor installed (any modern LTS should be fine for these scripts).
- A Unity project open where the `Emberfall.Core` scripts are imported.

## One-time import / placement
If your Unity project does not already include these files under `Assets/`, do this first:
1. Copy `unity/Scripts` into your Unity project at `Assets/Scripts`.
2. Keep editor scripts at `Assets/Scripts/Editor/PlaytestSceneBuilderEditor.cs`.

> Manual click required: in Finder/Explorer, drag folder into Unity Project window or copy files on disk and return to Unity.

## From opening Unity to pressing Play
1. Open the Unity project.
2. Wait for script compilation to finish (bottom-right spinner/icon stops).
3. In Unity top menu, click: **Emberfall → Playtest → Create Minimal Playtest Scene**.
4. When prompted to save changed scenes, choose **Save** (recommended).
5. The tool auto-creates and opens: `Assets/Scenes/Playtest_Auto.unity`.
6. Verify scene contains:
   - `RunManagers`
   - `Player`
   - `Ground`
   - `Main Camera`
   - `Directional Light`
7. Press **Play**.

## Expected behavior in this generated scene
- Run auto-starts when play mode begins.
- WASD/Arrow keys move player.
- Left mouse (Fire1) attacks (combo + melee hit).
- Enemies chase and damage player on contact attack cadence.
- Clearing all spawned waves advances run progression.
- Run reaches `Victory` after the boss-room clear in generated short sequence.
- Player death transitions run to `Death`.

## Manual Unity interactions still required (explicit)
- Click the menu item once per rebuild: **Emberfall → Playtest → Create Minimal Playtest Scene**.
- Press **Play** manually.
- Stop Play mode manually.

No manual drag-drop reference wiring should be required for the generated playtest scene.

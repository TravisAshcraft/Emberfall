# UI 2D Notes (Gridline)

## Scope
This note documents the lightweight 2D HUD decisions implemented for the active 2D conversion pass.

## HUD Decisions for Readability

### 1) Anchor + placement
- HUD is anchored to the **top-left** of the screen.
- Rationale: in top-down 2D combat, enemies and player movement frequently occupy the center and upper-middle lanes; top-left keeps core stats visible without covering target silhouettes.

### 2) Information hierarchy
- Order is intentionally: **HP → Wave → Run State → Attack Cooldown**.
- Rationale: HP is immediate survival, wave/state support tactical awareness, cooldown drives timing windows.

### 3) Font sizes / legibility
- Title uses **22px bold**.
- Primary lines use **18px bold** for quick scanning while moving.
- Secondary guidance line uses **14px** subdued color.
- Rationale: readable at common editor playtest resolutions without a full Canvas scaling pipeline.

### 4) Contrast + panel treatment
- Semi-opaque dark panel (`~0.62 alpha`) behind all text.
- White text for main data, muted blue-gray for helper note.
- Rationale: preserves readability against mixed floor/enemy colors in prototype scenes.

### 5) Combat clarity cues
- HP includes both text and a bar.
- HP bar color interpolates from red (low) to green (high) for at-a-glance danger reading.
- Cooldown line uses **"Attack: READY"** when available, otherwise a precise timer (`0.00s`).
- Rationale: faster decision support under pressure than text-only output.

## Implementation Notes
- Runtime remains in `OnGUI` for low-risk, compile-safe iteration during conversion.
- Script supports both legacy 3D and 2D references:
  - `Health` / `Health2D`
  - `RoomController` / `RoomController2D`
  - `CombatController` / `CombatController2D`
- This keeps one HUD path usable across mixed conversion scenes.

## Known Limitations (intentional for this pass)
- No full Unity Canvas + anchors/scaler yet.
- No iconography/potion/skill widgets yet.
- No resolution matrix validation pass completed in this change.

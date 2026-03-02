# Emberfall UI Spec (Pass 1, MVP)

## Purpose
Define a practical, implementable UI baseline for a Diablo-like MVP that supports the full loop:
**Hub → Run → Combat → Loot/Inventory → Boss → Death/Victory → Hub**.

This pass prioritizes clarity, readability, and implementation speed over advanced polish.

---

## 1) HUD (In-Run)

### Layout Zones
- **Top-left:** Player Health + Potion count
- **Top-center:** Room/Run progress (`Room 3/11`, objective text)
- **Top-right:** Minimap panel
- **Bottom-left:** Temporary status text (buffs/debuffs, shrine effects)
- **Bottom-center:** Skill bar (Basic, Cleave, Dash, Potion)
- **Bottom-right:** XP bar + Level indicator

### Core HUD Elements
1. **Health Orb/Bar**
   - Shows current/max HP numerically and visually.
   - Damage taken shows short delayed “chip” segment.
2. **Potion Charges**
   - Integer charges with subtle cooldown/lock visual after use.
3. **Skill Bar + Cooldowns**
   - Slots:
     - LMB/RMB equivalent: Basic Attack (no cooldown)
     - `1`: Cleave (cooldown)
     - `Space`: Dash (cooldown)
     - `Q`: Potion
   - Cooldown overlay radial + numeric seconds when >1s.
4. **XP Bar**
   - Persistent bar, fills with combat rewards.
   - Level-up flash pulse and small text callout.
5. **Room Objective Text**
   - States: `Defeat all enemies`, `Choose a reward`, `Find exit`, `Boss: Ashfang`.

### Behavior Rules
- HUD hidden only during full-screen menus/cut overlays.
- Damage and healing feedback should be visible within 100ms of events.
- UI scale supports 16:9 baseline first; anchors must not overlap at 21:9.

---

## 2) Inventory + Character Panel

### Invocation
- Open via `I` (toggle).
- In MVP, opening inventory pauses gameplay in solo mode.

### Panel Structure
- **Left:** Equipped gear (Weapon, Helm, Chest, Gloves, Boots, Ring 1, Ring 2, Amulet)
- **Center:** Backpack grid (e.g., 8x6)
- **Right:** Character summary (DPS proxy, Armor, Max HP, Crit chance basic)
- **Bottom strip:** Gold/material count (if enabled in MVP)

### Item Visual Language
- Rarity colors:
  - Common (gray)
  - Magic (blue)
  - Rare (yellow)
  - Legendary (orange, reserved for post-MVP toggle)
- Item icon + border color + compact stat preview on hover.

### MVP Interactions
- Left-click: select item
- Double-click: equip/use if valid
- Right-click: quick equip (gear) or consume (consumable)
- Drag/drop between inventory and equip slots
- Invalid slot drop gives shake + red highlight

---

## 3) Tooltip + Compare

### Tooltip Trigger
- Hover item in inventory, drop labels, or equipped slot.

### Content Order
1. Item Name + Rarity
2. Item Slot/Type
3. Core stats (flat + percent)
4. Affixes (if present)
5. Flavor line (optional)

### Compare Mode
- If hovered item can replace equipped item in same slot:
  - Show **side-by-side compare** tooltip (new item left, equipped right).
  - Delta colors:
    - Green = improvement
    - Red = downgrade
    - Gray = unchanged
- If no equipped item exists, show single tooltip with `No item equipped` note.

### MVP Stat Delta Scope
- Weapon damage
- Armor
- Max HP
- Cooldown reduction (if present)
- Crit chance (if present)

---

## 4) Minimap

### Goals
- Help orientation without replacing exploration.
- Communicate objective-critical rooms and exits.

### Display
- Top-right square/circle panel (toggle with `Tab` for expanded overlay map).
- Shows:
  - Current room
  - Discovered adjacent rooms/corridors
  - Player arrow + facing
  - Icons: chest, shrine, boss, exit doors

### Room States
- Unknown: dark
- Discovered: muted
- Cleared: brighter/outlined
- Current combat-locked room: highlighted border

### MVP Constraints
- No fog-of-war gradients beyond room-level reveal.
- No enemy dots in MVP (avoid clutter and implementation overhead).

---

## 5) Menus

### A) Hub Menu
- Buttons: `Start Run`, `Inventory/Stash` (if available), `Settings`, `Quit`
- Central focus on `Start Run`.

### B) Pause Menu (In-Run)
- `Resume`
- `Settings`
- `Return to Hub` (confirmation required)
- `Quit to Desktop`

### C) Settings (MVP)
- Master/SFX/Music sliders
- Resolution/window mode
- UI scale slider
- Keybind display (read-only in MVP if rebinding is not ready)

### Interaction Rules
- ESC closes top-most panel first.
- All destructive exits require explicit confirmation modal.

---

## 6) Death Screen

### Trigger
Player HP reaches 0.

### Content
- Header: `You Have Fallen`
- Run summary:
  - Rooms cleared
  - Enemies defeated
  - XP gained
  - Highest rarity found
  - Cause of death (optional if available)
- Actions:
  - `Return to Hub` (primary)
  - `View Build` (optional secondary if quick to implement)

### Behavior
- Freeze gameplay and inputs behind modal.
- Keep presentation brief; no long animation dependency for MVP.

---

## 7) Victory Screen

### Trigger
Ashfang defeated and run completed.

### Content
- Header: `Victory`
- Rewards summary:
  - XP gained
  - Loot highlights (top 3)
  - Run duration
- Actions:
  - `Return to Hub` (primary)
  - `Continue (post-boss room)` optional and out of MVP by default

### Behavior
- Same modal stack behavior as death screen.
- Reward summary should be skippable instantly.

---

## 8) UI States + Priority

### Display Priority (top wins)
1. Critical modals (death/victory/confirm quit)
2. Menus (pause/settings/inventory)
3. Momentary alerts (level-up, objective updates)
4. Base HUD

### Input Ownership
- When a modal/menu is open, combat input is blocked.
- Tooltip hover remains active only inside relevant panel context.

---

## 9) MVP Accessibility + Readability Baseline
- Minimum font size equivalent to 16px at 1080p for body text.
- Key critical text (HP warnings, objectives) uses high-contrast colors.
- Avoid red/green-only communication for compare deltas; also include arrows (`↑`, `↓`) or +/- values.

---

## 10) Out of Scope (Pass 1)
- Advanced animation system for UI transitions
- Full controller-specific radial inventory navigation
- Combat text customization settings
- Multi-layer quest tracker
- Social/chat UI

This keeps pass-1 implementation practical and aligned with current system maturity in the GDD and task board.
# Emberfall UI Flow (Pass 1)

## Scope
Player-facing UI flow maps for MVP loop:
**Hub → Run → Combat → Inventory → Death/Victory → Hub**

---

## 1) High-Level Loop Map

```text
[Hub]
  └─ Start Run
      ↓
[Run Start / First Room]
      ↓
[Combat Room Loop]
  ├─ Fight enemies
  ├─ Check minimap/objective
  ├─ Loot drops
  ├─ (Optional) Open Inventory and equip upgrades
  └─ Move to next room
      ↓
[Special Room]
  ├─ Chest or Shrine choice
  └─ Continue
      ↓
[Boss Room: Ashfang]
  ├─ If player dies → [Death Screen] → Return to Hub
  └─ If boss dies → [Victory Screen] → Return to Hub
```

---

## 2) Hub Flow

```text
[Hub HUD/Menu]
  ├─ Start Run (primary)
  ├─ Open Inventory/Stash (optional)
  ├─ Settings
  └─ Quit
```

### UX Notes
- Primary call-to-action is always `Start Run`.
- If player exits sub-panels, focus returns to `Start Run` button.

---

## 3) In-Run Combat Flow

```text
[Combat Active]
  ├─ HUD visible (HP, cooldowns, minimap, XP, objective)
  ├─ Player engages enemies
  ├─ On damage/heal: immediate HUD feedback
  ├─ On room clear: objective updates + path unlock
  └─ Continue to next room
```

### Branches
- **Pause branch:** `ESC` → Pause Menu → Resume/Settings/Return to Hub
- **Inventory branch:** `I` → Inventory (game paused in MVP) → equip/compare → close and resume

---

## 4) Inventory & Tooltip Compare Flow

```text
[Inventory Open]
  ├─ Hover item → Tooltip appears
  ├─ Hover equippable item with same-slot equipped
  │    └─ Compare tooltip (new vs equipped + deltas)
  ├─ Equip action (double-click/right-click/drag-drop)
  │    └─ Stats recalc + HUD reflected on close
  └─ Close inventory → return to combat state
```

### Failure/Guard States
- Invalid drag target → reject with visual feedback.
- Full inventory on pickup (future): route to warning/toast and choice behavior (out-of-scope implementation details for pass 1).

---

## 5) Death Flow

```text
[Combat]
  └─ Player HP <= 0
      ↓
[Death Screen Modal]
  ├─ Run summary displayed
  ├─ Return to Hub (primary)
  └─ (Optional) View Build
      ↓
[Hub]
```

### UX Notes
- No hidden fail state; clear one-click route back to hub.
- Summary should highlight learning signal (how far player got).

---

## 6) Victory Flow

```text
[Boss Combat]
  └─ Ashfang defeated
      ↓
[Victory Screen Modal]
  ├─ Rewards + run summary
  ├─ Return to Hub (primary)
  └─ (Optional post-MVP) Continue
      ↓
[Hub]
```

### UX Notes
- Strong closure, fast reward readability, low friction return to hub for next run.

---

## 7) Menu/Modal Priority Flow

```text
Base HUD
  < Alerts/Toasts
  < Inventory/Pause/Settings
  < Death/Victory/Confirm Modals
```

- Input focus always belongs to highest-priority visible layer.
- ESC unwinds one layer at a time until back to base HUD.

---

## 8) State Transition Checklist (Implementation-Oriented)

For each transition, ensure:
1. Correct panel opens/closes
2. Correct input map enabled/disabled
3. Time scale pause behavior correct (when applicable)
4. Cursor lock/visibility correct
5. Audio snapshot change (optional in pass 1)

Critical transitions:
- Hub → Run start
- Combat ↔ Inventory
- Combat ↔ Pause
- Combat → Death
- Boss kill → Victory
- Death/Victory → Hub

---

## 9) MVP Telemetry Hooks (Optional but Recommended)
- Track inventory open frequency per run
- Track death room index
- Track time-to-first-equip
- Track pause menu exits to hub (potential frustration signal)

These metrics help validate UI friction points in early playtests.
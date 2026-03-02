# Emberfall UI Tasks (Pass 1 Backlog)

## Priority Legend
- **P0**: Required for MVP loop completion
- **P1**: High-value UX quality, should land in MVP if feasible
- **P2**: Nice-to-have / polish after core functionality

Status defaults to `TODO` unless noted.

---

## P0 — Core UI for Playable Loop

### UI-001: Runtime HUD Shell
- **Status:** TODO
- **Scope:** Build base HUD canvas, anchoring, and panels for HP, skills, minimap slot, objective text, XP.
- **Acceptance Criteria:**
  - HUD appears in run scenes and does not appear in hub menu scenes unless intended.
  - Elements remain readable at 1080p and do not overlap at 21:9.
  - HUD can be toggled by game state (combat/menu/death/victory).

### UI-002: Health + Potion Widget Integration
- **Status:** TODO
- **Scope:** Bind HP and potion charges to player state/events.
- **Acceptance Criteria:**
  - HP updates immediately on damage/heal.
  - Potion count decrements on use and never displays negative values.
  - Death state visibly transitions from active HUD to death modal.

### UI-003: Skill Bar + Cooldown Indicators
- **Status:** TODO
- **Scope:** Display Basic/Cleave/Dash/Potion slots and cooldown overlays.
- **Acceptance Criteria:**
  - Cooldown visuals start/end in sync with gameplay cooldown timers.
  - Skills on cooldown show unavailable state.
  - No cooldown desync after pause/unpause.

### UI-004: Objective + Room Progress Banner
- **Status:** TODO
- **Scope:** Show current objective and room index (`x/y`).
- **Acceptance Criteria:**
  - Objective text updates on room state changes (combat clear, boss room, etc.).
  - Room counter updates correctly each transition.

### UI-005: Minimap MVP
- **Status:** TODO
- **Scope:** Render room-level map with current room/discovered/cleared states and key icons.
- **Acceptance Criteria:**
  - Current room always highlighted correctly.
  - Discovered rooms persist during run.
  - Boss/chest/shrine icons appear on tagged rooms.

### UI-006: Inventory Panel + Equip Flow
- **Status:** TODO
- **Scope:** Inventory UI layout, equip slots, drag/drop + quick-equip actions.
- **Acceptance Criteria:**
  - `I` opens/closes inventory and pauses game in solo MVP.
  - Equipping updates character stats in runtime systems.
  - Invalid equip actions are blocked with clear feedback.

### UI-007: Item Tooltip + Compare
- **Status:** TODO
- **Scope:** Hover tooltip with side-by-side compare against equipped item.
- **Acceptance Criteria:**
  - Tooltip includes name, rarity, slot/type, core stats.
  - Compare mode appears when same-slot equipped item exists.
  - Delta formatting shows up/down/unchanged clearly (not color-only).

### UI-008: Pause Menu + Confirm Return to Hub
- **Status:** TODO
- **Scope:** ESC pause modal and confirmation flow for run abandonment.
- **Acceptance Criteria:**
  - Pause blocks combat input.
  - Resume returns exactly to prior state.
  - Return-to-hub requires explicit confirmation.

### UI-009: Death Screen
- **Status:** TODO
- **Scope:** Death summary modal and return to hub action.
- **Acceptance Criteria:**
  - Trigger on player death reliably.
  - Displays run summary fields available from systems.
  - Primary CTA returns player to hub without soft lock.

### UI-010: Victory Screen
- **Status:** TODO
- **Scope:** Boss clear summary + rewards with return to hub.
- **Acceptance Criteria:**
  - Trigger on Ashfang defeat and run completion state.
  - Shows rewards/summary data without missing placeholders.
  - Return to hub path is stable.

---

## P1 — UX Quality and Stability

### UI-011: UI State Manager (Panel Stack)
- **Status:** TODO
- **Scope:** Centralized layer priority and input ownership for HUD/menus/modals.
- **Acceptance Criteria:**
  - Only top panel receives input.
  - ESC unwinds one layer at a time.
  - No mixed-state conflicts (e.g., inventory + death modal simultaneously).

### UI-012: Resolution + UI Scale Validation
- **Status:** TODO
- **Scope:** Validate at 1080p, 1440p, ultrawide with scaling.
- **Acceptance Criteria:**
  - No clipped critical text.
  - Anchors remain consistent.
  - UI scale slider updates layout safely.

### UI-013: Feedback Pass (Toasts/Level-up Pulse)
- **Status:** TODO
- **Scope:** Add lightweight toasts for item pickup, objective update, level-up.
- **Acceptance Criteria:**
  - Messages are non-blocking and auto-expire.
  - Level-up feedback is noticeable but not disruptive.

---

## P2 — Post-Core Polish

### UI-014: Accessibility Contrast Pass
- **Status:** TODO
- **Scope:** Improve contrast and iconography for readability and colorblind support.
- **Acceptance Criteria:**
  - Key states are understandable without relying on color alone.
  - Body text legible at minimum supported size.

### UI-015: Controller Navigation Pass (Inventory/Menus)
- **Status:** TODO
- **Scope:** Basic focus navigation for non-mouse input.
- **Acceptance Criteria:**
  - Main menus usable without mouse.
  - Inventory supports deterministic slot focus movement.

---

## Recommended Delivery Sequence
1. UI-001/002/003/004 (combat HUD baseline)
2. UI-006/007 (inventory + compare)
3. UI-008 (pause + return flow)
4. UI-009/010 (death/victory completion)
5. UI-005 (minimap)
6. UI-011/012/013
7. UI-014/015

This sequence tracks MVP dependency order and aligns with existing implementation plan phases.
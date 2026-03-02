# Emberfall First Playtest Checklist

Use this in `Assets/Scenes/Playtest_Auto.unity` after generating via the Emberfall menu.

## 1) Movement
- [ ] Press Play.
- [ ] Move with WASD.
- [ ] Move with arrow keys.
- [ ] Confirm player rotates/faces movement direction.

## 2) Attack
- [ ] Press Fire1 (left mouse) near enemy.
- [ ] Confirm enemy health is reduced and enemy can die.
- [ ] Confirm rapid repeated attacks respect cooldown (not every frame).

## 3) Enemy chase + damage
- [ ] Let enemies detect player and chase.
- [ ] Confirm at least one enemy lands attacks.
- [ ] Confirm player health decreases from enemy hits.

## 4) Wave clear
- [ ] Defeat all enemies in first encounter.
- [ ] Confirm next room encounter starts automatically (new wave spawn).

## 5) Death transition
- [ ] Let enemies kill player.
- [ ] Confirm game flow enters `Death` state.

## 6) Victory transition
- [ ] Restart play mode.
- [ ] Clear encounter(s) through boss room completion.
- [ ] Confirm game flow enters `Victory` state.

## Notes / defects
- Repro steps:
- Expected:
- Actual:
- Severity:

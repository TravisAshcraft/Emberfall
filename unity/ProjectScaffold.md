# Emberfall Unity Project Scaffold

## Namespace
- `Emberfall.Core` for MVP gameplay systems.

## Recommended Folder Architecture

```text
unity/
  Scenes/
    Bootstrap.unity
    Hub.unity
    DungeonRoom_Combat_A.unity
    DungeonRoom_Event_A.unity
    DungeonRoom_Boss_Ashfang.unity
    Victory.unity
    Death.unity
  Scripts/
    Core/
      GameFlowManager.cs
      DungeonRunManager.cs
      RoomController.cs
    Player/
      PlayerController.cs
      CombatController.cs
      Health.cs
    Enemy/
      EnemyAIBase.cs
      EnemyGrunt.cs
      EnemyArcher.cs
      EnemyBrute.cs
      BossAshfangController.cs
    Progression/
      LootGenerator.cs
      InventoryManager.cs
      XPManager.cs
    Data/
      (future ScriptableObjects: items, enemy stats, encounter defs)
  Prefabs/
    Player/
    Enemies/
    Rooms/
    UI/
  Art/
    VFX/
    Sprites/
    Materials/
  Audio/
    SFX/
    Music/
  Resources/
    (only if runtime loading is required)
```

## Scene Architecture

### 1) Bootstrap
- Initializes persistent managers (if using `DontDestroyOnLoad`).
- Routes to Hub or test room.

### 2) Hub
- Run start interaction.
- Inventory/equip station.
- Meta progression hooks (future).

### 3) Dungeon Rooms
- Individual room scenes or prefab-driven room instances.
- Each room owns a `RoomController`.
- Combat rooms spawn waves; event rooms contain chest/shrine interactions.

### 4) Boss Room
- Contains `BossAshfangController`.
- On boss death, triggers victory transition.

### 5) End Scenes
- `Victory` and `Death` summary scenes.
- Buttons return to `Hub` through `GameFlowManager`.

## Runtime Responsibility Split
- **GameFlowManager**: top-level state transitions and scene flow.
- **DungeonRunManager**: generates run path and tracks current room.
- **RoomController**: wave lifecycle and clear condition.
- **PlayerController/CombatController/Health**: actor control + combat survivability.
- **EnemyAIBase + variants**: enemy behavior.
- **Loot/Inventory/XP managers**: progression and reward systems.

## Scalability Notes
- Start code-first with serialized tuning fields.
- Move values to ScriptableObjects once behavior is validated.
- Keep enemy variants thin; push shared logic into `EnemyAIBase`.

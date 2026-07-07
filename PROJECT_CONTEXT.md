# PROJECT CONTEXT: DS (Microphone-Charged Precision Platformer)

Welcome to the project context documentation for **DS**. This document acts as an onboarding guide and persistent project blueprint for future AI sessions.

> **Vietnamese Note / Lưu ý bằng tiếng Việt**: Tài liệu này tóm tắt toàn bộ hiện trạng dự án game platformer điều khiển bằng mic của bạn. Các lưu ý quan trọng hoặc điểm cần cải tiến sẽ được viết thêm chú thích tiếng Việt để bạn dễ theo dõi.

---

## 0. Instructions for AI Agent

- Đọc file này TRƯỚC KHI làm bất kỳ task nào
- SAU KHI hoàn thành một task, cập nhật file này:
  - Chuyển ❌ thành ✅ trong Section 11
  - Thêm quirks mới vào Section 10 nếu phát hiện
  - Cập nhật trạng thái scenes trong Section 9
- KHÔNG xóa Section 10 (Known Quirks) dù code trông có vẻ sai

## 1. Project Overview
*   **Game Name**: `DS` (determined from Unity project settings `productName`).
*   **Genre**: Hybrid Action-Platformer / Precision Platformer (Jump King-style mechanics mixed with combat elements).
*   **Gameplay Mechanics**:
    *   **Hold-to-Charge Space Key Jumping**: Unlike typical platformers, jumping is performed by holding the `Space` key to charge a jump meter, and releasing it to execute the jump. Tapping the key quickly triggers a minimum force jump (`minJumpForce`). Holding it longer charges the meter up to 3 seconds for a maximum force jump (`maxJumpForce`). If held for 3 seconds or more, the player automatically executes the jump at maximum force.
    *   **Action Combat**: The player can walk using standard horizontal input, shoot projectiles on mouse left-click, and dash horizontally (triggering invulnerability frames) using `Left Shift` or mouse right-click.
    *   **Precision and Punishing Platforming**: In normal levels, touching traps or enemies reduces player health by 1 and immediately calls a death/respawn sequence, resetting the player to the last activated Checkpoint.
    *   **Boss Battles**: In boss levels, the player transitions to a health bar system where traps and boss attacks deal varying numerical damage, and the player only dies when their health reaches zero. The boss (`Moon Herald`) has custom attack phases, turning to chase the player, firing spreading spell projectiles, and summoning area-of-effect spells at the player's location.

---

## 2. Folder Structure Summary
The project is set up as a standard Unity 2D project utilizing the **Universal Render Pipeline (URP)**. The core assets are organized as follows:

```
DS/ (Root Workspace)
├── Packages/                      # Package manifests and lockfiles
├── ProjectSettings/               # Unity project configuration files
└── Assets/                        # Game assets and scripts
    ├── Audio/                     # Global audio assets (soundtracks, gameover, respawn SFX)
    ├── Fonts/                     # Typography assets (fonts)
    ├── TextMesh Pro/              # TMPro configuration and default assets
    ├── Settings/                  # URP render settings and profiles (UniversalRP.asset, Renderer2D.asset)
    ├── InputSystem_Actions.inputactions # Input system configuration (though Input.GetAxis is currently used in code)
    └── Levels/                    # Main folder for level assets
        ├── Level 1.unity          # Level 1 scene
        ├── Level 2.unity          # Level 2 scene
        ├── Level 3.unity          # Level 3 scene
        ├── MainMenu.unity         # Main Menu scene
        ├── Animations/            # Animation clips and controllers (Boss, Bullet, Checkpoint, Enemy, Obstacle, Player, UI)
        ├── Prefabs/               # Prefabricated GameObjects grouped by type:
        │   ├── Audio/
        │   ├── Boss/              # MoonHerald.prefab
        │   ├── Collectibles/      # Checkpoint, HealthCollectibles
        │   ├── Enemies/           # EnemyPatrol, MoonGolem, RangedEnemyHolder
        │   ├── Obsticle/          # Spikes, Spikehead, Firetrap, ProjTrap, Flame
        │   ├── Player/            # Player.prefab
        │   └── Projectiles/       # Arrow, Bullet, Pebble
        ├── Scripts/               # C# scripts organizing the gameplay logic (detailed below)
        └── Sprites/               # 2D Sprite sheets and backgrounds
```

---

## 3. All Scripts Found & Their Purposes

Below is the list of C# scripts grouped by their functional components, along with a summary of their roles and code-inferred purposes.

### Core Scripts
*   **[LoadingManager.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/LoadingManager.cs)**: A simple testing script that loads Scene index 1 (Level 1) when the player presses the `F` key. *(Debug tool — see Known Quirks)*
*   **[BackgroundController.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Core/BackgroundController.cs)**: Implements 2D parallax scrolling for the background, wrapping its position for infinite scrolling as the camera moves. *(Currently not used in any scene)*
*   **[CameraController.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Core/CameraController.cs)**: Manages three camera modes selectable per-scene via Inspector: `RoomBased` (snap to room center on Door trigger), `VerticalFollow` (smooth clamp-bounded follow), and `WaypointFollow` (path-interpolated X/Y based on player Y position, used in Level 4). Computes a `yOffset` on Start to keep the camera height correct across rooms.
*   **[GameStatsManager.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Core/GameStatsManager.cs)**: Persistent DontDestroyOnLoad singleton that tracks death count, health collectibles picked up, and total play time (using `Time.unscaledDeltaTime`). Exposes `RegisterDeath()`, `RegisterCollectible()`, `StopTimer()`, and `GetFormattedPlayTime()`. Created on-demand via `EnsureExists()` from `MenuManager` at New Game.
*   **[Level3WaveManager.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Core/Level3WaveManager.cs)**: Manages the two-wave enemy spawn sequence in Level 3. Wave 1 spawns enemies at fixed positions; Wave 2 spawns a harder set after Wave 1 is cleared. Switches player damage mode to BossLevel and raises `HighJumpDeath.fixedDeathY` to 32 on Start. Spawns the exit portal after all 30 enemies are defeated.
*   **[MessageTrigger.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Core/MessageTrigger.cs)**: Triggers a pop-up UI text panel (e.g., "🎤 HÉT HẾT MÌNH VÀO MIC!") for a specific duration when the player passes through a trigger area. *(Currently not placed in any scene)*
*   **[SoundManager.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Core/SoundManager.cs)**: A persistent singleton manager that plays one-shot audio clips and handles volume settings, saving values via `PlayerPrefs`.

### Player Scripts
*   **[MicrophoneCharger.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Player/MicrophoneCharger.cs)**: Manages recording audio from the primary microphone into an AudioClip buffer. It computes the Root Mean Square (RMS) loudness in real-time and charges/drains the `ChargeLevel` (0 to 1) based on user screaming volume.
*   **[PlayerMovement.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Player/PlayerMovement.cs)**: Manages walking controls, dash movement (with temporary invincibility frames), and the microphone-charging jump state machine (`Idle`, `Charging`, `Cooldown`).
*   **[PlayerAttack.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Player/PlayerAttack.cs)**: Triggers the player's attack animation and spawns bullet projectiles from an object pool when the left mouse button is pressed.
*   **[Projectile.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Player/Projectile.cs)**: Controls individual player bullet movements, deactivates them on lifetime expiry, triggers explosion animations, and applies damage to either `Health` (enemies) or `BossHealth` (boss).
*   **[PlayerRespawn.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Player/PlayerRespawn.cs)**: Handles checkpoint triggers and teleports the player back to the active checkpoint upon dying, prompting the Game Over UI if no health remains.
*   **[HighJumpDeath.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Player/HighJumpDeath.cs)**: Instantly inflicts lethal damage to the player if their Y coordinate exceeds `fixedDeathY` (default 15f), preventing players from jumping past the ceiling boundaries.

### Enemy Scripts
*   **[EnemyPatrol.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Enemies/EnemyPatrol.cs)**: Directs a patrolling enemy to walk back and forth between two local edge markers, pausing for an idle delay at each turn.
*   **[EnemyPebbleHolder.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Enemies/EnemyPebbleHolder.cs)**: *Class name inside is `EnemyFireballHolder`*. Syncs the scale of a projectile spawning point with the parent enemy's scale to ensure projectiles fire in the correct direction.
*   **[MeleeEnemy.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Enemies/MeleeEnemy.cs)**: Triggers melee attack animations when the player is detected via a 2D boxcast check, temporarily disabling the patrol script, and deals damage via an animation event callback.
*   **[RangedEnemy.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Enemies/RangedEnemy.cs)**: Triggers ranged attack animations when the player is spotted, launching projectile pebbles from an object pool via an animation event callback.
*   **[Level3EnemyAI.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Enemies/Level3EnemyAI.cs)**: Chasing AI for special enemies in Level 3 wave combat. Moves toward the player while staying on the platform, used by MoonGolem-type enemies spawned by `Level3WaveManager`.
*   **[Level3EnemyDeathTracker.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Enemies/Level3EnemyDeathTracker.cs)**: Attached to each Level 3 wave enemy. Notifies `Level3WaveManager` when the enemy dies and has a chance to drop a `HealthCollectible` as a reward.

### Boss Scripts
*   **[NBoss.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Boss/NBoss.cs)**: State AI that controls the boss's movement, flipping to look at the player, chasing, and prioritizing spell casting vs. melee attacks based on proximity. ⚠️ **DO NOT MODIFY AI LOGIC — see rules.md**
*   **[WeaponBoss.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Boss/WeaponBoss.cs)**: Defines the combat configurations for the boss (damage, ranges, cooldowns, spell prefabs). It initiates spell casting routines (spawning single or multi-shot consecutive spells when enraged). ⚠️ **DO NOT MODIFY — see rules.md**
*   **[BossSummoner.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Boss/BossSummoner.cs)**: Handles the boss's summoning skill (`Spell-NoEffect` animation). Every 30 seconds, pauses the boss AI, scans the `Grid/Platform` tilemap for valid spawn positions (checking platform width and overlap), then spawns two `SummonPortal` objects that each animate and instantiate a wave enemy (MoonGolem + RangedEnemyHolder). Includes an `EnemyDeathTrigger` nested class that drops a `HealthCollectible` when the summoned enemy dies.
*   **[BossSpellCaster.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Boss/BossSpellCaster.cs)**: Spawns projectiles when the boss casts a spell, launching multiple projectiles in spread angles if the boss is enraged.
*   **[BossProjectile.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Boss/BossProjectile.cs)**: Controls individual projectiles spawned by the boss, moving them along their initialized path and damaging the player on impact.
*   **[BossSpellObject.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Boss/BossSpellObject.cs)**: Represents an AoE spell object that spawns at the player's position, dealing damage on key frames via animation events and destroying itself.
*   **[BossHealth.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Boss/BossHealth.cs)**: Manages boss health points, triggers Phase 2 (enraged state) when HP drops <= 60% of maxHealth, handles standard damage and environmental damage (with Hurt animation), spawns the exit portal (`DoorToLvlMainMenu`) on death via `PlayDeathAndDestroy()` coroutine.
*   **[BossUI.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Boss/BossUI.cs)**: Controls the UI display for the Boss's health, incorporating a slow-lag health bar effect, HP number counters, phase markers, dynamic green/yellow/red color interpolation, and fade animations.

### Health Scripts
*   **[Health.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Health/Health.cs)**: The core health script for the player. It supports scene-persistent health states, separate Normal Level (1-hit death) vs. Boss Level (standard numerical damage) modes, standard flashing i-frames, and dash invulnerability layers.
*   **[EnemyHealth.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Health/EnemyHealth.cs)**: Handles general enemy health, playing hurt animations and triggering death sequences (disabling scripts and playing SFX).
*   **[HealthCollectibles.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Health/HealthCollectibles.cs)**: *Class name inside is `HealthCollectible`*. Adds health to the player when collected; any health gathered beyond the max health is permanently added to the player's maximum health.
*   **[HealthCollectiblesEvade.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Health/HealthCollectiblesEvade.cs)**: *Class name inside is `HealthCollectibleEvade`*. A unique collectible that flees from the player along a randomized, curved trajectory when the player gets too close, adding an extra challenge.
*   **[Healthbar.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Health/Healthbar.cs)**: Updates the total and current health bar UI fill amounts based on the player's current health stats.

### Rooms & Level Scripts
*   **[Door.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Rooms/Door.cs)**: Detects when the player passes through a room doorway and triggers the camera to slide to the next/previous room.
*   **[LevelExit.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Rooms/LevelExit.cs)**: Loads a target scene when the player touches the level exit trigger.
*   **[LevelModeSetter.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Rooms/LevelModeSetter.cs)**: Attaches to level managers to automatically configure the player's damage mode (Normal Level vs. Boss Level) upon scene startup.
*   **[Room.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Rooms/Room.cs)**: Stores the reference and initial placement of all enemies inside a room, enabling/disabling and resetting them when the player enters/leaves the room.

### Trap Scripts
*   **[ArrowTrap.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/ArrowTrap.cs)**: Periodically fires arrow projectiles from a pre-allocated object pool.
*   **[CrumblingPlatform.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/CrumblingPlatform.cs)**: A platform that starts shaking when the player lands on it, then falls after a short delay. Resets back to its origin after a configurable time.
*   **[EnemiesDamage.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/EnemiesDamage.cs)**: *Class name inside is `EnemyDamage`*. Simple base class that triggers damage when colliding with the Player.
*   **[EnemiesProjectile.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/EnemiesProjectile.cs)**: *Class name inside is `EnemyProjectile`*. Governs individual arrow projectiles fired by traps, moving them forward and deactivating them on impact.
*   **[EnemiesSideway.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/EnemiesSideway.cs)**: *Class name inside is `Enemy_Sideways`*. Moves a trap back and forth horizontally, dealing damage when collided with the player.
*   **[FakeGroundMover.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/FakeGroundMover.cs)**: A platform that moves along a configurable path (e.g., horizontally sliding), intended to create deceptive ground that carries the player off the edge.
*   **[FakeGroundMoverTrigger.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/FakeGroundMoverTrigger.cs)**: Activates a `FakeGroundMover` when the player enters the trigger zone.
*   **[FallingRockTrap.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/FallingRockTrap.cs)**: Drops a boulder using physics when triggered, deals damage if it possesses downward velocity, and resets back to its origin after a short delay.
*   **[FallingRockTrigger.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/FallingRockTrigger.cs)**: Triggers one or multiple `FallingRockTrap` objects when the player walks under the sensor.
*   **[Firetrap.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/Firetrap.cs)**: Implements an active/inactive cycle trap. Turns red as a visual warning, activates fire sprites after a delay to deal damage, and then deactivates.
*   **[FlyingRockTrap.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/FlyingRockTrap.cs)**: Launches a rock in a specified vector direction at a constant velocity, rotates the sprite while flying, and resets.
*   **[FlyingRockTrigger.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/FlyingRockTrigger.cs)**: Triggers one or multiple `FlyingRockTrap` objects when the player passes through the sensor.
*   **[PaybackTrigger.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/PaybackTrigger.cs)**: One-way trigger placed near the exit of Level 1 Room 2. When the player reaches this point, activates `TrapRock 3` (`FlyingRockTrap`) to fly from right-to-left as a surprise payback. *(See Known Quirks: TrapRock & TrapRock 3)*
*   **[Room2FallingPlatform.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/Room2FallingPlatform.cs)**: Controls the dynamic falling platform in Level 1 Room 2. When the player steps on the trigger underneath it, the platform falls freely and instantly kills the player on contact while descending.
*   **[Room2PlatformTrigger.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/Room2PlatformTrigger.cs)**: Trigger sensor that activates `Room2FallingPlatform` when the player walks beneath it.
*   **[Spikehead.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/Spikehead.cs)**: Raycasts in the 4 cardinal directions; when the player is detected, it shoots toward the player until it hits an obstacle, dealing damage, and then retracts/stops.
*   **[TippingPillarTrap.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/TippingPillarTrap.cs)**: A pillar/column that rotates from its `startAngle` to `targetAngle` over `fallDuration` when activated. Deals configurable damage on collision while falling. Supports one-time or repeated damage.
*   **[TippingRockTrap.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/TippingRockTrap.cs)**: Similar to `TippingPillarTrap` but tailored for boulder/rock assets. Rotates on trigger to simulate a rock tipping over.
*   **[TippingWallTrap.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/TippingWallTrap.cs)**: The collapsible wall in Level 1 Room 2 (right side, upper path). Rotates 90° to become a bridge when the player activates the trigger. Deals 1 HP damage if the wall falls on the player. *(See Known Quirks: Thiết kế Lối đi đôi)*
*   **[TippingWallTrigger.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/Traps/TippingWallTrigger.cs)**: Trigger sensor that activates a `TippingWallTrap` when the player enters its zone.

### UI Scripts
*   **[HoverButton.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/UI/HoverButton.cs)**: Captures pointer hover events on buttons to reposition the mouse-based selection arrow and play click sounds.
*   **[MenuManager.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/UI/MenuManager.cs)**: Logic for the Main Menu screen to load levels, toggle the credits screen, and exit the application. Also calls `GameStatsManager.EnsureExists()` and resets stats at New Game start.
*   **[MouseSelectionArrow.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/UI/MouseSelectionArrow.cs)**: Positions an arrow graphic beside the button currently highlighted by the mouse cursor and plays hover/click audio.
*   **[ScreamMeterUI.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/UI/ScreamMeterUI.cs)**: Drives the Scream Meter HUD bar. Reads `PlayerMovement.IsCharging()` and `GetChargeLevel()` to show/hide (via CanvasGroup fade) a horizontal fill bar with a blue→yellow→red gradient. Shakes the bar and pulses the mic icon when `ChargeLevel > 0.8` (warning zone). Child of `Core/UICanvas`, sibling index 2 below Healthbar. Prefab: `Assets/Levels/Prefabs/UI/ScreamMeter.prefab`.
*   **[SelectionArrow.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/UI/SelectionArrow.cs)**: Positions a selection arrow beside UI buttons in menus, navigating via keyboard inputs (`Up/Down/W/S`) and triggering selections via `Keypad Enter` or `E`.
*   **[UIManager.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/UI/UIManager.cs)**: Coordinates pause overlays, timescale pausing (`Time.timeScale = 0`), game-over screens, level restarts, and returning to the main menu.
*   **[VictoryCanvasController.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/UI/VictoryCanvasController.cs)**: Attached to `VictoryCanvas` in `VictoryScene.unity`. On `Start()`, calls `GameStatsManager.StopTimer()` and displays death count, collectibles collected, and formatted play time from `GameStatsManager.Instance`. Has a "Return to Main Menu" button that loads `MainMenu` scene.
*   **[VolumeText.cs](file:///e:/Unity/DS/Assets/Levels/Scripts/UI/VolumeText.cs)**: Updates on-screen UI text to print current volume percentages (0-100) fetched from the SoundManager settings.

---

## 4. Assets Inventory

Here is a summary of the key assets found in the project:

### Scenes (`Assets/Levels/`)
1.  **`MainMenu.unity`**: Title screen containing menu settings, credits panel, and game start triggers.
2.  **`Level 1.unity`**: First main platforming level.
3.  **`Level 2.unity`**: Second progression level.
4.  **`Level 3.unity`**: Third progression level (often housing the boss environment).

### Prefabs (`Assets/Levels/Prefabs/`)
*   **Player**: `Player.prefab` (includes Rigidbody2D, BoxCollider2D, Animator, Health, PlayerMovement, PlayerAttack, PlayerRespawn, MicrophoneCharger).
*   **Boss**: `MoonHerald.prefab` (the main boss containing NBoss AI and WeaponBoss scripts).
*   **Enemies**: `EnemyPatrol.prefab`, `MoonGolem.prefab`, `RangedEnemyHolder.prefab`.
*   **Obstacles / Traps**: `Firetrap.prefab`, `Flame.prefab`, `ProjTrap.prefab`, `Spike.prefab`, `Spikehead.prefab`.
*   **Collectibles**: `Checkpoint.prefab`, `HealthCollectibles.prefab`.
*   **Projectiles**: `Arrow.prefab`, `Bullet.prefab`, `Pebble.prefab`.
*   **UI**: `ScreamMeter.prefab` — standalone Screen Space Overlay Canvas with the vertical charge bar, gradient fill, and pulsing mic icon. Drag into each level scene's hierarchy; `playerMovement` ref is auto-found at runtime via `FindFirstObjectByType`.

### Animations (`Assets/Levels/Animations/`)
*   Contains subfolders containing `.controller` assets and `.anim` files for:
    *   **Player**: Walk, idle, jump, hurt, die, dash.
    *   **Boss**: Chase, attack, spellcast, enraged state, hurt, reappear, death.
    *   **Traps**: Firetrap (activated/idle), Spikehead (blink/idle), Checkpoint (appear/idle).

### Sprites (`Assets/Levels/Sprites/`)
*   **Pixel Adventure 1**: Asset pack containing player characters, traps, and items.
*   **Backgrounds**: Layered sprites for parallax background scrolling.
*   **Character**: Sprite sheets for players, enemies, and bosses.
*   **Effects**: Particles, bullets, spell indicators, and explosions.

---

## 5. What Appears to be DONE (Working Code)
1.  **Microphone Input Integration**: The `MicrophoneCharger` correctly initializes the microphone, samples the audio data buffer, calculates the RMS amplitude, and adjusts the charge level.
2.  **Platforming States**: Walk, dash (with dedicated invincibility frames via physics layer collision manipulation), and microphone-charged jumping are functional.
3.  **Unified Player Health System**: The dual-mode player health script operates perfectly, offering both arcade-style 1-hit deaths (normal levels) and robust RPG-style boss level damage scaling.
4.  **Traps & Obstacles**: A wide variety of traps (Arrow traps, Falling/Flying rocks, Fire traps, Spikeheads, Sideways-moving hazards) have complete movement, trigger, and reset loops.
5.  **Enemy AIs**: Patrol behaviors, line-of-sight checks, and ranged/melee combat cycles are complete.
6.  **Boss Mechanics**: Custom movement and multi-phase triggers (transitioning to "enraged" at 50% HP) are present in the AI scripts.
7.  **Menu & UI Flow**: Main menu scene, pause system, game over screen, and dual keyboard/mouse arrow navigation are fully coded.
8.  **Boss & Spell System**: FULLY WORKING. Animation events đã được 
    hook up trong prefab. BossSpellObject, BossProjectile, BossSpellCaster 
    đều hoạt động bình thường. Prefabs đã lưu trong Assets/Levels/Prefabs/Boss/.
     *   *Note: If these events are not manually hooked up inside Unity's Animation Editor for the spell's animation clips, the spell will fail to deal damage and will remain stuck in the scene forever without destroying itself.*
---

## 6. What Appears to be IN PROGRESS (Todos & Mismatches)
   
*   **Script Filename vs. Class Name Mismatches**:
    *   `EnemyPebbleHolder.cs` defines a class named `EnemyFireballHolder`.
    *   `EnemiesProjectile.cs` defines a class named `EnemyProjectile`.
    *   `EnemiesSideway.cs` defines a class named `Enemy_Sideways`.
    *   `HealthCollectibles.cs` defines a class named `HealthCollectible`.
    *   *Note: This can lead to compilation errors or confusion in modern IDEs.*
*   **Camera System Follow Feature**:
    *   In `CameraController.cs`, the player follow logic (lines 21–23) is commented out. The camera is limited strictly to room-to-room horizontal slides when hitting `Door` colliders.
*   **Debug/Placeholder Controls**:
    *   `LoadingManager.cs` instantly loads Level 1 upon pressing the `F` key, serving as a debug shortcut rather than a formal UI loading screen.

---

## 7. What's MISSING (Based on the Game Design)

As a **Jump King-style precision platformer with hold-to-charge Space key**, several key elements are missing:

1.  **Scream/Charge Meter UI (Visual Feedback)**:
    *   There is no UI bar or screen overlay indicating the microphone input volume or jump charge level. Players must guess how high they will jump unless they watch console logs or charge particles. A dedicated "Scream Bar" or "Loudness Indicator" is missing.
2.  ~~**Mic Calibration & Device Selection Settings**~~ (N/A — Đã chuyển sang cơ chế Space Charging, không dùng mic nữa).
3.  **Horizontal Jump Charging Controls**:
    *   In Jump King, charging a jump lock-stabilizes the player in place. In this project's code, `HandleMovement` runs continuously during charging. Players can walk horizontally while screaming to charge a jump. *If you want pure Jump King physics, the player should be immobile (horizontal speed forced to 0) during jump charging.*
4.  **Vertical Camera Transitions**:
    *   The `Door.cs` camera slide transition check only supports horizontal layouts (`transform.position.x < transform.position.x`). Jump King-style platforming is highly vertical; falls and upward climbs will cause the player to exit the camera boundary without triggering transitions.
5.  **Persistent Game Save System**:
    *   While static health values carry between scenes, there is no permanent saving of the player's room location or progress to disk (e.g., using `PlayerPrefs` or JSON file saving). Closing the game resets the player entirely.

---

## 8. Key Dependencies & Unity Packages

As specified in `manifest.json` and `ProjectVersion.txt`:
*   **Unity Editor Version**: `6000.3.11f1` (Unity 6).
*   **Universal Render Pipeline (URP)**: Version `17.3.0` (indicates 2D lighting and URP rendering assets are active).
*   **Input System**: Version `1.19.0` (installed, though script files currently use the legacy `Input` manager).
*   **Unity UI (UGUI)**: Version `2.0.0` (used for health bars, menu canvas, and boss health sliders).
*   **Coplay Unity MCP**: `com.coplaydev.unity-mcp` (linked to CoplayDev git repository for MCP integration).

## 9. Level Roadmap

**Goal**: 3 platforming levels → Boss level (Moon Herald) → MainMenu (Credits)

| Level | Scene | Theme | Enemies/Hazards mới |
|-------|-------|-------|---------------------|
| 1 | Level 1.unity ✅ | Moon surface | Tutorial mechanics |
| 2 | Level 2.unity ✅ | Moon craters | RangedEnemy |
| 3 | Level 3.unity ✅ | Underground caves / Arena | Wave spawner (30 enemies), farm hearts, chasing AI |
| Boss | Boss.unity ✅ | Moon Herald's lair | Full boss fight |

**Level transition**: SceneManager.LoadScene() via `LevelExit` component on exit objects in each level.
- Level 1 → Level 2 ✅ (via DoorToLvl2 or Level/Room2/Door)
- Level 2 → Level 3 ✅ (via DoorToLvl3)
- Level 3 → Boss ✅ (via DoorToLvlBoss spawned portal or Level/Room2/Door)
- Boss → MainMenu ✅ (via DoorToLvlMainMenu portal spawned on Boss death)
## 10. Known Quirks — DO NOT "FIX" THESE

*   **VictoryScene & VictoryCanvas setup**:
    - Khi người chơi chiến thắng boss và bước vào portal `DoorToLvlMainMenu`, game sẽ tải scene mới `"VictoryScene"`.
    - `VictoryScene` chứa một Screen Space Overlay Canvas (`VictoryCanvas`) nền đen hiển thị các thông số thống kê.
    - Script `VictoryCanvasController.cs` được gắn trên Canvas trong scene này, tự động chạy `Start()` khi scene load để gọi `StopTimer()`, lấy dữ liệu từ `GameStatsManager.Instance` (deaths, heart collectibles, play time) và gán lên TMP text.
    - Khi người chơi bấm nút "Return to Main Menu", script sẽ chuyển tiếp sang scene `"MainMenu"`.

*   **DoorToLvlMainMenu dùng LevelExit trỏ tới VictoryScene**:
    - Cổng portal sinh ra khi boss chết (từ `BossHealth.PlayDeathAndDestroy()`) sử dụng component `LevelExit.cs` chuẩn của dự án trỏ tới target scene là `"VictoryScene"`.
    - Không cần dùng script trigger phụ hay pause game thủ công bằng `timeScale = 0` ở màn Boss cũ nữa.

*   **Build Settings Scenes**:
    - Đã đăng ký `VictoryScene.unity` tại index 5 trong Build Settings (sau Boss.unity). Index hiện tại: 0=MainMenu, 1=Level 1, 2=Level 2, 3=Level 3, 4=Boss, 5=VictoryScene.

*   **Boss prefab**: Fully configured in Unity Editor. TODO comments 
    trong BossSpellObject.cs đã được resolve qua Animation Events 
    trong prefab — không cần chỉnh code.

*   **Input System**: Dự án dùng legacy Input.GetAxis/GetKey dù 
    InputSystem package đã cài. Đây là chủ ý — không migrate sang 
    new Input System.

*   **LoadingManager.cs**: F key load Level 1 là debug tool, 
    không phải bug.

*   **Camera follow bị comment out**: CameraController dùng room-based 
    transitions qua Door colliders — đây là thiết kế chủ ý kiểu Jump King, 
    không phải incomplete feature.

*   **EnemyPebbleHolder class name mismatch**: Class tên EnemyFireballHolder 
    nhưng file tên EnemyPebbleHolder — đang hoạt động bình thường, 
    không refactor vì sẽ break prefab references.

*   **Door.direction field — must be set per-instance in Inspector**:  
    Mỗi Door GameObject cần set `direction` đúng loại trong Inspector.  
    - Level 1–3 dùng doors ngang: để `direction = Right` (default).  
    - Vertical levels: door ở đỉnh phòng → `Up`; door ở đáy phòng → `Down`.  
    Nếu để sai direction, camera sẽ slide về phòng ngược chiều.

*   **CameraController hiện khởi tạo Y target kết hợp với yOffset động**:  
    Khi Start(), camera tự động tính khoảng cách lệch trục Y giữa camera ban đầu và Room gần nhất (ở Level 1 lệch khoảng ~3.5).  
    Khi người chơi chuyển phòng (MoveToNewRoom) hoặc hồi sinh, camera sẽ hướng tới `Room.position.y + yOffset` thay vì `Room.position.y` thô,  
    giúp giữ nguyên góc nhìn cao chuẩn (đất ở đáy màn hình) và tránh lỗi "góc nhìn bị sụt xuống dưới" khi di chuyển qua các Door ngang.

*   **Vertical door trigger size**: Với Up/Down doors, trigger collider nên  
    rộng hết chiều ngang của phòng để player không lọt qua khi rơi nhanh.  
    Gợi ý: Box Collider 2D chiều cao ~0.5u, chiều rộng = room width.

*   **ScreamMeter — nằm trong UICanvas của Core, KHÔNG phải Canvas riêng**:  
    ScreamMeter là một child RectTransform của `Core/UICanvas`, đặt ngay dưới  
    `Healthbar` (sibling index = 2). `playerMovement` tự tìm qua `FindFirstObjectByType`  
    khi Awake. Thanh là **ngang** (Horizontal fill, left→right), cùng chiều rộng  
    với Healthbar (558px). Đã add vào Level 1, 2, 3.  
    Prefab `ScreamMeter.prefab` để dùng cho Level 4, 5 sau: drag vào `Core/UICanvas`,  
    đặt sibling sau Healthbar, không cần thêm Canvas riêng.

*   **ScreamMeter MicIcon — placeholder text "MIC"**:  
    MicIcon hiện dùng Image + Text "MIC" làm placeholder.  
    Để dùng sprite mic thật: gán Sprite vào `Image` của MicLabel trong prefab  
    và xóa/tắt GameObject Label con.

*   **White border in Play Mode — đã fix**:  
    Nguyên nhân: `MeleeEnemy.cs` và `RangedEnemy.cs` dùng `OnDrawGizmos()` (không phải  
    `OnDrawGizmosSelected`) — gizmo attack-range WireCube hiển thị cả trong Game view  
    khi nút "Gizmos" bật. Đã fix bằng cách wrap trong `#if UNITY_EDITOR / #endif`.  
    Gizmo vẫn hiển thị bình thường trong Scene view khi làm việc.

*   **ScreamMeter visibility — đã fix**:  
    ScreamMeter giờ đây **luôn luôn hiển thị trên màn hình (Visible Always)** dưới Healthbar.  
    Khi chưa hét hoặc ngoài trạng thái Charging, thanh đo sẽ trống không (0%) một cách sạch sẽ.  
    Khi nhấn Space để charge, thanh đo sẽ tự động co giãn (`fillAmount`) trực tiếp và nhạy bén  
    theo độ to của tiếng mic thời gian thực (`microphoneCharger.CurrentLoudness`).  
    Nhãn phần trăm kế bên hiển thị lực sạc thực tế (`ChargeLevel * 100%`) để người chơi kiểm soát.

*   **Healthbar hiển thị màu đỏ hồng tự động — tránh lỗi cục trắng**:  
    `Healthbar.cs` giờ tự động gán màu Đỏ Hồng (`Color(0.9f, 0.15f, 0.2f)`) cho `currenthealthBar`  
    và Xám Đen Mờ cho `totalhealthBar` khi Start. Không còn bị lỗi hiển thị thành "cục trắng" thô cứng  
    mặc định của Unity UI khi không gán sprite.
    
*   **Pause Menu Restart / Exit Bug — đã fix**:  
    Nguyên nhân lỗi restart/main menu khiến game bị đóng băng và lỗi mic/audio:  
    1. `Time.timeScale` giữ nguyên bằng 0 khi reload cảnh, làm game bị đóng băng.  
    2. Microphone không được dừng bằng `Microphone.End(micDevice)` đúng thiết bị, làm khoá mic ở cảnh tiếp theo.  
    3. `SoundManager` singleton duplicate guard trong `Awake()` không return sớm khi gặp bản trùng lặp, chạy các lệnh cập nhật âm lượng trùng lặp trên đối tượng sắp bị huỷ.  
    4. Health static variables không được reset khiến máu cũ mang sang cảnh mới.  
    Đã sửa tại `UIManager.cs` và `SoundManager.cs` để khôi phục timescale = 1, giải phóng mic theo tên thiết bị từ `MicrophoneCharger.MicDevice`, reset health tĩnh bằng `Health.ResetSavedHealth()`, và thoát sớm đối tượng `SoundManager` trùng lặp.

*   **LevelExit missing from Level 1, 2, 3 end doors — đã fix**:  
    Audit phát hiện không có component `LevelExit` nào trên door cuối cùng ở Room2 trong cả 3 level.  
    `Door.cs` cũng bị `NullReferenceException` vì door cuối không có `cam` ref → đã thêm null-guard trong `OnTriggerEnter2D`.  
    Đã thêm `LevelExit` vào `Level/Room2/Door` cho cả 3 level:
    - Level 1: `nextSceneName = "Level 2"`
    - Level 2: `nextSceneName = "Level 3"`
    - Level 3: `nextSceneName = "Level 4"` (ready for when Level 4 is created)

*   **Level 3 thiếu trong Build Settings — đã fix**:  
    Audit phát hiện Build Settings chỉ có 3 scene (MainMenu, Level 1, Level 2).  
    Đã thêm Level 3.unity vào đúng vị trí index 3.  
    Build Settings hiện tại: 0=MainMenu, 1=Level 1, 2=Level 2, 3=Level 3.

*   **Room.enemies array rỗng trong Level 1–3 — bình thường**:  
    Cả 3 level chưa có enemies được đặt trong scene.  
    Room.cs không lỗi khi enemies[] = empty — hoạt động đúng.  
    Sẽ được populate khi thiết kế level.

*   **HighJumpDeath.cs fixedDeathY per scene**:
    Y giới hạn chết độ cao cần cấu hình khác nhau tùy độ cao của level. Với Level 4 (ruins dọc), Y giới hạn được nâng lên 61 (thay vì 15) để người chơi có thể leo lên Room 6 nhưng vẫn bị giới hạn không cho nhảy vượt trần Room 6.

*   **Door.cs direction = Down references setup**:
    Khi thiết lập các cửa đi xuống (Down), `nextRoom` bắt buộc phải trỏ về phòng bên dưới (phòng người chơi rơi vào) và `previousRoom` trỏ về phòng hiện tại (phòng người chơi nhảy ngược lên từ phòng dưới).

*   **Ground tile prefab**:
    Ban đầu dự án không có prefab cho Ground tile (các nền đất được tạo trực tiếp bằng SpriteRenderer vẽ ảnh Moon_Tileset_A2 và BoxCollider2D). Đã tạo Ground prefab tại `Assets/Levels/Prefabs/Obsticle/Ground.prefab` sử dụng sprite Moon_Tileset_A2 và BoxCollider2D, đặt Layer là Ground (6) để dùng cho việc spawn nền đất hàng loạt từ script.

*   **Tọa độ và Layout của Level Spawner**:
    Khi spawn các đối tượng theo tọa độ của phòng (kích thước 20x12), ta cần ánh xạ về tọa độ cục bộ (localPosition) tương ứng với Room GameObject (với Room1 có gốc lệch trái dưới là `new Vector3(-10f + x, -6f + y, 0f)`). Đồng thời, Group `Room1_Content` cần được đặt là con của Room GameObject (`Level/Room1`) trong Hierarchy thay vì nằm ở root, tránh việc các đối tượng bị đè/chồng lên nhau ngẫu nhiên.

*   **Sorting Layers cho các đối tượng spawn**:
    Để tránh việc các đối tượng spawn bị che bởi ảnh nền (Background), cần gán chính xác Sorting Layer cho SpriteRenderer: nền đất dùng layer `"Ground"`, chướng ngại vật/collectible dùng layer `"Foreground"`.

*   **Spawn quái và bẫy ở Level 1, 2, 3**:
    Các bẫy (Spikes, Firetrap) và quái vật (EnemyPatrol, RangedEnemy, MoonGolem) được sinh tự động bằng script `Level123Populator.cs` và đặt dưới nhóm `Room_Gameplay_Content` của từng phòng. Các đối tượng bẫy và quái vật này được cấu hình liên kết trực tiếp vào mảng `enemies` của component `Room` để hệ thống tự động kích hoạt/reset hoạt động tốt. Do luật game thiết kế **không có checkpoint**, các bẫy checkpoint hoàn toàn bị loại bỏ khỏi 3 màn chơi này.

*   **Liên kết tuần tự TrapTrigger (2) và TrapTrigger (1) ở Level 1**:
    `TrapTrigger (2)` (`FlyingRockTrigger`) được liên kết với `TrapTrigger (1)` (`FallingRockTrigger`) qua trường `previousTrigger` trong Inspector. Nếu player bỏ qua hoặc bay nhanh qua trigger 1 để chạm vào trigger 2 trước, trigger 2 sẽ ép trigger 1 kích hoạt đá rơi trước, đợi đá rơi xong hoặc hết 1.5 giây trì hoãn rồi mới bắn đá bay. Tránh gỡ bỏ liên kết này trong Inspector của Level 1.

*   **Nền bay (Floating platforms) tại Room 2 của Level 1**:
    Các khối đất bay lơ lửng trong Room 2 đã được thay đổi từ block đất thô dày sang sprite mỏng chuyên dụng `Grey On (32x8)` (sub-sprite `Grey On (32x8)_0`). Chúng được scale lên `3.125` ở cả trục X và Y để đạt tỷ lệ hiển thị mỏng đẹp phù hợp (rộng `1.0` và cao `0.25` đơn vị), và `BoxCollider2D` của chúng được cấu hình size là `(0.32, 0.08)` để khớp chính xác với hình thể va chạm mới.

*   **Thiết kế Lối đi đôi và Bẫy tại Room 2 của Level 1 (Bản chỉnh tay - Cập nhật)**:
    Phần bên phải của Room 2 được tái cấu trúc thành hai lối đi phân chia bởi vách `Platform` do người dùng đặt (gồm 7 khối gạch nằm ngang từ X = 32.4 đến 38.4, Y = -1.4):
    - **Lối trên (Đường đúng)**: Có chứa trái tim hồi máu và bẫy `TippingWall` (X = 38.5). Bẫy này có pivot xoay tại `(38.0, -0.9, 0)` và tích hợp `TippingWallTrap` đã nâng cấp (tự gây damage 1 HP khi đổ trúng player). Khi dẫm lên trigger bên dưới trái tim, tường đá đứng sẽ đổ rạp 90 độ về bên trái làm cầu nối đi qua góc khuất tới cửa ra màn chơi.
    - **Lối dưới (Đường sai/Bẫy)**: Là đường hầm đi thẳng dưới `Platform` (vùng `CrushingTrigger` ở lối đi dưới đã được xoá bỏ hoàn toàn theo yêu cầu của người dùng để tránh tự động sập bẫy).
    - **Tự động thêm Collider & Cập nhật PolygonCollider2D (Room 1 & Room 2)**: Hệ thống tự động gắn thêm các thành phần `BoxCollider2D` bị thiếu vào tất cả 7 khối con của `Platform`. Đồng thời, sau khi bạn đổi các sprite đá ở Room 2 (TippingWall) và Room 1 (WallLeft), hệ thống đã tự động reset lại toàn bộ các thành phần `PolygonCollider2D` (gồm 5 khối đá ở Room 2 và 9 khối đá ở Room 1) để tạo lại đường biên vật lý khớp hoàn hảo 100% với hình dáng hiển thị mới của đá.

*   **Tự động đổ 2,755 Tile vào New Tile Palette**:
    Do các file ô gạch (.asset) được xuất ra thư mục `Assets/Levels/Tiles` nhưng chưa được vẽ (paint) lên palette, dẫn đến Tile Palette cửa sổ bị trống. Hệ thống đã chạy một Editor script tự động nạp tất cả 2,755 ô gạch găm vào lớp `Tilemap` của `New Tile Palette.prefab` theo định dạng lưới hình chữ nhật 50 cột rộng rãi để phục vụ vẽ màn chơi trực tiếp trong Unity.

*   **Khôi phục Sprite và Collider của WallLeft ở Room 1**:
    Khi người dùng di chuyển thư mục ảnh nền mặt trăng, 21 khối đá `Rock1` của `WallLeft` ở Room 1 bị mất liên kết Sprite (Missing Sprite). Hệ thống đã chạy một C# Editor script phân tích dữ liệu điểm ảnh tự động lọc ra 6 Sprite đá có tông màu sáng/trắng nhất trong tileset (`Moon_Tileset_A2_1`, `_2`, `_3`, `_4`, `_7`, `_8`), sau đó gán ngẫu nhiên cho 21 khối đá này và tự động tái tạo lại các `PolygonCollider2D` để bảo đảm va chạm vật lý chuẩn xác.

*   **Tách Layer riêng cho Triggers (Tránh lỗi va chạm cứng)**:
    Do trước đây tất cả các Trigger (kể cả bẫy sập, cửa, bình máu, và cả ô `Trigger` mới tạo) đều để ở layer `Default`, và layer `Default` được cấu hình va chạm cứng với layer `Player` trong Physics 2D Collision Matrix. Hệ thống đã:
    1. Tạo User Layer mới ở index 11 tên là `Triggers`.
    2. Cấu hình Physics 2D Matrix cho layer `Triggers` bỏ qua va chạm (Ignore Collision) với tất cả các layer khác trong game.
    3. Tự động chuyển toàn bộ 18 đối tượng Trigger trong cảnh chơi (bao gồm cả ô `Trigger` mới tạo của bạn) sang layer `Triggers` này để loại bỏ hoàn toàn hiện tượng cản trở di chuyển vật lý của Player nhưng vẫn đảm bảo sự kiện `OnTriggerEnter2D` hoạt động 100% bình thường.

*   **Sửa lỗi sự kiện OnTriggerEnter2D trên layer Triggers**:
    Do layer `Triggers` (11) trước đó được cấu hình bỏ qua va chạm với tất cả các layer khác, các sự kiện kích hoạt (như chuyển cảnh qua Door, ăn tim HealthCollectibles, kích hoạt bẫy FallingRockTrigger/FlyingRockTrigger) hoàn toàn bị Unity bỏ qua và không thể hoạt động. Để sửa lỗi này, chúng tôi đã kích hoạt lại va chạm giữa layer `Triggers` và tất cả các layer khác trong Physics 2D Collision Matrix. Vì các collider trên layer `Triggers` đều có `isTrigger = true`, mọi đối tượng (Player, Enemy, Projectiles, v.v.) vẫn đi xuyên qua các trigger bình thường mà không bị cản trở vật lý, đồng thời các hàm `OnTriggerEnter2D` đã được gọi lại và hoạt động chính xác cho tất cả mọi vật.

*   **Sửa lỗi giật/cấn khi di chuyển trên Tilemap (Ghost Collisions)**:
    Mặc dù bề mặt gạch trên màn hình trông thẳng tắp, việc sử dụng đơn lẻ `TilemapCollider2D` sẽ tạo ra các collider riêng rẽ cho từng ô gạch, tạo thành các đường nứt/mép nối siêu nhỏ khiến Rigidbody2D của Player bị vấp hoặc cấn khi di chuyển. Để khắc phục, chúng tôi đã thêm component `CompositeCollider2D` vào cả hai đối tượng `Grid/Ground` và `Grid/Top`, chuyển Rigidbody2D đi kèm của chúng sang chế độ `Static`, và tích chọn `Used By Composite` trên component `TilemapCollider2D`. Việc này gom tất cả các collider riêng lẻ thành một đường biên duy nhất liên tục và trơn tru.

*   **One-way Platform trong Scene Boss**:
    GameObject `Grid/Platform` cần có component `PlatformEffector2D` hoạt động song song với `TilemapCollider2D` và `Rigidbody2D` (Static). Đặc biệt, thuộc tính `usedByEffector` của `TilemapCollider2D` phải được set thành `true` để kích hoạt tính năng đi xuyên qua một chiều.

*   **Boss HP UI & TMPro Integration**:
    Boss HP UI sử dụng script `BossUI.cs` được nâng cấp hỗ trợ `TMPro.TMP_Text` để tương thích với cấu hình TextMeshProUGUI của người chơi. Thanh máu của boss được đặt tại `Core/UICanvas/BossHP` và gắn các component `BossUI` và `CanvasGroup`, tự động liên kết với `MoonHerald` qua script `BossHealth.cs`.

*   **Player BossLevel Mode & Boss Health Null guards**:
    Health của Player trong scene Boss.unity được chuyển sang `damageMode = BossLevel` (1) để nhận sát thương lũy tiến thay vì chết 1 hit. `BossHealth.cs` đã được cập nhật null-guard cho `deathEffect` để tránh lỗi NullReferenceException khi boss chết.

*   **Boss Projectile Spawn Point**:
    `BossSpellCaster` yêu cầu một transform `spawnPoint` hợp lệ trong Inspector. Một GameObject con tên `SpawnPoint` đã được tạo dưới `MoonHerald` làm điểm bắn phép chính xác.

*   **Boss Summoning Skill (Spell-NoEffect)**:
    Boss `MoonHerald` sử dụng script `BossSummoner.cs` được đính kèm trực tiếp trên file asset prefab (`MoonHerald.prefab`) để thực hiện chiêu triệu hồi quái mỗi 30 giây. Khi thi triển, boss sẽ phát hoạt ảnh `Spell-NoEffect`, tạm đứng im và tắt AI di chuyển. Hai cổng dịch chuyển (`SummonPortal` tạm thời) sẽ được sinh ngẫu nhiên trên các ô platform (được tự động quét từ `Grid/Platform` tilemap bằng `GetCellCenterWorld()` cộng thêm `+1.5f` Y offset để tránh kẹt trong platform). Mỗi cổng phát hoạt ảnh cổng dịch chuyển và triệu hồi 1 con quái (`*   **Boss Summoning Spawn Verification (Platform Width & Overlap Check)**:
    Do một số platform trong scene Boss khá nhỏ và có trường hợp spawn 2 portal quá gần nhau hoặc chồng lấn vào tường/platform kế bên. `BossSummoner.cs` đã được nâng cấp để:
    1. Quét gộp các ô Platform tilemap thành các `PlatformInfo` riêng biệt và tính độ rộng thực tế trong world space.
    2. Chỉ chấp nhận các platform đủ rộng cho kích thước collider thực tế của từng loại quái (golemWidth ~1.40, rangedWidth ~1.65).
    3. Đảm bảo khoảng cách X tối thiểu giữa 2 portal để quái không chồng lấn nhau (tối thiểu `golemWidth/2 + rangedWidth/2 + 1.5f`).
    4. Thực hiện bước kiểm tra cuối cùng bằng `Physics2D.OverlapBox` tại vị trí spawn cuối cùng trước khi instantiate portal (quét các layer `Ground`, `Wall`, `Enemy`, `Player`). Nếu có overlap (chồng lấn hoặc kẹt trần ở các platform sát nhau theo chiều dọc), thuật toán tự động lọc và đổi sang platform hợp lệ khác hoặc tự động nới lỏng khoảng cách X nếu không còn vị trí tối ưu.

*   **Space Charging and MicrophoneCharger Bridge**:
    Cơ chế nhảy đã chuyển từ sử dụng microphone sang giữ phím Space để tích lực. Nhấn Space dưới đất để bắt đầu charge, thả ra để nhảy (lực nhảy tỷ lệ thuận theo thời gian giữ), và tự động nhảy ở mốc tối đa 3 giây.
    `MicrophoneCharger.cs` đã được refactor thành một Bridge Component để giữ nguyên khả năng tương thích 100% với `ScreamMeterUI.cs` và `UIManager.cs` mà không cần ghi âm từ microphone thật. Nó cập nhật `IsCharging`, `ChargeLevel`, và `CurrentLoudness` giả lập trực tiếp từ trạng thái của `PlayerMovement.cs` để thanh HUD bar co giãn và hoạt động chính xác.

*   **TrapRock & TrapRock 3 Mechanics (Level 1)**:
    `TrapRock` (FlyingRockTrap gốc trong Room 1) được cấu hình bay thẳng liên tục từ trái qua phải mà không dừng lại. Thay vào đó, một cục đá mới tên là `TrapRock 3` được đặt sẵn ở gần cửa Room 2 (phía bên phải). Khi người chơi quay lại chạm vào `PaybackTrigger` tại world position `(9.72, -1.72)`, trigger này sẽ kích hoạt `TrapRock 3` bay ngược ngang từ phải sang trái (`flyDirection` được cấu hình sẵn là `Vector2.left`). Cả hai bẫy đá này đều tự động reset trạng thái an toàn khi phòng bị reload/disable (`OnDisable()`).

*   **Room 2 Falling Platform (Level 1)**:
    Vách platform tĩnh ở Room 2 (trong tilemap `Grid/Platform` tại các ô X = 23 đến 30, Y = -2 đến -1) đã được chuyển đổi thành GameObject platform động (`Level/Room2/Platform`). Nó bao gồm 16 child sprites kế thừa hình ảnh từ tilemap cũ, 16 polygon colliders tương ứng với từng child tile (tạo nên compound collider hoàn hảo và chính xác với hình dáng sprite) và script chuyên biệt `Room2FallingPlatform.cs`. Khi người chơi đứng vào trigger dưới nó ở local `(13, -1.72)`, platform sẽ rơi tự do và đè chết Player ngay lập tức (nếu va chạm khi đang rơi xuống).

*   **Ground Prefab One-Way Platform (PlatformEffector2D)**:
    Prefab Ground (`Assets/Levels/Prefabs/Obsticle/Ground.prefab`) đã được cấu hình tích hợp component `PlatformEffector2D` và `BoxCollider2D.usedByEffector = true`, giúp người chơi có thể nhảy xuyên qua từ dưới lên (one-way platform) nhưng vẫn có thể đứng vững trên đó một cách bình thường.

*   **TippingRock 1–4 Mechanics (Room 2 - Level 1)**:
    Cả 4 khối đá TippingRock ở Room 2 giờ đây sử dụng script `TippingRockTrap.cs` (thay vì `FallingRockTrap.cs` nguyên bản). Khi được k�*   **Camera Snap Room Transition (Level 1)**:
    `CameraController.cs` được thay đổi cơ chế dịch chuyển camera giữa các phòng: loại bỏ hoàn toàn `Vector3.SmoothDamp` (cuộn mượt) và thay thế bằng việc snap trực tiếp tọa độ (chuyển cảnh tức thời không có độ trễ) khi người chơi đi qua các Door.

*   **Level 2 Camera Waypoint Follow & Layout Redesign (Waypoint Path Follow & Deadzone - Update)**:
    Level 2 đã được tái cấu trúc từ 2 phòng ngang thành một trục leo núi dọc duy nhất. Camera của Level 2 hoạt động ở chế độ `WaypointFollow` (một chế độ mới được tách riêng cho Level 2) để tránh ảnh hưởng đến chế độ `VerticalFollow` nguyên bản của các màn chơi khác. Thay vì bám thẳng theo Player.x/y trực tiếp, chế độ này di chuyển camera theo một đường dẫn gồm các waypoint (Vector2) được thiết kế sẵn tay trong script hoặc qua Inspector (`verticalFollowWaypoints`), nội suy tuyến tính (Lerp) tọa độ X của camera theo độ cao Y hiện tại của Player (nằm giữa 2 waypoint kế cận) giúp mô phỏng đường leo núi uốn lượn mượt mà.
    Đặc biệt, để khắc phục tình trạng camera bị giật cục/rung lắc theo từng cú nhảy hụt (mất thăng bằng) của Player trong lối chơi platform khó, một bộ lọc **Deadzone theo trục Y** và tham số giảm tốc đã được cài đặt:
    - **Deadzone lọc Y (`verticalDeadzone = 1.5f`)**: Camera chỉ di chuyển khi Player thực sự tiếp đất (grounded) tại một độ cao mới chênh lệch vượt quá `1.5` đơn vị so với mốc theo dõi cũ (`cameraReferenceY`). Khi Player ở trên không (airborne), camera không đổi chiều dọc trừ phi Player rơi xuống vượt quá deadzone (lúc đó camera slide trượt xuống theo để đón Player), hoặc Player nhảy vượt trần limit màn hình (`> cameraReferenceY + 5.0f`).
    - **Slow-follow SmoothDamp**: `smoothTime` tăng từ `0.3f` lên `0.8f` giúp camera di chuyển chậm rãi, mềm mại "đuổi theo" Player thay vì bám sát tức thời. Tốc độ di chuyển tối đa của camera được giới hạn qua `maxSpeed = 15f` để triệt tiêu các pha camera lao xuống giật cục khi Player rơi tự do khoảng cách lớn.
    - **Teleport/Respawn Guard**: Nếu Player dịch chuyển tức thời hoặc hồi sinh (khoảng cách Y thay đổi đột ngột `> 12f`), camera sẽ snap `cameraReferenceY` ngay lập tức về vị trí mới của Player mà không pan chậm từ vị trí cũ.
    Ngoài ra:
    1. Cấu trúc phòng `Room.cs` đã được loại bỏ hoàn toàn cho Level 2 vì không chia phòng; enemies và bẫy hoạt động liên tục dọc đường đi và chỉ reset khi reload toàn bộ scene lúc chết (đúng luật no-checkpoint).
    2. Nền đất đáy của map (tilemap `Grid/Ground`) được giữ **solid** (không có platform effector) để đóng vai trò nền đáy chịu lực và giới hạn bản đồ dưới cùng.
    3. Trực đỉnh núi Level 2 ở `(-9.4, 26.5)` đã được bố trí GameObject `LevelExit` (thuộc layer `Triggers` (11), BoxCollider2D trigger size 1.5x2.0) dẫn sang `Level 3` khi người chơi chạm vào, giải quyết việc thiếu cổng thoát do redesign trục dọc.
    4. Để hỗ trợ người chơi leo cao mà không bị kích hoạt cơ chế chết độ cao (HighJumpDeath), component `HighJumpDeath` của Player được `LevelModeSetter` cấu hình động giá trị `fixedDeathY = 32f` khi scene khởi chạy (so với mặc định 15f ở Level 1).

*   **Level 3 Arena & Chasing AI**:
    Màn Level 3 được thiết kế như một đấu trường sinh tồn (wave survival).
    - Player hoạt động ở chế độ `BossLevel` damage mode (chỉ mất HP/tim chứ không chết lập tức), và `HighJumpDeath` được đặt giới hạn `fixedDeathY = 32f` để tự do nhảy lên các platform.
    - Quái vật spawn theo 2 đợt (đợt 1 10 con, đợt 2 20 con) luân phiên từ 4 tọa độ xác định ở rìa camera. Tọa độ spawn cho Ranged Enemy được điều chỉnh bù trừ tỉ lệ scale của parent container `RangedEnemyHolder` (scale x/y = 5) để các con quái con spawn chuẩn xác tại vị trí thiết kế.
    - Do quái vật có collider trigger (`isTrigger = true` trong prefab gốc), `Level3EnemyAI` mô phỏng trọng lực thủ công (manual gravity) bằng raycast thẳng đứng từ dưới chân (`BoxCollider2D.bounds.min.y`) để phát hiện mặt đất và cho phép quái vật tự động đi sát mép platform rồi rơi xuống mặt đất bên dưới đuổi theo Player.
    - Đạn đá (pebbles) của Ranged Enemy bỏ qua va chạm với quái khác để tránh conflict hitbox giữa các quái.
    - Khi quái vật chết: tắt AI (`Level3EnemyAI`), chuyển Rigidbody sang `Kinematic`, triệt tiêu vận tốc và tắt toàn bộ colliders để xác chết không đuổi theo Player hoặc chặn đạn của Player trong 5 giây hoạt ảnh die.
    - Đợt quái báo cáo trực tiếp cơ thể quái (`MoonPebbleGolem` / `MoonGolem`) khi bị hạ gục. Dọn sạch 30 con quái sẽ sinh cổng dịch chuyển (hoạt ảnh `Spell-NoEffect` quay 90 độ clockwise) dẫn đến cảnh Boss (`Boss.unity` đã được tích hợp vào Build Settings).

*   **Checkpoint & Scene Transitions (Mới cập nhật)**:
    - Level 1 và Level 2 (màn chơi thường) đã được bổ sung Checkpoint prefab ở điểm xuất phát. Khi bắt đầu màn, `PlayerRespawn.cs` tự động tìm và gán checkpoint này làm điểm spawn.
    - Khi người chơi chết trong Level 1 hoặc Level 2 nhưng vẫn còn tim (`currentHealth > 0`), hệ thống sẽ **tải lại (reload) scene hiện tại** thay vì chỉ dịch chuyển vị trí. Điều này đảm bảo toàn bộ bẫy (như đá rơi, đá bay, platform sập) và quái vật tự động reset về trạng thái ban đầu.
    - Để tránh lạm dụng, các bình máu/trái tim đã ăn (`HealthCollectible`) được lưu vào một danh sách tĩnh (`collectedItems` trong `Health.cs`) để không bao giờ xuất hiện lại sau khi reload scene. Danh sách này chỉ bị xóa khi bắt đầu lượt chơi mới (New Game) hoặc nhấn Restart khi Game Over.
    - Cổng ra của Level 1 (`DoorToLvl2`), Level 2 (`DoorToLvl3`), Level 3 (`DoorToLvlBoss`), và Boss (`DoorToLvlMainMenu` sinh ra khi boss chết) đều được thiết lập chuẩn hóa cơ chế va chạm trigger trên layer `Triggers` (11) để chuyển tiếp cảnh chơi tuần tự trơn tru.
    - Nếu hết tim (`currentHealth <= 0`) ở bất cứ màn nào, màn hình Game Over hiển thị. Nút "Restart" trên Game Over hoặc Pause Menu giờ đây sẽ tải lại `Level 1` và reset toàn bộ lượng máu/tim về trạng thái ban đầu của run mới (1 tim).

*   **Sửa lỗi nút Start ở Main Menu (Mới cập nhật)**:
    - Biến `levelOneSceneName` trong component `MenuManager` ở scene `MainMenu.unity` trước đây bị nhập sai thành `"Level1"` (không có dấu cách) trong khi tên scene thực tế là `"Level 1"`. Điều này khiến việc click nút Start không hoạt động. Đã sửa lại thành `"Level 1"` chuẩn xác.

*   **Hiển thị số tim lên UI và Sửa Lỗi Lệch Tọa Độ HUD (Mới cập nhật)**:
    - Đã thêm đối tượng UI Text con `HeartText` hiển thị định dạng `❤ x [Số tim]` ở **bên trái** thanh máu `Healthbar` (không còn bị chồng đè như trước) trong cả 4 cảnh chơi (`Level 1`, `Level 2`, `Level 3`, `Boss`).
    - Cấu trúc thanh máu được nới rộng ra `688px` để chứa chữ số tim ở góc trái, đồng thời thanh máu thật (`HealthbarTotal`/`HealthbarCurrent`) được dịch sang phải `130px` bằng việc cài đặt `offsetMin.x = 130` (Stretch).
    - Cụm `ScreamMeter` được điều chỉnh dịch sang phải tại `X = 150` để gióng thẳng hàng dọc (align) một cách hoàn hảo với vạch bắt đầu của thanh máu thật phía trên.
    - Script `Healthbar.cs` tự động cập nhật số lượng tim thực tế mỗi khung hình thông qua liên kết này.
    - **Sửa lỗi HUD biến mất (Anchoring Fix)**: Trước đây, cả `Healthbar` và `ScreamMeter` bị anchor vào trung tâm `(0.5, 0.5)` của Canvas nhưng lại offset một khoảng cực lớn (`Y = 501.88` và `Y = 420.00`). Điều này khiến HUD bị văng ra khỏi màn hình (vượt quá cạnh trên) khi chơi ở bất kỳ độ phân giải nào nhỏ hơn 1080p (như 720p hoặc chế độ Free Aspect nhỏ trong Editor). Đã sửa đổi cấu trúc: anchor trực tiếp `Healthbar` và `ScreamMeter` vào **Góc trên - bên trái (Top-Left, 0, 1)** với padding lần lượt là `(20, -20)` và `(150, -110)`. Các child elements được chuyển sang chế độ Stretch giúp HUD luôn hiển thị đúng vị trí bất kể mọi độ phân giải hay tỷ lệ màn hình nào.

*   **Sửa lỗi Hồi vô tận và Chết Tức Thì trong Level 3 & Boss (Mới cập nhật)**:
    - **Lỗi iFrames sai Layer**: Trong `Health.cs`, hàm `Physics2D.IgnoreLayerCollision(10, 11, true)` sử dụng sai chỉ số index của Layer: `10` là `Enemy` và `11` là `Triggers`. Việc bỏ qua va chạm giữa `Enemy` và `Triggers` khiến Player (Layer `9`) vẫn nhận sát thương liên tục mỗi khung hình vật lý (physics frame) từ quái vật cận chiến hoặc bẫy khi đang trong trạng thái nhấp nháy bất tử, dẫn đến cạn máu trong tích tắc (nhìn giống như bị chết tức thì). Đã sửa lại thành `IgnoreLayerCollision(9, 10)` và `IgnoreLayerCollision(9, 11)` để Player (9) thực sự bất tử trước kẻ địch và cạm bẫy.
    - **Lỗi race condition LevelModeSetter**: Hàm cấu hình chế độ sát thương `SetBossLevel(isBossLevel)` của `LevelModeSetter.cs` trước đây chạy trong `Start()`, có khả năng chạy sau khi va chạm vật lý đầu tiên được tính toán ở frame đầu, khiến player bị dính cơ chế màn thường (1-hit death) dù đang ở màn boss. Đã chuyển toàn bộ thiết lập trong `LevelModeSetter.cs` sang `Awake()` để đảm bảo player luôn được chuyển đổi damageMode trước khi bất kỳ vụ va chạm nào xảy ra.

*   **Cơ chế Cửa chuyển phòng 1 chiều (One-Way Door) (Mới cập nhật)**:
    - Bổ sung biến `oneWay` và trạng thái `isCrossed` vào `Door.cs` để hỗ trợ khóa chuyển cảnh 1 chiều. Khi người chơi đi qua cửa từ `previousRoom` sang `nextRoom`, cửa sẽ tự động khóa lại (`isCrossed = true`). Nếu người chơi cố tình đi lùi lại phòng cũ, camera sẽ không chuyển hướng quay lại phòng 1 nữa (vẫn giữ nguyên góc nhìn phòng 2).
    - Cửa ngăn giữa Room 1 và Room 2 trong `Level 1.unity` (`/Level/Room1/Door`) đã được thiết lập `oneWay = true`.
    - Trạng thái `isCrossed` sẽ tự động reset về `false` khi người chơi chết (do cơ chế tải lại scene), đảm bảo khi hồi sinh lại ở checkpoint (nằm tại Room 1), người chơi vẫn có thể đi qua cửa để sang Room 2 bình thường.


## 11. Immediate TODO (làm theo thứ tự này)

1. ✅ Vertical camera transition — Door.cs giờ có enum DoorDirection (Left/Right/Up/Down),
   CameraController.cs track cả X and Y target. Slide dọc hoạt động cho cả jump up và fall down.
2. ✅ Scream Meter UI — ScreamMeterUI.cs đã fix cả 3 bug: bar hiển thị đúng khi Charging,
   fill theo MicrophoneCharger.ChargeLevel, gradient xanh→đỏ, shake/pulse khi > 80%.
3. ✅ Mic calibration settings — N/A (Đổi sang cơ chế Space Charging, không dùng mic nữa)
4. ✅ Liên kết các scene và thiết lập luật chơi hồi sinh/máu hoàn tất (MainMenu, Level 1, 2, 3, Boss).
5. ✅ Persistent save system — Đã xong. Lưu vị trí checkpoint, scene index, và maxHealth qua PlayerPrefs. MainMenu tự động hiện nút Continue nếu có save file.
6. ✅ Restart button bug in Pause Menu — Đã sửa đổi UIManager, SoundManager duplicate guard, dừng mic chính xác và reset máu tĩnh.
7. ✅ Level audit & fixes — LevelExit đã thêm vào Level 1→2→3, Build Settings đã có đủ 4 scene, Door.cs null-guard đã fix.
8. ✅ Boss HP UI & Scene integration — Đã liên kết slider BossHP, hỗ trợ TMPro, cài đặt Player Health damageMode = BossLevel, thêm SpawnPoint cho BossSpellCaster và sửa crash khi boss chết.
9. ✅ Boss Summoning Mechanics — Đã thêm script BossSummoner.cs tự động quét platform từ Grid/Platform tilemap để spawn cổng portal và triệu hồi MoonGolem và RangedEnemyHolder mỗi 30s.
10. ✅ RangedEnemy Two-Way Attack & Golem Remains Cleanup — Cập nhật `RangedEnemy.cs` dùng `OverlapCircle` và lật scale theo người chơi; cập nhật `Health.cs` tự động gọi hủy container xác quái sau 5 giây.
11. ✅ Boss Spell Hitbox Collision Fix — Chuyển đổi layer của `BossProjectile` sang `Triggers` (11) và cấu hình Collision Matrix để Layer `Default` (đạn player) bỏ qua Layer `Triggers`, giúp đạn bay xuyên qua chiêu thức của Boss mà vẫn đảm bảo Player nhận sát thương.
12. ✅ Thay đổi cơ chế nhảy dùng mic sang giữ phím Space để tích lực (hold-to-charge) trong PlayerMovement.cs, refactor MicrophoneCharger làm cầu nối cho UI.
13. ✅ Cải tiến bẫy màn Level 1: TrapRock bay thẳng vô tận; PaybackTrigger ở X=9.72 kích hoạt TrapRock 3 bay ngược ngang từ phải sang trái; Platform Room 2 sập đè chết player qua trigger local X=13.
14. ✅ Tách TippingRock 1–4 khỏi FallingRockTrap, sử dụng TippingRockTrap.cs riêng với cơ chế tự xoay ngẫu nhiên, rơi so le (delay 0.15–0.3s) qua TippingTrapTrigger, gây 1 HP damage và nằm yên vĩnh viễn (kinematic) khi chạm đất.
15. ✅ Khắc phục lỗi Player running animation đè lên jump animation bằng cách sửa ground-check dùng OverlapBox hẹp (80% collider width) dưới chân Player kết hợp giới hạn linearVelocity.y <= 0.1f.
16. ✅ Đổi layer của 16 child tile trong Level/Room2/Platform sang Ground để tránh kẹt animation Jump của Player khi đáp xuống.
17. ✅ Gộp 4 object TippingRock thành 1 khối trụ TippingPillar rơi đồng loạt, sử dụng TippingPillarTrap.cs riêng với hiệu ứng rung lắc trước khi sập.
18. ✅ Nâng cấp bẫy TippingPillar đổ sập xoay 90 độ quanh pivot đáy (đứng dọc sang nằm ngang đè xuống nền) bằng cách nhân bản Platform gốc (16 child tiles), thiết lập pivot lệch tâm cục bộ, và cấu hình các trigger kích hoạt.
19. ✅ Thêm cơ chế dịch chuyển 2 tấm FakeGround sang phải 3 đơn vị (X + 3) một cách mượt mà khi Player đi qua trigger `FakeGroundTrigger` tại Room 2.
20. ✅ Chuyển đổi sang chuyển cảnh camera tức thời (Instant Snap Room Transition) thay vì cuộn/slide mượt trong CameraController.cs.
21. ✅ Redesign Level 2: Chuyển sang trục leo núi dọc liên tục, camera follow mượt (VerticalFollow), platform effector one-way, bẫy crumbling platform (Topground), và cửa thoát đỉnh núi (Phase 1-5).
22. ✅ Đổi cơ chế camera VerticalFollow (Level 2) sang đi theo waypoint cố định nội suy theo độ cao Player, thêm Y-deadzone (1.5f), tăng smoothTime (0.8s) và giới hạn maxSpeed (15f) để lọc rung lắc nhảy hụt, hỗ trợ dịch chuyển 2 chiều trơn tru và thêm LevelExit tại đỉnh núi.
23. ✅ Level 3 Arena & Chasing AI — Thiết lập màn 3 làm đấu trường farm tim (2 đợt: 10 và 20 quái). Player ở damageMode = BossLevel (không chết tức thời), giới hạn độ cao HighJumpDeath được nới lên 32f. Quái vật đuổi theo người chơi, tự tránh va chạm đạn giữa các quái, mô phỏng trọng lực thủ công để rơi khỏi platform và triệt tiêu AI/Collider/Vận tốc khi chết để không chặn đạn hay di chuyển. Cổng dịch chuyển sau khi quét sạch 30 quái được đưa vào Build Settings dẫn thẳng tới màn Boss.
24. ✅ Tách biệt hitbox cận chiến và cự ly kích hoạt của Boss khi chuyển sang Phase 2 (enraged) bằng cách thêm các trường tùy chỉnh enraged (enragedAttackTriggerRange, enragedAttackOffset, enragedAttackRange) trong WeaponBoss.cs và NBoss.cs.
25. ✅ Cấu hình hệ thống triệu hồi của Boss trong BossSummoner.cs: phân loại các platform có Y <= 3 làm điểm spawn quái (vòng tròn tím) và các platform có Y >= 4 làm điểm spawn trái tim hồi máu (vòng tròn đỏ). Đồng thời tinh chỉnh hàm CheckOverlapAtPosition dùng OverlapBoxAll để bỏ qua va chạm với Player, Boss (MoonHerald) và các trigger (không phải enemy) giúp tránh lỗi platform dưới cùng bên trái bị khóa spawn do Player/Boss đứng gần.
26. ✅ Giảm tỷ lệ rơi trái tim (HealthCollectible) từ quái vật triệu hồi bởi Boss từ 60% xuống còn 45% trong BossSummoner.cs.
27. ✅ Cập nhật hàm Die() trong BossHealth.cs: chơi hoạt ảnh Death (bằng cách đặt tham số isDead = true trên Animator), tắt AI di chuyển (NBoss.isRunning = false), cố định Rigidbody2D (Kinematic) và tắt toàn bộ Collider trước khi chờ 1.0 giây mới hủy Boss. Sửa lỗi hoạt ảnh Death bị đông cứng bằng cách đặt thuộc tính canTransitionToSelf thành false cho AnyState -> Death transition trong Bringer Of Death.controller.
28. ✅ Đặt ngưỡng chuyển sang trạng thái Enraged (Phase 2) của Boss động bằng 60% của lượng máu tối đa ban đầu (maxHealth * 0.6f) thay vì hardcode 10 máu.
29. ✅ Nâng cấp thuật toán chọn platform trong BossSummoner.cs: chia vùng chọn làm 2 phần (bên trái X < 0 và bên phải X >= 0), ưu tiên spawn một quái vật ở bên trái (chắc chắn rơi vào platform dưới cùng bên trái) và một quái vật ở bên phải giúp phân phối quái đều khắp võ đài.
30. ✅ Audio Assignment — Gán 5 file âm thanh (BGM, BossBGM, HealthPickUpSound, HurtSound, PortalSound) vào scene/prefab tương ứng, bổ sung kiểm tra null và logic giữ nhạc phát liên tục (continuous) không ngắt quãng khi chuyển qua Level 1, 2, 3 trong SoundManager.cs.
31. ✅ Stats Tracking + Victory Canvas — Thêm hệ thống thống kê xuyên suốt game (GameStatsManager.cs) và màn hình kết quả khi boss chết (VictoryCanvas trong Boss.unity).




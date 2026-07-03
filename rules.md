# Earth Descend — Agent Rules

## Project
- Unity project root: DS/
- Game name: Earth Descend
- Always read DS/PROJECT_CONTEXT.md before starting any task

## After every completed task
- Update DS/PROJECT_CONTEXT.md
- Mark completed TODOs as ✅ in Section 11
- Add new discoveries to Section 10 (Known Quirks)
- NEVER delete Section 10 even if code looks wrong

## Code rules
+ Do NOT touch NBoss.cs / WeaponBoss.cs AI logic or the animation event
+   hookups inside the Boss prefab (Spell/Attack animation clips) — these
+   are fully working and configured by hand in the Unity Editor.
+ Physics2D Layer, Collider2D settings, and collision-matrix fixes on
+   Boss-spawned objects (spell/summon objects) ARE allowed when they
+   cause gameplay bugs (e.g. blocking player projectile hitboxes) —
+   just don't touch the AI/cast logic itself.
- Always use legacy Input manager (Input.GetKey, Input.GetAxis)
- Unity version: 6000.3.11f1 (Unity 6), URP 17.3.0

## When creating new scenes
- Copy structure from Level 1.unity as template
- Add new scene to Build Settings immediately
- Update Section 9 roadmap in PROJECT_CONTEXT.md

## IMPORTANT GAME RULES:
- NO checkpoints. Player dies → respawns at the very start of the game (not the level).
- Hearts are the global resource across the entire run.
- Traps (Spikes, Firetrap, enemies) = instant death + lose 1 heart.
- HealthCollectible can be placed as optional reward (path: Collectibles/HealthCollectibles).
- Design levels assuming the player will die many times — spacing and trap placement should feel fair but punishing.
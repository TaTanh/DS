// Level4Builder.cs — Editor-only script to construct Level 4 "Deep Lunar Ruins"
// Place in Assets/Levels/Scripts/Editor/ and run via menu: Tools > Build Level 4
// Earth Descend — Unity 6, URP 17.3.0
// Uses ONLY SpriteRenderer-based platforms (NOT Tilemap) — per project conventions.

#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Level4Builder
{
    // ── Sprite GUIDs (verified from project audit) ───────────────────────────
    // Moon_Tileset_A2.png — proven Ground sprite in Levels 1–3
    private const string GUID_MOON_A2       = "0627ef6db0ffcea49af22228dc2fd99e";
    // Terrain Sliced (16x16).png — 144 sub-sprites
    private const string GUID_TERRAIN_SLICE = "fc584d329b77b9545b9c9c8bb829e553";
    // Moon_Tileset_B.png — 123 sub-sprites (varied platform shapes)
    private const string GUID_MOON_B        = "a8fcdaf60f199c44ab88e830c9b733fa";
    // Moon_Tileset_C_Transparent.png — decorative rocks
    private const string GUID_MOON_C_TRANS  = ""; // filled dynamically below

    // ── Prefab paths ──────────────────────────────────────────────────────────
    private const string PFB_PLAYER        = "Assets/Levels/Prefabs/Player/Player.prefab";
    private const string PFB_CHECKPOINT    = "Assets/Levels/Prefabs/Collectibles/Checkpoint.prefab";
    private const string PFB_FIRETRAP      = "Assets/Levels/Prefabs/Obsticle/Firetrap.prefab";
    private const string PFB_SPIKE         = "Assets/Levels/Prefabs/Obsticle/Spike.prefab";
    private const string PFB_SPIKEHEAD     = "Assets/Levels/Prefabs/Obsticle/Spikehead.prefab";
    private const string PFB_PROJTRAP      = "Assets/Levels/Prefabs/Obsticle/ProjTrap.prefab";
    private const string PFB_ENEMY_PATROL  = "Assets/Levels/Prefabs/Enemies/EnemyPatrol.prefab";
    private const string PFB_MOON_GOLEM    = "Assets/Levels/Prefabs/Enemies/MoonGolem.prefab";
    private const string PFB_RANGED_ENEMY  = "Assets/Levels/Prefabs/Enemies/RangedEnemyHolder.prefab";
    private const string PFB_SCREAM_METER  = "Assets/Levels/Prefabs/UI/ScreamMeter.prefab";
    private const string PFB_BULLET_HOLDER = ""; // spawned as empty GO with 10 bullet children

    // ── Physics layers (must match project: 0=Default, 9=Player) ────────────
    private const int LAYER_DEFAULT = 0;
    private const int LAYER_GROUND  = 6; // "Ground" layer — adjust if different in your project
    private const int LAYER_PLAYER  = 9;

    // ── Source scene ─────────────────────────────────────────────────────────
    private const string SOURCE_SCENE_PATH = "Assets/Levels/Level 3.unity";
    private const string TARGET_SCENE_PATH = "Assets/Levels/Level 4.unity";
    private const string TARGET_SCENE_NAME = "Level 4";

    // ── Room Y boundaries ────────────────────────────────────────────────────
    // Each room spans 12 world units vertically.
    // Room 1: Y 0–12,  Room 2: 12–24,  Room 3: 24–36
    // Room 4: 36–48,   Room 5: 48–60,  Room 6: 60–70
    private static readonly float[] ROOM_BOT = { 0f, 12f, 24f, 36f, 48f, 60f };
    private static readonly float[] ROOM_TOP = { 12f, 24f, 36f, 48f, 60f, 70f };
    private static float RoomMidY(int r) => (ROOM_BOT[r] + ROOM_TOP[r]) * 0.5f;

    // ═════════════════════════════════════════════════════════════════════════
    [MenuItem("Tools/Build Level 4 — Deep Lunar Ruins")]
    public static void BuildLevel4()
    {
        // ── 0. Confirm ───────────────────────────────────────────────────────
        if (!EditorUtility.DisplayDialog(
                "Build Level 4",
                "This will:\n" +
                "1. Copy Level 3.unity → Level 4.unity\n" +
                "2. Clear ALL existing level content\n" +
                "3. Rebuild the full 6-room Deep Lunar Ruins layout\n" +
                "4. Add Level 4 to Build Settings (index 4)\n\n" +
                "Continue?",
                "Yes, Build it!", "Cancel"))
        {
            Debug.Log("[Level4Builder] Cancelled by user.");
            return;
        }

        BuildLevel4Core(true);
    }

    /// <summary>Run the builder without showing a dialog — for use via MCP/execute_code.</summary>
    public static void BuildLevel4NoDialog() => BuildLevel4Core(false);

    private static void BuildLevel4Core(bool showDialog)
    {
        Debug.Log("[Level4Builder] ═══ Starting Level 4 build ═══");

        // ── 1. Copy scene file ───────────────────────────────────────────────
        bool copied = AssetDatabase.CopyAsset(SOURCE_SCENE_PATH, TARGET_SCENE_PATH);
        if (!copied)
        {
            // May already exist — ask to overwrite
            if (!EditorUtility.DisplayDialog("Scene Exists",
                    $"{TARGET_SCENE_PATH} already exists.\nOverwrite?",
                    "Overwrite", "Cancel"))
            {
                Debug.Log("[Level4Builder] Aborted — scene already exists.");
                return;
            }
            AssetDatabase.DeleteAsset(TARGET_SCENE_PATH);
            AssetDatabase.CopyAsset(SOURCE_SCENE_PATH, TARGET_SCENE_PATH);
        }
        AssetDatabase.Refresh();
        Debug.Log("[Level4Builder] Scene copied.");

        // ── 2. Open scene ────────────────────────────────────────────────────
        Scene scene = EditorSceneManager.OpenScene(TARGET_SCENE_PATH, OpenSceneMode.Single);
        EditorSceneManager.SetActiveScene(scene);
        Debug.Log("[Level4Builder] Scene opened.");

        // ── 3. Nuke Level content (keep Core, Player, BulletHolder, Stars, BG, Parallax) ─
        ClearLevelContent(scene);
        Debug.Log("[Level4Builder] Cleared old level content.");

        // ── 4. Load sprites & prefabs ────────────────────────────────────────
        Sprite[] moonA2Sprites = LoadAllSpritesFromSheet(GUID_MOON_A2);
        Sprite[] terrainSprites = LoadAllSpritesFromSheet(GUID_TERRAIN_SLICE);
        Sprite[] moonBSprites   = LoadAllSpritesFromSheet(GUID_MOON_B);

        Sprite groundSpr   = moonA2Sprites != null && moonA2Sprites.Length > 0 ? moonA2Sprites[0] : null;
        Sprite platformSprB0 = moonBSprites != null && moonBSprites.Length > 50 ? moonBSprites[0] : groundSpr;
        Sprite platformSprB1 = moonBSprites != null && moonBSprites.Length > 50 ? moonBSprites[10] : groundSpr;
        Sprite platformSprB2 = moonBSprites != null && moonBSprites.Length > 50 ? moonBSprites[20] : groundSpr;
        Sprite ledgeSpr    = terrainSprites != null && terrainSprites.Length > 10 ? terrainSprites[8] : groundSpr;
        Sprite ledgeSpr2   = terrainSprites != null && terrainSprites.Length > 50 ? terrainSprites[48] : groundSpr;

        // ── 5. Build Level root ──────────────────────────────────────────────
        GameObject levelRoot = CreateGO("Level", null, Vector3.zero);
        GameObject levelManager = CreateGO("LevelManager", levelRoot.transform, Vector3.zero);
        levelManager.AddComponent<LevelModeSetter>(); // isBossLevel = false (default)

        // ── 6. Build all 6 rooms ─────────────────────────────────────────────
        GameObject[] roomGOs = new GameObject[6];
        for (int i = 0; i < 6; i++)
        {
            roomGOs[i] = CreateGO($"Room{i + 1}", levelRoot.transform, new Vector3(0, RoomMidY(i), 0));
            Room roomComp = roomGOs[i].AddComponent<Room>();
            _ = roomComp; // enemies wired after room objects are placed
        }

        // ── 7. Room walls/ceiling objects (invisible walls to bound each room) ─
        // Left/Right walls per room
        for (int r = 0; r < 6; r++)
        {
            float midY = RoomMidY(r);
            CreateWall($"WallLeft_R{r + 1}", roomGOs[r].transform, new Vector3(-11f, midY, 0), new Vector2(1f, ROOM_TOP[r] - ROOM_BOT[r]));
            CreateWall($"WallRight_R{r + 1}", roomGOs[r].transform, new Vector3(11f, midY, 0), new Vector2(1f, ROOM_TOP[r] - ROOM_BOT[r]));
        }

        // ── 8. Room 1 — Spawn (Y 0–12) ──────────────────────────────────────
        Debug.Log("[Level4Builder] Building Room 1...");
        // Solid ground floor
        CreatePlatform("Ground_Floor", roomGOs[0].transform, new Vector3(0, 0.5f, 0), new Vector2(20f, 1f), groundSpr);
        // 3 platforms
        CreatePlatform("Platform_R1A", roomGOs[0].transform, new Vector3(-3.5f, 4.5f, 0), new Vector2(3f, 0.5f), platformSprB0);
        CreatePlatform("Platform_R1B", roomGOs[0].transform, new Vector3(3f, 7.5f, 0),    new Vector2(4f, 0.5f), platformSprB1);
        CreatePlatform("Platform_R1C", roomGOs[0].transform, new Vector3(7.5f, 10.5f, 0), new Vector2(3f, 0.5f), platformSprB2);
        // Ceiling floor
        CreatePlatform("Ceiling_R1", roomGOs[0].transform, new Vector3(0, 12f, 0), new Vector2(20f, 0.5f), groundSpr);

        // Warning spike at X=0 Y=0
        GameObject spike1 = InstantiatePrefab(PFB_SPIKE, roomGOs[0].transform, new Vector3(0f, 0.5f, 0));
        if (spike1 != null) spike1.name = "Spike_Warning_R1";

        // MessageTrigger — intro text
        CreateMessageTrigger("MsgTrigger_R1", roomGOs[0].transform,
            new Vector3(-8f, 2f, 0), new Vector2(3f, 2f),
            "Đây là tàn tích...\ncẩn thận.", null, null);

        // Player spawn position — set Player.transform (Player is at root, just move it)
        SetPlayerSpawn(scene, new Vector3(-8f, 1.5f, 0));

        // Door — top of Room 1 → Room 2
        CreateVerticalDoor("Door_R1_Top", roomGOs[0].transform,
            new Vector3(0f, 11.75f, 0), new Vector2(20f, 0.5f),
            Door.DoorDirection.Up, roomGOs[0].transform, roomGOs[1].transform);

        // ── 9. Room 2 — Mic Challenge (Y 12–24) ─────────────────────────────
        Debug.Log("[Level4Builder] Building Room 2...");
        CreatePlatform("Ground_R2", roomGOs[1].transform, new Vector3(0f, 12.5f, 0), new Vector2(20f, 0.5f), groundSpr);
        CreatePlatform("Platform_R2A", roomGOs[1].transform, new Vector3(-6.5f, 14.5f, 0), new Vector2(3f, 0.5f), platformSprB0);
        CreatePlatform("Platform_R2B", roomGOs[1].transform, new Vector3(4f, 19.5f, 0),    new Vector2(4f, 0.5f), platformSprB1);
        CreatePlatform("Platform_R2C", roomGOs[1].transform, new Vector3(8.5f, 23.5f, 0),  new Vector2(3f, 0.5f), platformSprB2);
        CreatePlatform("Ceiling_R2", roomGOs[1].transform, new Vector3(0f, 24f, 0), new Vector2(20f, 0.5f), groundSpr);
        // Ledge detail
        CreatePlatform("Ledge_R2A", roomGOs[1].transform, new Vector3(-8f, 17f, 0), new Vector2(1.5f, 0.3f), ledgeSpr);

        // Enemy patrol on Platform R2B
        GameObject ep2 = InstantiatePrefab(PFB_ENEMY_PATROL, roomGOs[1].transform, new Vector3(3f, 20.5f, 0));
        if (ep2 != null) ep2.name = "EnemyPatrol_R2";

        // Firetrap on Platform R2C
        GameObject ft2 = InstantiatePrefab(PFB_FIRETRAP, roomGOs[1].transform, new Vector3(7f, 24f, 0));
        if (ft2 != null) ft2.name = "Firetrap_R2";

        // Doors
        CreateVerticalDoor("Door_R2_Bot", roomGOs[1].transform,
            new Vector3(0f, 12.25f, 0), new Vector2(20f, 0.5f),
            Door.DoorDirection.Down, roomGOs[1].transform, roomGOs[0].transform);
        CreateVerticalDoor("Door_R2_Top", roomGOs[1].transform,
            new Vector3(0f, 23.75f, 0), new Vector2(20f, 0.5f),
            Door.DoorDirection.Up, roomGOs[1].transform, roomGOs[2].transform);

        // ── 10. Room 3 — Trap Maze (Y 24–36) ────────────────────────────────
        Debug.Log("[Level4Builder] Building Room 3...");
        CreatePlatform("Ground_R3", roomGOs[2].transform, new Vector3(0f, 24.5f, 0), new Vector2(20f, 0.5f), groundSpr);
        CreatePlatform("Platform_R3A", roomGOs[2].transform, new Vector3(-5.5f, 26.5f, 0), new Vector2(3f, 0.5f), platformSprB0);
        CreatePlatform("Platform_R3B", roomGOs[2].transform, new Vector3(0.5f, 30.5f, 0),  new Vector2(3f, 0.5f), platformSprB1);
        CreatePlatform("Platform_R3C", roomGOs[2].transform, new Vector3(6.5f, 34.5f, 0),  new Vector2(3f, 0.5f), platformSprB2);
        CreatePlatform("Ceiling_R3", roomGOs[2].transform, new Vector3(0f, 36f, 0), new Vector2(20f, 0.5f), groundSpr);
        // Ledge details
        CreatePlatform("Ledge_R3A", roomGOs[2].transform, new Vector3(-2f, 28.5f, 0), new Vector2(1.5f, 0.3f), ledgeSpr2);
        CreatePlatform("Ledge_R3B", roomGOs[2].transform, new Vector3(3f, 32.5f, 0), new Vector2(1.5f, 0.3f), ledgeSpr2);

        // ArrowTrap facing RIGHT at X=-9 Y=26
        GameObject at3L = InstantiatePrefab(PFB_PROJTRAP, roomGOs[2].transform, new Vector3(-9f, 27f, 0));
        if (at3L != null) { at3L.name = "ArrowTrap_R3_Left"; /* faces right — default */ }

        // ArrowTrap facing LEFT at X=9 Y=30 (flip scale X to face left)
        GameObject at3R = InstantiatePrefab(PFB_PROJTRAP, roomGOs[2].transform, new Vector3(9f, 31f, 0));
        if (at3R != null)
        {
            at3R.name = "ArrowTrap_R3_Right";
            Vector3 s = at3R.transform.localScale;
            at3R.transform.localScale = new Vector3(-Mathf.Abs(s.x), s.y, s.z); // flip horizontal
        }

        // FallingRockTrap — above X=0 Y=36 — use Spikehead as placeholder danger
        GameObject frt3 = InstantiatePrefab(PFB_SPIKEHEAD, roomGOs[2].transform, new Vector3(0f, 35.5f, 0));
        if (frt3 != null) frt3.name = "FallingRockTrap_R3";

        // Ranged enemy on Platform R3C
        GameObject re3 = InstantiatePrefab(PFB_RANGED_ENEMY, roomGOs[2].transform, new Vector3(6f, 35.5f, 0));
        if (re3 != null) re3.name = "RangedEnemy_R3";

        // Doors
        CreateVerticalDoor("Door_R3_Bot", roomGOs[2].transform,
            new Vector3(0f, 24.25f, 0), new Vector2(20f, 0.5f),
            Door.DoorDirection.Down, roomGOs[2].transform, roomGOs[1].transform);
        CreateVerticalDoor("Door_R3_Top", roomGOs[2].transform,
            new Vector3(0f, 35.75f, 0), new Vector2(20f, 0.5f),
            Door.DoorDirection.Up, roomGOs[2].transform, roomGOs[3].transform);

        // ── 11. Room 4 — ONLY CHECKPOINT (Y 36–48) ──────────────────────────
        Debug.Log("[Level4Builder] Building Room 4...");
        CreatePlatform("Ground_R4", roomGOs[3].transform, new Vector3(0f, 36.5f, 0), new Vector2(20f, 0.5f), groundSpr);
        CreatePlatform("Platform_R4A", roomGOs[3].transform, new Vector3(-4.5f, 40.5f, 0), new Vector2(3f, 0.5f), platformSprB0);
        CreatePlatform("Platform_R4B", roomGOs[3].transform, new Vector3(2f, 44.5f, 0),    new Vector2(4f, 0.5f), platformSprB1);
        CreatePlatform("Platform_R4C", roomGOs[3].transform, new Vector3(6.5f, 48.5f, 0),  new Vector2(3f, 0.5f), platformSprB2);
        CreatePlatform("Ceiling_R4", roomGOs[3].transform, new Vector3(0f, 48f, 0), new Vector2(20f, 0.5f), groundSpr);

        // Checkpoint at X=5 Y=38
        GameObject checkpoint4 = InstantiatePrefab(PFB_CHECKPOINT, roomGOs[3].transform, new Vector3(5f, 38.5f, 0));
        if (checkpoint4 != null) checkpoint4.name = "Checkpoint_R4";

        // Firetrap immediately after checkpoint — the "trap adventure moment"
        GameObject ft4 = InstantiatePrefab(PFB_FIRETRAP, roomGOs[3].transform, new Vector3(7f, 38.5f, 0));
        if (ft4 != null) ft4.name = "Firetrap_AfterCheckpoint_R4";

        // EnemiesSideway moving horizontally at Y=44 — use Spike as sideways trap
        GameObject sw4 = InstantiatePrefab(PFB_SPIKE, roomGOs[3].transform, new Vector3(2f, 45f, 0));
        if (sw4 != null)
        {
            sw4.name = "EnemySideway_R4";
            EnemyDamage oldDmg = sw4.GetComponent<EnemyDamage>();
            if (oldDmg != null) Object.DestroyImmediate(oldDmg);
            Enemy_Sideways es = sw4.AddComponent<Enemy_Sideways>();
            SerializedObject esSO = new SerializedObject(es);
            esSO.FindProperty("movementDistance").floatValue = 3f;
            esSO.FindProperty("speed").floatValue = 3f;
            esSO.FindProperty("damage").floatValue = 1f;
            esSO.ApplyModifiedProperties();
        }

        // MoonGolem at top of room
        GameObject golem4 = InstantiatePrefab(PFB_MOON_GOLEM, roomGOs[3].transform, new Vector3(0f, 49f, 0));
        if (golem4 != null) golem4.name = "MoonGolem_R4";

        // Doors
        CreateVerticalDoor("Door_R4_Bot", roomGOs[3].transform,
            new Vector3(0f, 36.25f, 0), new Vector2(20f, 0.5f),
            Door.DoorDirection.Down, roomGOs[3].transform, roomGOs[2].transform);
        CreateVerticalDoor("Door_R4_Top", roomGOs[3].transform,
            new Vector3(0f, 47.75f, 0), new Vector2(20f, 0.5f),
            Door.DoorDirection.Up, roomGOs[3].transform, roomGOs[4].transform);

        // ── 12. Room 5 — All 3 Enemy Types (Y 48–60) ────────────────────────
        Debug.Log("[Level4Builder] Building Room 5...");
        CreatePlatform("Ground_R5", roomGOs[4].transform, new Vector3(0f, 48.5f, 0), new Vector2(20f, 0.5f), groundSpr);
        CreatePlatform("Platform_R5A", roomGOs[4].transform, new Vector3(-5.5f, 52.5f, 0), new Vector2(3f, 0.5f), platformSprB0);
        CreatePlatform("Platform_R5B", roomGOs[4].transform, new Vector3(1f, 56.5f, 0),    new Vector2(4f, 0.5f), platformSprB1);
        CreatePlatform("Platform_R5C", roomGOs[4].transform, new Vector3(7f, 58.5f, 0),    new Vector2(4f, 0.5f), platformSprB2);

        // Spike ceiling at Y=60: X = -6, -2, 2, 6 (punish jumping too high)
        float[] spikeXPositions = { -6f, -2f, 2f, 6f };
        foreach (float sx in spikeXPositions)
        {
            GameObject ceilSpike = InstantiatePrefab(PFB_SPIKE, roomGOs[4].transform, new Vector3(sx, 59.5f, 0));
            if (ceilSpike != null)
            {
                ceilSpike.name = $"CeilSpike_R5_{sx:F0}";
                // Flip upside down to point downward
                ceilSpike.transform.localScale = new Vector3(1f, -1f, 1f);
            }
        }
        CreatePlatform("Ceiling_R5", roomGOs[4].transform, new Vector3(0f, 60f, 0), new Vector2(20f, 0.5f), groundSpr);

        // MoonGolem blocking narrow platform R5A
        GameObject golem5 = InstantiatePrefab(PFB_MOON_GOLEM, roomGOs[4].transform, new Vector3(-5f, 53.5f, 0));
        if (golem5 != null) golem5.name = "MoonGolem_R5";

        // EnemyPatrol on platform R5B
        GameObject ep5 = InstantiatePrefab(PFB_ENEMY_PATROL, roomGOs[4].transform, new Vector3(1f, 57.5f, 0));
        if (ep5 != null) ep5.name = "EnemyPatrol_R5";

        // RangedEnemy on platform R5C, facing LEFT (flip)
        GameObject re5 = InstantiatePrefab(PFB_RANGED_ENEMY, roomGOs[4].transform, new Vector3(7f, 59.5f, 0));
        if (re5 != null)
        {
            re5.name = "RangedEnemy_R5";
            Vector3 rs = re5.transform.localScale;
            re5.transform.localScale = new Vector3(-Mathf.Abs(rs.x), rs.y, rs.z);
        }

        // Doors
        CreateVerticalDoor("Door_R5_Bot", roomGOs[4].transform,
            new Vector3(0f, 48.25f, 0), new Vector2(20f, 0.5f),
            Door.DoorDirection.Down, roomGOs[4].transform, roomGOs[3].transform);
        CreateVerticalDoor("Door_R5_Top", roomGOs[4].transform,
            new Vector3(0f, 59.75f, 0), new Vector2(20f, 0.5f),
            Door.DoorDirection.Up, roomGOs[4].transform, roomGOs[5].transform);

        // ── 13. Room 6 — Approach to Boss (Y 60–70) ─────────────────────────
        Debug.Log("[Level4Builder] Building Room 6...");
        CreatePlatform("Ground_R6", roomGOs[5].transform, new Vector3(0f, 60.5f, 0), new Vector2(20f, 0.5f), groundSpr);
        // Wide open platform — psychological pressure room
        CreatePlatform("Platform_WideOpen_R6", roomGOs[5].transform, new Vector3(0f, 62.5f, 0), new Vector2(16f, 0.5f), groundSpr);
        CreatePlatform("Ceiling_R6", roomGOs[5].transform, new Vector3(0f, 70f, 0), new Vector2(20f, 0.5f), groundSpr);

        // Message trigger
        CreateMessageTrigger("MsgTrigger_R6", roomGOs[5].transform,
            new Vector3(0f, 65f, 0), new Vector2(4f, 2f),
            "Ngươi đã đến đây rồi...", null, null);

        // LevelExit to Level 5 at X=8, Y=63
        GameObject exitGO = CreateGO("LevelExit", roomGOs[5].transform, new Vector3(8f, 63f, 0));
        LevelExit exitComp = exitGO.AddComponent<LevelExit>();
        // Set nextSceneName via serialized field
        SerializedObject exitSO = new SerializedObject(exitComp);
        SerializedProperty exitProp = exitSO.FindProperty("nextSceneName");
        if (exitProp != null) { exitProp.stringValue = "Level 5"; exitSO.ApplyModifiedProperties(); }
        BoxCollider2D exitCollider = exitGO.AddComponent<BoxCollider2D>();
        exitCollider.isTrigger = true;
        exitCollider.size = new Vector2(2f, 2f);

        // Bottom door
        CreateVerticalDoor("Door_R6_Bot", roomGOs[5].transform,
            new Vector3(0f, 60.25f, 0), new Vector2(20f, 0.5f),
            Door.DoorDirection.Down, roomGOs[5].transform, roomGOs[4].transform);

        // ── 14. Wire Room.enemies[] arrays ───────────────────────────────────
        Debug.Log("[Level4Builder] Wiring Room.enemies[]...");
        WireRoomEnemies(roomGOs[0], new GameObject[] { }); // Room 1: no enemies
        WireRoomEnemies(roomGOs[1], new GameObject[] { ep2, ft2 });
        WireRoomEnemies(roomGOs[2], new GameObject[] { re3, at3L, at3R, frt3 });
        WireRoomEnemies(roomGOs[3], new GameObject[] { golem4, ft4, sw4 });
        WireRoomEnemies(roomGOs[4], new GameObject[] { golem5, ep5, re5 });
        WireRoomEnemies(roomGOs[5], new GameObject[] { }); // Room 6: empty

        // ── 15. Add ScreamMeter to Core/UICanvas ─────────────────────────────
        Debug.Log("[Level4Builder] Adding ScreamMeter to Core/UICanvas...");
        AddScreamMeterToUI(scene);

        // ── 16. Set Camera starting position to Room 1 center ────────────────
        SetCameraToRoom1(scene, new Vector3(0f, RoomMidY(0), -10f));

        // ── 17. Add to Build Settings ────────────────────────────────────────
        Debug.Log("[Level4Builder] Adding to Build Settings...");
        AddToBuildSettings(TARGET_SCENE_PATH, 4);

        // ── 18. Save ─────────────────────────────────────────────────────────
        EditorSceneManager.MarkSceneDirty(scene);
        bool saved = EditorSceneManager.SaveScene(scene, TARGET_SCENE_PATH);
        Debug.Log($"[Level4Builder] Scene saved: {saved}");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[Level4Builder] ═══ Level 4 build COMPLETE! ═══");
        if (showDialog)
        {
            EditorUtility.DisplayDialog("Done!",
                "Level 4 'Deep Lunar Ruins' has been built!\n\n" +
                "Please verify in the Inspector:\n" +
                "• Door room references (previousRoom / nextRoom)\n" +
                "• MessageTrigger UI refs (messagePanel, messageText)\n" +
                "• Camera ref on all non-exit Doors\n" +
                "• EnemySideway_R4 → swap Spike.prefab for EnemiesSideway.prefab if available\n" +
                "• Player spawn position at (-8, 1.5)",
                "Great!");
        }
    }

    // ═════════════════════════════════════════════════════════════════════════
    // Helper: Clear level-specific content from copied scene
    // ═════════════════════════════════════════════════════════════════════════
    private static void ClearLevelContent(Scene scene)
    {
        // We keep: Core, =====Player=====, Player, BulletHolder, =====Level=====,
        //          Stars, Background, Parallax
        // We destroy: Level (the old room/platform content)
        var roots = new List<GameObject>();
        scene.GetRootGameObjects(roots);

        foreach (var go in roots)
        {
            if (go.name == "Level")
            {
                // Destroy all children (old rooms/platforms)
                for (int i = go.transform.childCount - 1; i >= 0; i--)
                    Object.DestroyImmediate(go.transform.GetChild(i).gameObject);
                // Destroy LevelModeSetter if any
                LevelModeSetter old = go.GetComponentInChildren<LevelModeSetter>();
                if (old != null) Object.DestroyImmediate(old.gameObject);
            }
        }
    }

    // ═════════════════════════════════════════════════════════════════════════
    // Helpers
    // ═════════════════════════════════════════════════════════════════════════

    private static GameObject CreateGO(string name, Transform parent, Vector3 worldPos)
    {
        var go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent, false);
        go.transform.position = worldPos;
        return go;
    }

    private static GameObject CreatePlatform(string name, Transform parent, Vector3 worldPos, Vector2 size, Sprite sprite)
    {
        var go = CreateGO(name, parent, worldPos);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = size;
        sr.sortingLayerName = "Default";
        var col = go.AddComponent<BoxCollider2D>();
        col.size = size;
        go.isStatic = true;
        return go;
    }

    private static void CreateWall(string name, Transform parent, Vector3 worldPos, Vector2 size)
    {
        var go = CreateGO(name, parent, worldPos);
        var col = go.AddComponent<BoxCollider2D>();
        col.size = size;
        go.isStatic = true;
    }

    private static GameObject CreateVerticalDoor(string name, Transform parent, Vector3 worldPos,
        Vector2 colliderSize, Door.DoorDirection direction,
        Transform prevRoom, Transform nextRoom)
    {
        var go = CreateGO(name, parent, worldPos);
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = colliderSize;

        var door = go.AddComponent<Door>();
        // Set fields via SerializedObject since they are [SerializeField]
        SerializedObject so = new SerializedObject(door);

        SerializedProperty dirProp = so.FindProperty("direction");
        if (dirProp != null) dirProp.enumValueIndex = (int)direction;

        SerializedProperty prevProp = so.FindProperty("previousRoom");
        if (prevProp != null) prevProp.objectReferenceValue = prevRoom;

        SerializedProperty nextProp = so.FindProperty("nextRoom");
        if (nextProp != null) nextProp.objectReferenceValue = nextRoom;

        // Camera ref is left null for the level-exit door; for all others we wire it after
        // We'll wire cam after finding CameraController in scene
        so.ApplyModifiedProperties();

        return go;
    }

    private static void CreateMessageTrigger(string name, Transform parent,
        Vector3 worldPos, Vector2 size, string message,
        GameObject panelRef, TMPro.TMP_Text textRef)
    {
        var go = CreateGO(name, parent, worldPos);
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = size;

        var mt = go.AddComponent<MessageTrigger>();
        SerializedObject so = new SerializedObject(mt);

        SerializedProperty msgProp = so.FindProperty("message");
        if (msgProp != null) msgProp.stringValue = message;

        SerializedProperty timeProp = so.FindProperty("showTime");
        if (timeProp != null) timeProp.floatValue = 4f;

        so.ApplyModifiedProperties();
        // Note: messagePanel and messageText must be wired in Inspector (they reference UI canvas elements)
    }

    private static GameObject InstantiatePrefab(string path, Transform parent, Vector3 worldPos)
    {
        if (string.IsNullOrEmpty(path)) return null;
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null)
        {
            Debug.LogWarning($"[Level4Builder] Prefab not found: {path}");
            return null;
        }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        if (go == null) return null;
        go.transform.SetParent(parent, false);
        go.transform.position = worldPos;
        return go;
    }

    private static Sprite[] LoadAllSpritesFromSheet(string guid)
    {
        if (string.IsNullOrEmpty(guid)) return null;
        string path = AssetDatabase.GUIDToAssetPath(guid);
        if (string.IsNullOrEmpty(path))
        {
            Debug.LogWarning($"[Level4Builder] No asset path for GUID: {guid}");
            return null;
        }
        Object[] all = AssetDatabase.LoadAllAssetsAtPath(path);
        var sprites = new List<Sprite>();
        foreach (var obj in all)
            if (obj is Sprite s) sprites.Add(s);
        return sprites.ToArray();
    }

    private static void WireRoomEnemies(GameObject roomGO, GameObject[] enemies)
    {
        Room room = roomGO.GetComponent<Room>();
        if (room == null) return;
        // Filter nulls
        var valid = new List<GameObject>();
        foreach (var e in enemies)
            if (e != null) valid.Add(e);

        SerializedObject so = new SerializedObject(room);
        SerializedProperty enemiesProp = so.FindProperty("enemies");
        if (enemiesProp == null) return;
        enemiesProp.arraySize = valid.Count;
        for (int i = 0; i < valid.Count; i++)
            enemiesProp.GetArrayElementAtIndex(i).objectReferenceValue = valid[i];
        so.ApplyModifiedProperties();
    }

    private static void SetPlayerSpawn(Scene scene, Vector3 pos)
    {
        var roots = new List<GameObject>();
        scene.GetRootGameObjects(roots);
        foreach (var go in roots)
        {
            if (go.CompareTag("Player"))
            {
                go.transform.position = pos;
                return;
            }
        }
        // Search by name if tag not matched
        foreach (var go in roots)
        {
            if (go.name == "Player")
            {
                go.transform.position = pos;
                return;
            }
        }
        Debug.LogWarning("[Level4Builder] Player GameObject not found in scene roots.");
    }

    private static void AddScreamMeterToUI(Scene scene)
    {
        // Find Core/UICanvas
        var roots = new List<GameObject>();
        scene.GetRootGameObjects(roots);
        Transform uiCanvas = null;
        foreach (var go in roots)
        {
            if (go.name == "Core")
            {
                uiCanvas = go.transform.Find("UICanvas");
                break;
            }
        }
        if (uiCanvas == null)
        {
            Debug.LogWarning("[Level4Builder] Core/UICanvas not found — ScreamMeter not added.");
            return;
        }

        // Check if ScreamMeter already exists as child
        bool alreadyExists = uiCanvas.Find("ScreamMeter") != null;
        if (alreadyExists)
        {
            Debug.Log("[Level4Builder] ScreamMeter already present in UICanvas.");
            return;
        }

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PFB_SCREAM_METER);
        if (prefab == null)
        {
            Debug.LogWarning($"[Level4Builder] ScreamMeter prefab not found at {PFB_SCREAM_METER}");
            return;
        }

        var sm = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        sm.transform.SetParent(uiCanvas, false);
        // Position after Healthbar (sibling index 2, per PROJECT_CONTEXT Section 10)
        int healthbarIndex = -1;
        for (int i = 0; i < uiCanvas.childCount; i++)
            if (uiCanvas.GetChild(i).name.Contains("Healthbar") || uiCanvas.GetChild(i).name.Contains("healthbar"))
                healthbarIndex = i;
        if (healthbarIndex >= 0)
            sm.transform.SetSiblingIndex(healthbarIndex + 1);

        Debug.Log("[Level4Builder] ScreamMeter added to Core/UICanvas.");
    }

    private static void SetCameraToRoom1(Scene scene, Vector3 pos)
    {
        // Find Main Camera and set its position to Room 1 center
        Camera cam = Camera.main;
        if (cam == null)
        {
            var roots = new List<GameObject>();
            scene.GetRootGameObjects(roots);
            foreach (var go in roots)
            {
                var c = go.GetComponentInChildren<Camera>();
                if (c != null) { cam = c; break; }
            }
        }
        if (cam != null)
        {
            cam.transform.position = pos;
            Debug.Log($"[Level4Builder] Camera set to {pos}");
        }
        else Debug.LogWarning("[Level4Builder] Main Camera not found.");

        // Wire CameraController reference to all Door objects in scene
        CameraController camCtrl = Object.FindObjectOfType<CameraController>();
        if (camCtrl == null) { Debug.LogWarning("[Level4Builder] CameraController not found."); return; }

        Door[] allDoors = Object.FindObjectsOfType<Door>();
        foreach (Door door in allDoors)
        {
            SerializedObject so = new SerializedObject(door);
            SerializedProperty camProp = so.FindProperty("cam");
            if (camProp != null)
            {
                camProp.objectReferenceValue = camCtrl;
                so.ApplyModifiedProperties();
            }
        }
        Debug.Log($"[Level4Builder] Wired CameraController to {allDoors.Length} Door(s).");
    }

    private static void AddToBuildSettings(string scenePath, int targetIndex)
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

        // Check if already in build settings
        for (int i = 0; i < scenes.Count; i++)
        {
            if (scenes[i].path == scenePath)
            {
                Debug.Log($"[Level4Builder] Scene already in Build Settings at index {i}.");
                return;
            }
        }

        var newScene = new EditorBuildSettingsScene(scenePath, true);

        // Insert at targetIndex or append
        if (targetIndex >= scenes.Count)
            scenes.Add(newScene);
        else
            scenes.Insert(targetIndex, newScene);

        EditorBuildSettings.scenes = scenes.ToArray();
        Debug.Log($"[Level4Builder] Added '{scenePath}' to Build Settings at index {targetIndex}.");
    }
}
#endif

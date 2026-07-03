#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public static class LevelSpawner
{
    private const string GROUND_PREFAB_PATH = "Assets/Levels/Prefabs/Obsticle/Ground.prefab";
    private const string SPIKES_PREFAB_PATH_1 = "Assets/Levels/Prefabs/Obsticle/Spikes.prefab";
    private const string SPIKES_PREFAB_PATH_2 = "Assets/Levels/Prefabs/Obsticle/Spike.prefab";
    private const string FIRETRAP_PREFAB_PATH = "Assets/Levels/Prefabs/Obsticle/Firetrap.prefab";
    private const string HEALTH_PREFAB_PATH_1 = "Assets/Levels/Prefabs/Collectibles/HealthCollectibles.prefab";
    private const string HEALTH_PREFAB_PATH_2 = "Assets/Levels/Prefabs/Collectibles/HealthCollectible.prefab";

    private const string TEMPLATE_SCENE_PATH = "Assets/Levels/Level 1.unity";
    private const string LEVEL5_SCENE_PATH = "Assets/Levels/Level 5.unity";

    // Spawns layout in the currently open scene under Level/Room1
    [MenuItem("Tools/Spawn Layout in Current Scene")]
    public static void SpawnInCurrentScene()
    {
        GameObject room1 = GameObject.Find("Level/Room1");
        if (room1 == null) room1 = GameObject.Find("Room1");

        if (room1 == null)
        {
            Debug.LogError("[LevelSpawner] Room1 GameObject not found in the current scene!");
            return;
        }

        EnsureGroundPrefabExists();
        SpawnLayoutUnderRoom(room1);
        
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
    }

    // Creates Level 5 scene, cleans it up, and spawns the layout (no dialogs to prevent thread blocking)
    [MenuItem("Tools/Build Level 5 (JSON Layout)")]
    public static void BuildLevel5()
    {
        Debug.Log("[LevelSpawner] Starting Level 5 build...");

        // 1. Copy Level 1.unity -> Level 5.unity (automatically overwrite)
        if (File.Exists(LEVEL5_SCENE_PATH))
        {
            AssetDatabase.DeleteAsset(LEVEL5_SCENE_PATH);
        }
        AssetDatabase.CopyAsset(TEMPLATE_SCENE_PATH, LEVEL5_SCENE_PATH);
        AssetDatabase.Refresh();

        // 2. Open Level 5.unity
        Scene scene = EditorSceneManager.OpenScene(LEVEL5_SCENE_PATH, OpenSceneMode.Single);
        EditorSceneManager.SetActiveScene(scene);

        // 3. Ensure Ground prefab exists
        EnsureGroundPrefabExists();

        // 4. Find Level root
        GameObject levelRoot = GameObject.Find("Level");
        if (levelRoot == null)
        {
            Debug.LogError("[LevelSpawner] Level root not found in template!");
            return;
        }

        // 5. Clean up Room2 (delete it since we only have 1 room for Level 5)
        Transform room2Trans = levelRoot.transform.Find("Room2");
        if (room2Trans != null)
        {
            Object.DestroyImmediate(room2Trans.gameObject);
        }

        // 6. Clean up Room1's old gameplay contents (keep walls, door, etc. but clean them up)
        Transform room1Trans = levelRoot.transform.Find("Room1");
        if (room1Trans == null)
        {
            Debug.LogError("[LevelSpawner] Room1 not found under Level!");
            return;
        }

        // Destroy old platform objects (any that are not WallLeft/WallRight/Ceiling)
        List<GameObject> toDestroy = new List<GameObject>();
        for (int i = 0; i < room1Trans.childCount; i++)
        {
            GameObject child = room1Trans.GetChild(i).gameObject;
            string cName = child.name.ToLower();
            if (cName.Contains("wall") || cName.Contains("ceiling") || cName.Contains("door"))
            {
                // Keep these bounds
                continue;
            }
            toDestroy.Add(child);
        }
        foreach (var go in toDestroy)
        {
            Object.DestroyImmediate(go);
        }

        // Configure the exit door in Room1 to be a LevelExit to MainMenu
        Transform doorTrans = room1Trans.Find("Door");
        if (doorTrans == null) doorTrans = room1Trans.Find("Door_R1_Top");
        if (doorTrans != null)
        {
            // Remove the Door script and replace with LevelExit
            Door doorComp = doorTrans.GetComponent<Door>();
            if (doorComp != null) Object.DestroyImmediate(doorComp);

            LevelExit exitComp = doorTrans.gameObject.AddComponent<LevelExit>();
            SerializedObject exitSO = new SerializedObject(exitComp);
            exitSO.FindProperty("nextSceneName").stringValue = "MainMenu";
            exitSO.ApplyModifiedProperties();

            // Set size and trigger
            BoxCollider2D exitCol = doorTrans.GetComponent<BoxCollider2D>();
            if (exitCol != null)
            {
                exitCol.isTrigger = true;
                exitCol.size = new Vector2(1f, 3f);
            }
            doorTrans.name = "LevelExit";
        }

        // 7. Spawn the JSON layout in Room1
        SpawnLayoutUnderRoom(room1Trans.gameObject);

        // 8. Place Player at start of Room 1
        // Bottom-left of Room 1 is (-10, -6) relative to Room 1 (0, -2.04).
        // Let's place player at room coordinate (1, 1) -> local (-9, -4).
        Vector3 playerPos = room1Trans.position + new Vector3(-9f, -4f, 0f);
        SetPlayerSpawn(scene, playerPos);

        // 9. Set Camera to Room 1 center (0, -2.04, -10)
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0f, -2.04f, -10f);
        }

        // 10. Add to Build Settings
        AddToBuildSettings(LEVEL5_SCENE_PATH, 5);

        // 11. Save scene
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, LEVEL5_SCENE_PATH);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[LevelSpawner] Level 5 built successfully!");
    }

    private static void EnsureGroundPrefabExists()
    {
        GameObject groundPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(GROUND_PREFAB_PATH);
        if (groundPrefab == null)
        {
            GameObject tempGO = new GameObject("Ground_Tile_Template");
            SpriteRenderer sr = tempGO.AddComponent<SpriteRenderer>();
            string spritePath = "Assets/Levels/Sprites/Background/Moonbase/Moonbase/use/Moon_Tileset_A2.png";
            Sprite groundSprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            if (groundSprite == null)
            {
                Object[] allAssets = AssetDatabase.LoadAllAssetsAtPath(spritePath);
                foreach (var asset in allAssets)
                {
                    if (asset is Sprite s)
                    {
                        groundSprite = s;
                        break;
                    }
                }
            }
            if (groundSprite != null)
            {
                sr.sprite = groundSprite;
            }
            sr.drawMode = SpriteDrawMode.Tiled; // Ensure Tiled mode for seamless tiling
            sr.sortingLayerName = "Ground";
            sr.sortingOrder = 0;

            BoxCollider2D col = tempGO.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1f, 1f);
            
            int groundLayer = LayerMask.NameToLayer("Ground");
            tempGO.layer = (groundLayer != -1) ? groundLayer : 6;

            string dir = Path.GetDirectoryName(GROUND_PREFAB_PATH);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
                AssetDatabase.Refresh();
            }

            PrefabUtility.SaveAsPrefabAsset(tempGO, GROUND_PREFAB_PATH);
            Object.DestroyImmediate(tempGO);
            Debug.Log("[LevelSpawner] Created Ground tile prefab at: " + GROUND_PREFAB_PATH);
        }
    }

    private static void SpawnLayoutUnderRoom(GameObject room)
    {
        // 1. Find or create Room1_Content
        Transform existing = room.transform.Find("Room1_Content");
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing.gameObject);
        }

        GameObject parentGO = new GameObject("Room1_Content");
        parentGO.transform.SetParent(room.transform, false);
        parentGO.transform.localPosition = Vector3.zero;
        parentGO.transform.localRotation = Quaternion.identity;
        parentGO.transform.localScale = Vector3.one;

        Undo.RegisterCreatedObjectUndo(parentGO, "Create Room1_Content");

        // 2. Load prefabs
        GameObject groundPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(GROUND_PREFAB_PATH);
        
        GameObject spikesPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SPIKES_PREFAB_PATH_1);
        if (spikesPrefab == null)
            spikesPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SPIKES_PREFAB_PATH_2);

        GameObject firetrapPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(FIRETRAP_PREFAB_PATH);

        GameObject healthPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(HEALTH_PREFAB_PATH_1);
        if (healthPrefab == null)
            healthPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(HEALTH_PREFAB_PATH_2);

        int spawnCount = 0;

        // Local coordinate helper (Relative to Room size 20x12, center pivot)
        Vector3 GetLocalPositionForPlatform(float x, float y, float width, float height)
        {
            // Width/height center offset
            float lx = -10f + x + (width / 2f);
            float ly = -6f + y + (height / 2f);
            return new Vector3(lx, ly, 0f);
        }

        Vector3 GetLocalPositionForSingle(float x, float y)
        {
            // Single 1x1 object (pivot center)
            float lx = -10f + x + 0.5f;
            float ly = -6f + y + 0.5f;
            return new Vector3(lx, ly, 0f);
        }

        // --- Spawn Platforms (Tiled for seamless look) ---
        var platforms = new[]
        {
            new { x = 0f, y = 0f, width = 4f, height = 1f },
            new { x = 6f, y = 3f, width = 2f, height = 1f },
            new { x = 9f, y = 1f, width = 3f, height = 1f },
            new { x = 13f, y = 4f, width = 2f, height = 1f },
            new { x = 16f, y = 3f, width = 2f, height = 1f },
            new { x = 19f, y = 3f, width = 1f, height = 1f }
        };

        foreach (var plat in platforms)
        {
            if (groundPrefab != null)
            {
                GameObject tile = (GameObject)PrefabUtility.InstantiatePrefab(groundPrefab);
                tile.name = $"Platform_{plat.x}_{plat.y}";
                tile.transform.SetParent(parentGO.transform, false);
                tile.transform.localPosition = GetLocalPositionForPlatform(plat.x, plat.y, plat.width, plat.height);
                
                // Set Draw Mode to Tiled and specify size
                SpriteRenderer sr = tile.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.drawMode = SpriteDrawMode.Tiled;
                    sr.size = new Vector2(plat.width, plat.height);
                    sr.sortingLayerName = "Ground";
                    sr.sortingOrder = 0;
                }

                // Adjust BoxCollider2D size
                BoxCollider2D col = tile.GetComponent<BoxCollider2D>();
                if (col != null)
                {
                    col.size = new Vector2(plat.width, plat.height);
                }

                int groundLayer = LayerMask.NameToLayer("Ground");
                tile.layer = (groundLayer != -1) ? groundLayer : 6;
                tile.isStatic = true;

                spawnCount++;
            }
        }

        // --- Spawn Obstacles ---
        var obstacles = new[]
        {
            new { x = 4f, y = 0f, type = "Spikes" },
            new { x = 5f, y = 0f, type = "Spikes" },
            new { x = 8f, y = 0f, type = "Spikes" },
            new { x = 12f, y = 0f, type = "Spikes" },
            new { x = 18f, y = 0f, type = "Spikes" },
            new { x = 13f, y = 5f, type = "Firetrap" }
        };

        foreach (var obs in obstacles)
        {
            GameObject prefabToSpawn = null;
            if (obs.type == "Spikes")
                prefabToSpawn = spikesPrefab;
            else if (obs.type == "Firetrap")
                prefabToSpawn = firetrapPrefab;

            if (prefabToSpawn != null)
            {
                GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(prefabToSpawn);
                obj.name = $"{obs.type}_{obs.x}_{obs.y}";
                obj.transform.SetParent(parentGO.transform, false);
                
                if (obs.type == "Spikes")
                {
                    // Compensation for prefab offset: X offset is 11.5f, Y offset is 1.24f above ground bottom
                    float lx = -10f + obs.x + 0.5f - 11.5f;
                    float ly = -6f + obs.y + 1.24f;
                    obj.transform.localPosition = new Vector3(lx, ly, 0f);
                }
                else
                {
                    // Firetrap standing on ground
                    float lx = -10f + obs.x + 0.5f;
                    float ly = -6f + obs.y + 0.54f;
                    obj.transform.localPosition = new Vector3(lx, ly, 0f);
                }
                
                SpriteRenderer[] srs = obj.GetComponentsInChildren<SpriteRenderer>(true);
                foreach (var sr in srs)
                {
                    sr.sortingLayerName = "Foreground";
                    sr.sortingOrder = 3;
                }
                
                spawnCount++;
            }
        }

        // --- Spawn Collectibles ---
        var collectibles = new[]
        {
            new { x = 11f, y = 2f, type = "HealthCollectible" }
        };

        foreach (var col in collectibles)
        {
            GameObject prefabToSpawn = null;
            if (col.type == "HealthCollectible")
                prefabToSpawn = healthPrefab;

            if (prefabToSpawn != null)
            {
                GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(prefabToSpawn);
                obj.name = $"{col.type}_{col.x}_{col.y}";
                obj.transform.SetParent(parentGO.transform, false);
                
                // Floating health collectible above platform
                float lx = -10f + col.x + 0.5f;
                float ly = -6f + col.y + 0.54f;
                obj.transform.localPosition = new Vector3(lx, ly, 0f);
                
                SpriteRenderer[] srs = obj.GetComponentsInChildren<SpriteRenderer>(true);
                foreach (var sr in srs)
                {
                    sr.sortingLayerName = "Foreground";
                    sr.sortingOrder = 3;
                }

                spawnCount++;
            }
        }

        // Wire Room.enemies array
        Room roomComp = room.GetComponent<Room>();
        if (roomComp != null)
        {
            List<GameObject> enemiesList = new List<GameObject>();
            for (int i = 0; i < parentGO.transform.childCount; i++)
            {
                var child = parentGO.transform.GetChild(i).gameObject;
                if (child.name.Contains("Spikes") || child.name.Contains("Firetrap"))
                {
                    enemiesList.Add(child);
                }
            }
            SerializedObject roomSO = new SerializedObject(roomComp);
            SerializedProperty enemiesProp = roomSO.FindProperty("enemies");
            if (enemiesProp != null)
            {
                enemiesProp.ClearArray();
                enemiesProp.arraySize = enemiesList.Count;
                for (int i = 0; i < enemiesList.Count; i++)
                {
                    enemiesProp.GetArrayElementAtIndex(i).objectReferenceValue = enemiesList[i];
                }
                roomSO.ApplyModifiedProperties();
            }
        }

        EditorGUIUtility.PingObject(parentGO);
        Selection.activeGameObject = parentGO;

        Debug.Log($"[LevelSpawner] Spawning complete. Spawned {spawnCount} platforms/traps under '{room.name}/Room1_Content'.");
    }

    private static void SetPlayerSpawn(Scene scene, Vector3 pos)
    {
        var roots = new List<GameObject>();
        scene.GetRootGameObjects(roots);
        foreach (var go in roots)
        {
            if (go.CompareTag("Player") || go.name == "Player")
            {
                go.transform.position = pos;
                return;
            }
        }
    }

    private static void AddToBuildSettings(string scenePath, int targetIndex)
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        for (int i = 0; i < scenes.Count; i++)
        {
            if (scenes[i].path == scenePath)
            {
                return;
            }
        }
        var newScene = new EditorBuildSettingsScene(scenePath, true);
        if (targetIndex >= scenes.Count)
            scenes.Add(newScene);
        else
            scenes.Insert(targetIndex, newScene);
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
#endif

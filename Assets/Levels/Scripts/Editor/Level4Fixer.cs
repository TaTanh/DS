#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Level4Fixer
{
    private const string TARGET_SCENE_PATH = "Assets/Levels/Level 4.unity";

    [MenuItem("Tools/Fix Level 4 Layout")]
    public static void FixLevel4()
    {
        var scene = EditorSceneManager.OpenScene(TARGET_SCENE_PATH, OpenSceneMode.Single);
        var roots = scene.GetRootGameObjects();
        var levelRoot = roots.FirstOrDefault(go => go.name == "Level" && go.transform.childCount > 0);
        if (levelRoot == null)
        {
            Debug.LogError("Level root not found in Level 4!");
            return;
        }

        // ── Step 3.1: Copy Background from Level 3 ───────────────────────────
        // Find existing Background
        var existingBG = roots.FirstOrDefault(go => go.name == "Background");
        if (existingBG != null)
        {
            Object.DestroyImmediate(existingBG);
        }

        var lvl3 = EditorSceneManager.OpenScene("Assets/Levels/Level 3.unity", OpenSceneMode.Additive);
        var roots3 = lvl3.GetRootGameObjects();
        var bg3 = roots3.FirstOrDefault(go => go.name == "Background");
        if (bg3 != null)
        {
            var newBG = Object.Instantiate(bg3);
            newBG.name = "Background";
            // Move to active scene
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(newBG, scene);
        }
        EditorSceneManager.CloseScene(lvl3, true);

        // ── Helper functions for rooms ───────────────────────────────────────
        System.Action<Transform, string, Vector3, Vector2> setPosScale = (room, name, pos, scale) =>
        {
            var child = room.Find(name);
            if (child != null)
            {
                child.position = pos;
                var sr = child.GetComponent<SpriteRenderer>();
                if (sr != null && sr.drawMode == SpriteDrawMode.Tiled)
                {
                    sr.size = scale;
                    child.localScale = Vector3.one;
                }
                else
                {
                    child.localScale = new Vector3(scale.x, scale.y, 1f);
                }
                var col = child.GetComponent<BoxCollider2D>();
                if (col != null) col.size = scale;
            }
            else
            {
                Debug.LogWarning($"Child {name} not found in {room.name}");
            }
        };

        System.Action<Transform, string, Vector3> setPosOnly = (room, name, pos) =>
        {
            var child = room.Find(name);
            if (child != null)
            {
                child.position = pos;
            }
            else
            {
                Debug.LogWarning($"Child {name} not found in {room.name}");
            }
        };

        // ── Room 1 ───────────────────────────────────────────────────────────
        var r1 = levelRoot.transform.Find("Room1");
        if (r1 != null)
        {
            setPosScale(r1, "Ground_Floor", new Vector3(0f, -1f, 0f), new Vector2(22f, 1f));
            setPosScale(r1, "Platform_R1A", new Vector3(-6f, 2f, 0f), new Vector2(4f, 0.5f));
            setPosScale(r1, "Platform_R1B", new Vector3(0f, 5f, 0f), new Vector2(5f, 0.5f));
            setPosScale(r1, "Platform_R1C", new Vector3(7f, 8f, 0f), new Vector2(4f, 0.5f));
            setPosOnly(r1, "Spike_Warning_R1", new Vector3(-2f, -0.5f, 0f));
            
            // Checkpoint R1: position (7, 9)
            // If it doesn't exist, instantiate it
            var cp1 = r1.Find("Checkpoint_R1");
            if (cp1 == null)
            {
                var cpPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Levels/Prefabs/Collectibles/Checkpoint.prefab");
                if (cpPrefab != null)
                {
                    var cpInstance = (GameObject)PrefabUtility.InstantiatePrefab(cpPrefab);
                    cpInstance.name = "Checkpoint_R1";
                    cpInstance.transform.SetParent(r1, false);
                    cpInstance.transform.position = new Vector3(7f, 9f, 0f);
                }
            }
            else
            {
                cp1.position = new Vector3(7f, 9f, 0f);
            }
        }

        // ── Room 2 ───────────────────────────────────────────────────────────
        var r2 = levelRoot.transform.Find("Room2");
        if (r2 != null)
        {
            setPosScale(r2, "Ground_R2", new Vector3(0f, 11f, 0f), new Vector2(22f, 1f));
            setPosScale(r2, "Platform_R2A", new Vector3(-7f, 15f, 0f), new Vector2(4f, 0.5f));
            setPosScale(r2, "Platform_R2B", new Vector3(2f, 20f, 0f), new Vector2(4f, 0.5f));
            setPosScale(r2, "Platform_R2C", new Vector3(8f, 23f, 0f), new Vector2(3f, 0.5f));
            setPosOnly(r2, "EnemyPatrol_R2", new Vector3(3f, 21f, 0f));
            setPosOnly(r2, "Firetrap_R2", new Vector3(8f, 24f, 0f));
        }

        // ── Room 3 ───────────────────────────────────────────────────────────
        var r3 = levelRoot.transform.Find("Room3");
        if (r3 != null)
        {
            setPosScale(r3, "Ground_R3", new Vector3(0f, 23f, 0f), new Vector2(22f, 1f));
            setPosScale(r3, "Platform_R3A", new Vector3(-6f, 27f, 0f), new Vector2(3f, 0.5f));
            setPosScale(r3, "Platform_R3B", new Vector3(0f, 30f, 0f), new Vector2(3f, 0.5f));
            setPosScale(r3, "Platform_R3C", new Vector3(6f, 33f, 0f), new Vector2(3f, 0.5f));
            
            // ArrowTrap_R3_Left: position(-10, 27) rotation 0
            var atLeft = r3.Find("ArrowTrap_R3_Left");
            if (atLeft != null)
            {
                atLeft.position = new Vector3(-10f, 27f, 0f);
                atLeft.localRotation = Quaternion.identity;
            }
            
            // ArrowTrap_R3_Right: position(10, 30) rotation 180 (face left)
            var atRight = r3.Find("ArrowTrap_R3_Right");
            if (atRight != null)
            {
                atRight.position = new Vector3(10f, 30f, 0f);
                atRight.localRotation = Quaternion.Euler(0f, 180f, 0f);
                // Reset scale if it was flipped via scale in the previous session
                atRight.localScale = Vector3.one;
            }
            
            setPosOnly(r3, "FallingRockTrap_R3", new Vector3(0f, 36f, 0f));
            setPosOnly(r3, "RangedEnemy_R3", new Vector3(7f, 34f, 0f));
        }

        // ── Room 4 ───────────────────────────────────────────────────────────
        var r4 = levelRoot.transform.Find("Room4");
        if (r4 != null)
        {
            setPosScale(r4, "Ground_R4", new Vector3(0f, 35f, 0f), new Vector2(22f, 1f));
            setPosScale(r4, "Platform_R4A", new Vector3(-5f, 39f, 0f), new Vector2(4f, 0.5f));
            setPosScale(r4, "Platform_R4B", new Vector3(2f, 42f, 0f), new Vector2(4f, 0.5f));
            setPosScale(r4, "Platform_R4C", new Vector3(7f, 45f, 0f), new Vector2(4f, 0.5f));
            setPosOnly(r4, "Checkpoint_R4", new Vector3(7f, 46f, 0f));
            setPosOnly(r4, "Firetrap_AfterCheckpoint_R4", new Vector3(9f, 46f, 0f));
            setPosOnly(r4, "MoonGolem_R4", new Vector3(2f, 43f, 0f));
            
            // Delete EnemySideway_R4 (no longer specified)
            var oldSideway = r4.Find("EnemySideway_R4");
            if (oldSideway != null)
            {
                Object.DestroyImmediate(oldSideway.gameObject);
            }
        }

        // ── Room 5 ───────────────────────────────────────────────────────────
        var r5 = levelRoot.transform.Find("Room5");
        if (r5 != null)
        {
            setPosScale(r5, "Ground_R5", new Vector3(0f, 47f, 0f), new Vector2(22f, 1f));
            setPosScale(r5, "Platform_R5A", new Vector3(-6f, 51f, 0f), new Vector2(3f, 0.5f));
            setPosScale(r5, "Platform_R5B", new Vector3(0f, 55f, 0f), new Vector2(3f, 0.5f));
            setPosScale(r5, "Platform_R5C", new Vector3(7f, 58f, 0f), new Vector2(3f, 0.5f));
            
            // Spike ceiling: 4 spikes at X=(-6,-2,2,6), Y=60, rotation=180
            float[] spikeXs = { -6f, -2f, 2f, 6f };
            foreach (float sx in spikeXs)
            {
                var spike = r5.Find($"CeilSpike_R5_{sx:F0}");
                if (spike != null)
                {
                    spike.position = new Vector3(sx, 60f, 0f);
                    spike.localRotation = Quaternion.Euler(0f, 0f, 180f);
                    spike.localScale = Vector3.one; // reset localScale flip if any
                }
            }
            
            setPosOnly(r5, "MoonGolem_R5", new Vector3(-5f, 52f, 0f));
            setPosOnly(r5, "EnemyPatrol_R5", new Vector3(1f, 56f, 0f));
            
            var re5 = r5.Find("RangedEnemy_R5");
            if (re5 != null)
            {
                re5.position = new Vector3(8f, 59f, 0f);
                re5.localRotation = Quaternion.Euler(0f, 180f, 0f); // face left
                re5.localScale = Vector3.one;
            }
        }

        // ── Room 6 ───────────────────────────────────────────────────────────
        var r6 = levelRoot.transform.Find("Room6");
        if (r6 != null)
        {
            setPosScale(r6, "Ground_R6", new Vector3(0f, 59f, 0f), new Vector2(22f, 1f));
            setPosScale(r6, "Platform_WideOpen_R6", new Vector3(0f, 63f, 0f), new Vector2(18f, 0.5f));
            
            // MessageTrigger: position (0, 65)
            var mt = r6.Find("MsgTrigger_R6");
            if (mt != null)
            {
                mt.position = new Vector3(0f, 65f, 0f);
                var mtComp = mt.GetComponent<MessageTrigger>();
                if (mtComp != null)
                {
                    var mtSO = new SerializedObject(mtComp);
                    mtSO.FindProperty("message").stringValue = "Ngươi đã đến đây rồi...";
                    mtSO.ApplyModifiedProperties();
                }
            }
            
            // LevelExit: position (9, 64)
            var exit = r6.Find("LevelExit");
            if (exit != null)
            {
                exit.position = new Vector3(9f, 64f, 0f);
                var leComp = exit.GetComponent<LevelExit>();
                if (leComp != null)
                {
                    var leSO = new SerializedObject(leComp);
                    leSO.FindProperty("nextSceneName").stringValue = "Level 5";
                    leSO.ApplyModifiedProperties();
                }
            }
        }

        // ── Player spawn ─────────────────────────────────────────────────────
        var player = roots.FirstOrDefault(go => go.CompareTag("Player") || go.name == "Player");
        if (player != null)
        {
            player.transform.position = new Vector3(-8f, 0f, 0f);
            
            // HighJumpDeath.cs fixedDeathY = 61
            var hjd = player.GetComponent<HighJumpDeath>();
            if (hjd != null)
            {
                var hjdSO = new SerializedObject(hjd);
                hjdSO.FindProperty("fixedDeathY").floatValue = 61f;
                hjdSO.ApplyModifiedProperties();
            }
        }

        // ── Step 3.4: Set Room.enemies[] references ──────────────────────────
        var rooms = new[] { r1, r2, r3, r4, r5, r6 };
        var enemiesList = new[]
        {
            new string[] { }, // Room 1
            new string[] { "EnemyPatrol_R2" }, // Room 2
            new string[] { "RangedEnemy_R3" }, // Room 3
            new string[] { "MoonGolem_R4" }, // Room 4
            new string[] { "MoonGolem_R5", "EnemyPatrol_R5", "RangedEnemy_R5" }, // Room 5
            new string[] { } // Room 6
        };

        for (int i = 0; i < rooms.Length; i++)
        {
            if (rooms[i] == null) continue;
            var roomComp = rooms[i].GetComponent<Room>();
            if (roomComp == null) continue;

            var rSO = new SerializedObject(roomComp);
            var enemiesProp = rSO.FindProperty("enemies");
            
            var validEnemies = enemiesList[i]
                .Select(name => rooms[i].Find(name))
                .Where(t => t != null)
                .Select(t => t.gameObject)
                .ToArray();

            enemiesProp.arraySize = validEnemies.Length;
            for (int k = 0; k < validEnemies.Length; k++)
            {
                enemiesProp.GetArrayElementAtIndex(k).objectReferenceValue = validEnemies[k];
            }
            rSO.ApplyModifiedProperties();
        }

        // Save scene
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Level 4 Fixes applied successfully!");
    }
}
#endif

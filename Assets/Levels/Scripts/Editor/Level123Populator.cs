#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class Level123Populator
{
    private const string SPIKES_PREFAB = "Assets/Levels/Prefabs/Obsticle/Spike.prefab";
    private const string FIRETRAP_PREFAB = "Assets/Levels/Prefabs/Obsticle/Firetrap.prefab";
    private const string HEALTH_PREFAB = "Assets/Levels/Prefabs/Collectibles/HealthCollectibles.prefab";
    
    private const string ENEMY_PATROL_PREFAB = "Assets/Levels/Prefabs/Enemies/EnemyPatrol.prefab";
    private const string RANGED_ENEMY_PREFAB = "Assets/Levels/Prefabs/Enemies/RangedEnemyHolder.prefab";
    private const string MOON_GOLEM_PREFAB = "Assets/Levels/Prefabs/Enemies/MoonGolem.prefab";

    [MenuItem("Tools/Populate Levels 1-3")]
    public static void PopulateAll()
    {
        Debug.Log("[Level123Populator] Starting population...");

        PopulateLevel1();
        PopulateLevel2();
        PopulateLevel3();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[Level123Populator] All levels populated successfully!");
    }

    private static void PopulateLevel1()
    {
        string scenePath = "Assets/Levels/Level 1.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        
        GameObject r1 = GameObject.Find("Level/Room1");
        GameObject r2 = GameObject.Find("Level/Room2");
        if (r1 == null || r2 == null) { Debug.LogError("Level 1 rooms not found!"); return; }

        CleanOldContent(r1);
        CleanOldContent(r2);

        float r1Top = r1.transform.position.y - 2.0f; // -4.04f
        float r2Top = r2.transform.position.y - 2.0f; // -4.09f

        // Room 1 items
        var item1 = SpawnSpikes(r1, new Vector3(5f, r1Top + 0.24f, 0f), "Spikes_R1");
        var item2 = SpawnItem(HEALTH_PREFAB, r1, new Vector3(-3f, r1Top + 1.54f, 0f), "HealthCollectible_R1");
        
        // Room 2 items
        var item3 = SpawnSpikes(r2, new Vector3(14f, r2Top + 0.24f, 0f), "Spikes_R2");
        var item4 = SpawnPatrol(r2, new Vector3(19f, r2Top + 0.54f, 0f), 16f, 22f, "EnemyPatrol_R2");
        var item5 = SpawnItem(HEALTH_PREFAB, r2, new Vector3(27f, r2Top + 1.54f, 0f), "HealthCollectible_R2");

        WireRoom(r1, new GameObject[] { item1 });
        WireRoom(r2, new GameObject[] { item3, item4 });

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[Level123Populator] Level 1 populated.");
    }

    private static void PopulateLevel2()
    {
        string scenePath = "Assets/Levels/Level 2.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        
        GameObject r1 = GameObject.Find("Level/Room1");
        GameObject r2 = GameObject.Find("Level/Room2");
        if (r1 == null || r2 == null) { Debug.LogError("Level 2 rooms not found!"); return; }

        CleanOldContent(r1);
        CleanOldContent(r2);

        float r1Top = r1.transform.position.y - 2.0f;
        float r2Top = r2.transform.position.y - 2.0f;

        // Room 1 items
        var item1 = SpawnSpikes(r1, new Vector3(0f, r1Top + 0.24f, 0f), "Spikes_R1_A");
        var item2 = SpawnSpikes(r1, new Vector3(1f, r1Top + 0.24f, 0f), "Spikes_R1_B");
        var item3 = SpawnRanged(r1, new Vector3(-5f, r1Top + 0.54f, 0f), false, "RangedEnemy_R1");
        var item4 = SpawnItem(HEALTH_PREFAB, r1, new Vector3(-2f, r1Top + 1.54f, 0f), "HealthCollectible_R1");

        // Room 2 items
        var item5 = SpawnSpikes(r2, new Vector3(15f, r2Top + 0.24f, 0f), "Spikes_R2");
        var item6 = SpawnItem(FIRETRAP_PREFAB, r2, new Vector3(20f, r2Top + 0.54f, 0f), "Firetrap_R2");
        var item7 = SpawnPatrol(r2, new Vector3(24f, r2Top + 0.54f, 0f), 22f, 26f, "EnemyPatrol_R2");
        var item8 = SpawnItem(HEALTH_PREFAB, r2, new Vector3(30f, r2Top + 1.54f, 0f), "HealthCollectible_R2");

        WireRoom(r1, new GameObject[] { item1, item2, item3 });
        WireRoom(r2, new GameObject[] { item5, item6, item7 });

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[Level123Populator] Level 2 populated.");
    }

    private static void PopulateLevel3()
    {
        string scenePath = "Assets/Levels/Level 3.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        
        GameObject r1 = GameObject.Find("Level/Room1");
        GameObject r2 = GameObject.Find("Level/Room2");
        if (r1 == null || r2 == null) { Debug.LogError("Level 3 rooms not found!"); return; }

        CleanOldContent(r1);
        CleanOldContent(r2);

        float r1Top = r1.transform.position.y - 2.0f;
        float r2Top = r2.transform.position.y - 2.0f;

        // Room 1 items
        var item1 = SpawnSpikes(r1, new Vector3(-2f, r1Top + 0.24f, 0f), "Spikes_R1_A");
        var item2 = SpawnSpikes(r1, new Vector3(-1f, r1Top + 0.24f, 0f), "Spikes_R1_B");
        var item3 = SpawnGolem(r1, new Vector3(2f, r1Top + 0.54f, 0f), "MoonGolem_R1");
        var item4 = SpawnItem(FIRETRAP_PREFAB, r1, new Vector3(-6f, r1Top + 0.54f, 0f), "Firetrap_R1");

        // Room 2 items
        var item5 = SpawnSpikes(r2, new Vector3(12f, r2Top + 0.24f, 0f), "Spikes_R2");
        var item6 = SpawnPatrol(r2, new Vector3(17f, r2Top + 0.54f, 0f), 15f, 19f, "EnemyPatrol_R2");
        var item7 = SpawnGolem(r2, new Vector3(22f, r2Top + 0.54f, 0f), "MoonGolem_R2");
        var item8 = SpawnItem(HEALTH_PREFAB, r2, new Vector3(28f, r2Top + 1.54f, 0f), "HealthCollectible_R2");

        WireRoom(r1, new GameObject[] { item1, item2, item3, item4 });
        WireRoom(r2, new GameObject[] { item5, item6, item7 });

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[Level123Populator] Level 3 populated.");
    }

    private static void CleanOldContent(GameObject room)
    {
        Transform existing = room.transform.Find("Room_Gameplay_Content");
        if (existing != null)
        {
            Object.DestroyImmediate(existing.gameObject);
        }
    }

    private static GameObject GetRoomContentRoot(GameObject room)
    {
        Transform trans = room.transform.Find("Room_Gameplay_Content");
        if (trans == null)
        {
            var go = new GameObject("Room_Gameplay_Content");
            go.transform.SetParent(room.transform, false);
            go.transform.localPosition = Vector3.zero;
            trans = go.transform;
        }
        return trans.gameObject;
    }

    private static GameObject SpawnItem(string prefabPath, GameObject room, Vector3 worldPos, string name)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null)
        {
            Debug.LogError($"[Level123Populator] Prefab missing: {prefabPath}");
            return null;
        }
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        inst.name = name;
        inst.transform.SetParent(GetRoomContentRoot(room).transform, false);
        inst.transform.position = worldPos;

        SpriteRenderer[] srs = inst.GetComponentsInChildren<SpriteRenderer>(true);
        foreach (var sr in srs)
        {
            sr.sortingLayerName = "Foreground";
            sr.sortingOrder = 3; // Ensure it renders on top of the ground
        }
        return inst;
    }

    private static GameObject SpawnSpikes(GameObject room, Vector3 worldPos, string name)
    {
        // Compensation for prefab offset: shift parent left by 2.30 * scale.x (which is 11.5f since scale is 5)
        Vector3 spawnPos = worldPos - new Vector3(11.5f, 0f, 0f);
        var inst = SpawnItem(SPIKES_PREFAB, room, spawnPos, name);
        if (inst != null)
        {
            // Set sorting order to 3 for all spike parts
            SpriteRenderer[] srs = inst.GetComponentsInChildren<SpriteRenderer>(true);
            foreach (var sr in srs)
            {
                sr.sortingLayerName = "Foreground";
                sr.sortingOrder = 3;
            }
        }
        return inst;
    }

    private static GameObject SpawnPatrol(GameObject room, Vector3 worldPos, float minX, float maxX, string name)
    {
        var inst = SpawnItem(ENEMY_PATROL_PREFAB, room, worldPos, name);
        if (inst != null)
        {
            Transform left = inst.transform.Find("LeftEdge");
            Transform right = inst.transform.Find("RightEdge");
            if (left != null) left.position = new Vector3(minX, worldPos.y, 0f);
            if (right != null) right.position = new Vector3(maxX, worldPos.y, 0f);
            
            SpriteRenderer[] srs = inst.GetComponentsInChildren<SpriteRenderer>(true);
            foreach (var sr in srs)
            {
                sr.sortingLayerName = "Player";
                sr.sortingOrder = 3;
            }
        }
        return inst;
    }

    private static GameObject SpawnRanged(GameObject room, Vector3 worldPos, bool faceLeft, string name)
    {
        var inst = SpawnItem(RANGED_ENEMY_PREFAB, room, worldPos, name);
        if (inst != null)
        {
            if (faceLeft)
            {
                Vector3 s = inst.transform.localScale;
                inst.transform.localScale = new Vector3(-Mathf.Abs(s.x), s.y, s.z);
            }
            SpriteRenderer[] srs = inst.GetComponentsInChildren<SpriteRenderer>(true);
            foreach (var sr in srs)
            {
                sr.sortingLayerName = "Player";
                sr.sortingOrder = 3;
            }
        }
        return inst;
    }

    private static GameObject SpawnGolem(GameObject room, Vector3 worldPos, string name)
    {
        var inst = SpawnItem(MOON_GOLEM_PREFAB, room, worldPos, name);
        if (inst != null)
        {
            SpriteRenderer[] srs = inst.GetComponentsInChildren<SpriteRenderer>(true);
            foreach (var sr in srs)
            {
                sr.sortingLayerName = "Player";
                sr.sortingOrder = 3;
            }
        }
        return inst;
    }

    private static void WireRoom(GameObject room, GameObject[] enemies)
    {
        Room roomComp = room.GetComponent<Room>();
        if (roomComp == null) return;

        var valid = new List<GameObject>();
        foreach (var e in enemies)
            if (e != null) valid.Add(e);

        SerializedObject so = new SerializedObject(roomComp);
        SerializedProperty enemiesProp = so.FindProperty("enemies");
        if (enemiesProp != null)
        {
            enemiesProp.ClearArray();
            enemiesProp.arraySize = valid.Count;
            for (int i = 0; i < valid.Count; i++)
            {
                enemiesProp.GetArrayElementAtIndex(i).objectReferenceValue = valid[i];
            }
            so.ApplyModifiedProperties();
        }
    }
}
#endif

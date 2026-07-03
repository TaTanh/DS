#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.Linq;

public static class Level1TrollPopulator
{
    private const string SPIKES_PREFAB = "Assets/Levels/Prefabs/Obsticle/Spike.prefab";
    private const string FIRETRAP_PREFAB = "Assets/Levels/Prefabs/Obsticle/Firetrap.prefab";

    [MenuItem("Tools/Populate Level 1 Troll Traps")]
    public static void PopulateTrollTraps()
    {
        Debug.Log("[Level1TrollPopulator] Starting troll trap population for Level 1...");

        string scenePath = "Assets/Levels/Level 1.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        GameObject r1 = GameObject.Find("Level/Room1");
        GameObject r2 = GameObject.Find("Level/Room2");
        if (r1 == null || r2 == null)
        {
            Debug.LogError("Rooms not found in Level 1!");
            return;
        }

        // Room 1 parents
        GameObject r1Content = GetRoomContentRoot(r1);

        // Room 2 parents
        GameObject r2Content = GetRoomContentRoot(r2);

        // --- Room 1 Additions ---
        float r1Top = r1.transform.position.y - 2.0f; // -4.04f

        // 1. Firetrap_Hidden_R1A
        var ftHiddenR1A = SpawnFiretrap(r1Content, new Vector3(1.2f, r1Top + 0.54f, 0f), "Firetrap_Hidden_R1A");

        // 2. Spike_Ceil_R1A (ceiling spike, points downward)
        var spikeCeilR1A = SpawnCeilingSpikes(r1Content, new Vector3(5.2f, r1Top + 1.84f, 0f), "Spike_Ceil_R1A");

        // 3. Spike_Floor_R1B (hidden pit spike at X=10)
        var spikeFloorR1B = SpawnSpikes(r1Content, new Vector3(10.0f, r1Top - 3.0f, 0f), "Spike_Floor_R1B");


        // --- Room 2 Additions ---
        float r2Top = r2.transform.position.y - 2.0f; // -4.09f

        // 4. Firetrap_BeforeDoor_R2
        var ftBeforeDoorR2 = SpawnFiretrap(r2Content, new Vector3(36.3f, r2Top + 0.54f, 0f), "Firetrap_BeforeDoor_R2");

        // 5. Spike_NearPatrol_R2
        var spikeNearPatrolR2 = SpawnSpikes(r2Content, new Vector3(23.0f, r2Top + 0.24f, 0f), "Spike_NearPatrol_R2");

        // 6. Firetrap_Fake_R2
        var ftFakeR2 = SpawnFiretrap(r2Content, new Vector3(27.0f, r2Top + 0.54f, 0f), "Firetrap_Fake_R2");


        // --- Wire Room 1 Enemies ---
        AppendEnemies(r1, new GameObject[] { ftHiddenR1A, spikeCeilR1A, spikeFloorR1B });

        // --- Wire Room 2 Enemies ---
        AppendEnemies(r2, new GameObject[] { ftBeforeDoorR2, spikeNearPatrolR2, ftFakeR2 });

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("[Level1TrollPopulator] Level 1 troll traps populated successfully!");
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

    private static GameObject SpawnFiretrap(GameObject parent, Vector3 worldPos, string name)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(FIRETRAP_PREFAB);
        if (prefab == null) return null;

        var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        inst.name = name;
        inst.transform.SetParent(parent.transform, false);
        inst.transform.position = worldPos;
        inst.gameObject.layer = 0; // Default

        SpriteRenderer[] srs = inst.GetComponentsInChildren<SpriteRenderer>(true);
        foreach (var sr in srs)
        {
            sr.sortingLayerName = "Player";
            sr.sortingOrder = 1;
        }
        return inst;
    }

    private static GameObject SpawnSpikes(GameObject parent, Vector3 worldPos, string name)
    {
        // Spikes have X offset of 11.5f (at scale 5)
        Vector3 spawnPos = worldPos - new Vector3(11.5f, 0f, 0f);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(SPIKES_PREFAB);
        if (prefab == null) return null;

        var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        inst.name = name;
        inst.transform.SetParent(parent.transform, false);
        inst.transform.position = spawnPos;
        inst.gameObject.layer = 10; // Enemy

        SpriteRenderer[] srs = inst.GetComponentsInChildren<SpriteRenderer>(true);
        foreach (var sr in srs)
        {
            sr.sortingLayerName = "Foreground";
            sr.sortingOrder = 3;
        }
        return inst;
    }

    private static GameObject SpawnCeilingSpikes(GameObject parent, Vector3 worldPos, string name)
    {
        // Ceiling spikes are pointing downward (scale Y is negative)
        Vector3 spawnPos = worldPos - new Vector3(11.5f, 0f, 0f);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(SPIKES_PREFAB);
        if (prefab == null) return null;

        var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        inst.name = name;
        inst.transform.SetParent(parent.transform, false);
        inst.transform.position = spawnPos;
        inst.transform.localScale = new Vector3(5f, -5f, 1f); // point downward
        inst.gameObject.layer = 10; // Enemy

        SpriteRenderer[] srs = inst.GetComponentsInChildren<SpriteRenderer>(true);
        foreach (var sr in srs)
        {
            sr.sortingLayerName = "Foreground";
            sr.sortingOrder = 3;
        }
        return inst;
    }

    private static void AppendEnemies(GameObject room, GameObject[] newEnemies)
    {
        Room roomComp = room.GetComponent<Room>();
        if (roomComp == null) return;

        SerializedObject so = new SerializedObject(roomComp);
        SerializedProperty enemiesProp = so.FindProperty("enemies");
        if (enemiesProp != null)
        {
            // Collect existing valid enemies
            var enemiesList = new List<GameObject>();
            for (int i = 0; i < enemiesProp.arraySize; i++)
            {
                var refVal = enemiesProp.GetArrayElementAtIndex(i).objectReferenceValue as GameObject;
                if (refVal != null) enemiesList.Add(refVal);
            }

            // Add new ones
            foreach (var e in newEnemies)
            {
                if (e != null && !enemiesList.Contains(e))
                {
                    enemiesList.Add(e);
                }
            }

            // Write back
            enemiesProp.ClearArray();
            enemiesProp.arraySize = enemiesList.Count;
            for (int i = 0; i < enemiesList.Count; i++)
            {
                enemiesProp.GetArrayElementAtIndex(i).objectReferenceValue = enemiesList[i];
            }
            so.ApplyModifiedProperties();
        }
    }
}
#endif

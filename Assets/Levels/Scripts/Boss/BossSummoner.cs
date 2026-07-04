using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BossSummoner : MonoBehaviour
{
    [Header("Summon Settings")]
    [SerializeField] private float summonCooldown = 30f;
    [SerializeField] private GameObject golemPrefab;
    [SerializeField] private GameObject rangedPrefab;
    [SerializeField] private GameObject enemyPatrolPrefab;
    [SerializeField] private GameObject healthCollectiblePrefab;
    
    [Header("Portal Animation")]
    [SerializeField] private RuntimeAnimatorController bossAnimatorController;

    private float nextSummonTime = 0f;
    private NBoss nBoss;
    private Rigidbody2D rb;
    private Animator animator;
    private Tilemap platformTilemap;

    private void Start()
    {
        nBoss = GetComponent<NBoss>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        
        // Find the platform tilemap to detect platform locations
        GameObject gridPlatform = GameObject.Find("Grid/Platform");
        if (gridPlatform != null)
        {
            platformTilemap = gridPlatform.GetComponent<Tilemap>();
        }

        // Add EnemyDeathTrigger to existing enemies in the scene at startup
        var existingGolems = GameObject.FindObjectsByType<MeleeEnemy>(FindObjectsSortMode.None);
        foreach (var melee in existingGolems)
        {
            if (melee.GetComponent<EnemyDeathTrigger>() == null)
            {
                var trigger = melee.gameObject.AddComponent<EnemyDeathTrigger>();
                trigger.Setup(healthCollectiblePrefab, 0.45f);
            }
        }

        var existingRanged = GameObject.FindObjectsByType<RangedEnemy>(FindObjectsSortMode.None);
        foreach (var r in existingRanged)
        {
            if (r.GetComponent<EnemyDeathTrigger>() == null)
            {
                var trigger = r.gameObject.AddComponent<EnemyDeathTrigger>();
                trigger.Setup(healthCollectiblePrefab, 0.45f);
            }
        }

        // Set the first summon time to 15 seconds into the fight to give the player time
        nextSummonTime = Time.time + 15f;
        Debug.Log("[BossSummoner] Initialized. First summon in 15 seconds.");
    }

    private void Update()
    {
        if (nBoss == null || !nBoss.isRunning) return;

        if (Time.time >= nextSummonTime)
        {
            Debug.Log("[BossSummoner] Cooldown reached. Starting summon sequence.");
            nextSummonTime = Time.time + summonCooldown;
            StartCoroutine(SummonRoutine());
        }
    }

    private class PlatformInfo
    {
        public int y;
        public int leftX;
        public int rightX;
        public float leftEdgeX;
        public float rightEdgeX;
        public float width;
        public List<Vector3Int> cells = new List<Vector3Int>();
    }

    private List<PlatformInfo> GetPlatforms()
    {
        if (platformTilemap == null)
        {
            GameObject gridPlatform = GameObject.Find("Grid/Platform");
            if (gridPlatform != null)
            {
                platformTilemap = gridPlatform.GetComponent<Tilemap>();
            }
        }
        List<PlatformInfo> platforms = new List<PlatformInfo>();
        if (platformTilemap == null) return platforms;

        HashSet<Vector3Int> visited = new HashSet<Vector3Int>();
        BoundsInt bounds = platformTilemap.cellBounds;

        for (int y = -1; y <= 9; y++) // Target all platforms in the boss arena
        {
            for (int x = bounds.xMin; x < bounds.xMax; x++)
            {
                Vector3Int cellPos = new Vector3Int(x, y, 0);
                if (platformTilemap.HasTile(cellPos) && !visited.Contains(cellPos))
                {
                    // Found a platform segment. Expand left and right.
                    PlatformInfo platform = new PlatformInfo();
                    platform.y = y;
                    
                    int leftX = x;
                    while (platformTilemap.HasTile(new Vector3Int(leftX - 1, y, 0)))
                    {
                        leftX--;
                    }
                    platform.leftX = leftX;

                    int rightX = x;
                    while (platformTilemap.HasTile(new Vector3Int(rightX + 1, y, 0)))
                    {
                        rightX++;
                    }
                    platform.rightX = rightX;

                    for (int tx = leftX; tx <= rightX; tx++)
                    {
                        Vector3Int pCell = new Vector3Int(tx, y, 0);
                        visited.Add(pCell);
                        platform.cells.Add(pCell);
                    }

                    // Compute world bounds (assumes cell size is 1.0f horizontally, offset 0.5f on edges)
                    platform.leftEdgeX = platformTilemap.GetCellCenterWorld(new Vector3Int(leftX, y, 0)).x - 0.5f;
                    platform.rightEdgeX = platformTilemap.GetCellCenterWorld(new Vector3Int(rightX, y, 0)).x + 0.5f;
                    platform.width = platform.rightEdgeX - platform.leftEdgeX;

                    platforms.Add(platform);
                }
            }
        }
        return platforms;
    }

    private float GetColliderWidth(GameObject prefab)
    {
        if (prefab == null) return 0f;
        Collider2D col = prefab.GetComponentInChildren<Collider2D>(true);
        if (col == null) return 0f;
        
        float localWidth = 0f;
        if (col is BoxCollider2D box)
        {
            localWidth = box.size.x;
        }
        else if (col is CapsuleCollider2D capsule)
        {
            localWidth = capsule.size.x;
        }
        else if (col is CircleCollider2D circle)
        {
            localWidth = circle.radius * 2f;
        }
        else
        {
            localWidth = col.bounds.size.x;
        }

        float scaleX = 1f;
        Transform t = col.transform;
        while (t != null)
        {
            scaleX *= Mathf.Abs(t.localScale.x);
            if (t == prefab.transform) break;
            t = t.parent;
        }
        
        return localWidth * scaleX;
    }

    private void GetColliderWorldParams(GameObject prefab, Vector3 spawnPos, out Vector2 worldCenter, out Vector2 worldSize)
    {
        worldCenter = spawnPos;
        worldSize = Vector2.zero;
        if (prefab == null) return;

        Collider2D col = prefab.GetComponentInChildren<Collider2D>(true);
        if (col == null) return;

        Vector2 offset = Vector2.zero;
        Vector2 size = Vector2.zero;
        if (col is BoxCollider2D box)
        {
            offset = box.offset;
            size = box.size;
        }
        else if (col is CapsuleCollider2D capsule)
        {
            offset = capsule.offset;
            size = capsule.size;
        }
        else if (col is CircleCollider2D circle)
        {
            offset = circle.offset;
            size = new Vector2(circle.radius * 2f, circle.radius * 2f);
        }

        Vector2 scale = Vector2.one;
        Transform t = col.transform;
        while (t != null)
        {
            scale.x *= Mathf.Abs(t.localScale.x);
            scale.y *= Mathf.Abs(t.localScale.y);
            if (t == prefab.transform) break;
            t = t.parent;
        }

        worldSize = size * scale;

        // Apply potential flipping based on player position relative to spawn point
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        float directionSign = 1f;
        if (player != null && spawnPos.x > player.transform.position.x)
        {
            directionSign = -1f;
        }

        Vector2 scaledOffset = offset * scale;
        scaledOffset.x *= directionSign;

        worldCenter = (Vector2)spawnPos + scaledOffset;
    }

    private bool CheckOverlapAtPosition(GameObject prefab, Vector3 spawnPos, LayerMask mask)
    {
        Vector2 worldCenter;
        Vector2 worldSize;
        GetColliderWorldParams(prefab, spawnPos, out worldCenter, out worldSize);

        Collider2D[] overlaps = Physics2D.OverlapBoxAll(worldCenter, worldSize, 0f, mask);
        
        foreach (var col in overlaps)
        {
            // Ignore Player
            if (col.CompareTag("Player")) continue;

            // Ignore the Boss
            if (col.gameObject.name == "MoonHerald") continue;

            // Ignore other triggers EXCEPT enemies
            if (col.isTrigger && !col.CompareTag("Enemy")) continue;

            // If we get here, it's a blocking overlap
            Debug.LogWarning("[BossSummoner] Overlap detected at " + spawnPos + " with: " + col.name + " on layer: " + LayerMask.LayerToName(col.gameObject.layer));
            return true;
        }
        return false;
    }

    private void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int temp = Random.Range(i, list.Count);
            T val = list[i];
            list[i] = list[temp];
            list[temp] = val;
        }
    }

    private Vector3Int GetClosestCell(PlatformInfo plat, float x)
    {
        if (plat.cells == null || plat.cells.Count == 0) return Vector3Int.zero;
        Vector3Int closest = plat.cells[0];
        float minDist = float.MaxValue;
        foreach (var cell in plat.cells)
        {
            float cellX = platformTilemap.GetCellCenterWorld(cell).x;
            float dist = Mathf.Abs(cellX - x);
            if (dist < minDist)
            {
                minDist = dist;
                closest = cell;
            }
        }
        return closest;
    }

    private bool FindPositions(
        List<PlatformInfo> platforms,
        float golemWidth,
        float rangedWidth,
        float targetMinDistanceX,
        bool requireDifferentPlatforms,
        LayerMask mask,
        out Vector3 pos1,
        out Vector3 pos2,
        out Vector3Int cell1,
        out Vector3Int cell2)
    {
        pos1 = Vector3.zero;
        pos2 = Vector3.zero;
        cell1 = Vector3Int.zero;
        cell2 = Vector3Int.zero;

        if (platforms == null || platforms.Count == 0) return false;

        // Prepare shuffled indices for platforms
        List<int> platIndices1 = new List<int>();
        List<int> platIndices2 = new List<int>();
        for (int i = 0; i < platforms.Count; i++)
        {
            platIndices1.Add(i);
            platIndices2.Add(i);
        }
        ShuffleList(platIndices1);
        ShuffleList(platIndices2);

        if (requireDifferentPlatforms)
        {
            // Stage 0: Try to split left vs right platforms for maximum arena coverage.
            // Stage 1: Fallback to any different platforms.
            for (int stage = 0; stage < 2; stage++)
            {
                foreach (int i in platIndices1)
                {
                    PlatformInfo plat1 = platforms[i];
                    if (plat1.width < golemWidth) continue;

                    foreach (int j in platIndices2)
                    {
                        if (i == j) continue;
                        PlatformInfo plat2 = platforms[j];
                        if (plat2.width < rangedWidth) continue;

                        if (stage == 0)
                        {
                            float center1 = (plat1.leftEdgeX + plat1.rightEdgeX) / 2f;
                            float center2 = (plat2.leftEdgeX + plat2.rightEdgeX) / 2f;
                            bool isLeft1 = center1 < 0f;
                            bool isLeft2 = center2 < 0f;
                            if (isLeft1 == isLeft2) continue; // Skip if they are on the same side
                        }

                        float minX1 = plat1.leftEdgeX + golemWidth / 2f;
                        float maxX1 = plat1.rightEdgeX - golemWidth / 2f;
                        float minX2 = plat2.leftEdgeX + rangedWidth / 2f;
                        float maxX2 = plat2.rightEdgeX - rangedWidth / 2f;

                        if (minX1 > maxX1 || minX2 > maxX2) continue;

                        for (int attempt = 0; attempt < 15; attempt++)
                        {
                            float x1 = Random.Range(minX1, maxX1);
                            float x2 = Random.Range(minX2, maxX2);

                            if (Mathf.Abs(x1 - x2) >= targetMinDistanceX)
                            {
                                Vector3 testPos1 = new Vector3(x1, plat1.y + 2.0f, 0f);
                                Vector3 testPos2 = new Vector3(x2, plat2.y + 2.0f, 0f);

                                if (!CheckOverlapAtPosition(golemPrefab, testPos1, mask) &&
                                    !CheckOverlapAtPosition(rangedPrefab, testPos2, mask))
                                {
                                    pos1 = testPos1;
                                    pos2 = testPos2;
                                    cell1 = GetClosestCell(plat1, x1);
                                    cell2 = GetClosestCell(plat2, x2);
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
        }
        else
        {
            // Same platform
            foreach (int i in platIndices1)
            {
                PlatformInfo plat = platforms[i];
                if (plat.width < (golemWidth + rangedWidth)) continue;

                float minX1 = plat.leftEdgeX + golemWidth / 2f;
                float maxX1 = plat.rightEdgeX - golemWidth / 2f;
                float minX2 = plat.leftEdgeX + rangedWidth / 2f;
                float maxX2 = plat.rightEdgeX - rangedWidth / 2f;

                if (minX1 > maxX1 || minX2 > maxX2) continue;

                for (int attempt = 0; attempt < 50; attempt++)
                {
                    float x1 = Random.Range(minX1, maxX1);
                    float x2 = Random.Range(minX2, maxX2);

                    if (Mathf.Abs(x1 - x2) >= targetMinDistanceX)
                    {
                        Vector3 testPos1 = new Vector3(x1, plat.y + 2.0f, 0f);
                        Vector3 testPos2 = new Vector3(x2, plat.y + 2.0f, 0f);

                        if (!CheckOverlapAtPosition(golemPrefab, testPos1, mask) &&
                            !CheckOverlapAtPosition(rangedPrefab, testPos2, mask))
                        {
                            pos1 = testPos1;
                            pos2 = testPos2;
                            cell1 = GetClosestCell(plat, x1);
                            cell2 = GetClosestCell(plat, x2);
                            return true;
                        }
                    }
                }
            }
        }

        return false;
    }

    private IEnumerator SummonRoutine()
    {
        // 1. Pause Boss AI and stop velocity
        nBoss.isRunning = false;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // Play summon animation Cast-NoEffect on Boss
        if (animator != null)
        {
            animator.Play("Cast-NoEffect");
        }

        // Gather platforms
        List<PlatformInfo> allPlatforms = GetPlatforms();
        
        List<PlatformInfo> monsterPlatforms = new List<PlatformInfo>();
        List<PlatformInfo> heartPlatforms = new List<PlatformInfo>();
        
        foreach (var plat in allPlatforms)
        {
            if (plat.y >= 4)
            {
                heartPlatforms.Add(plat);
            }
            else
            {
                monsterPlatforms.Add(plat);
            }
        }
        
        // Fallbacks in case one of the lists is empty
        if (monsterPlatforms.Count == 0) monsterPlatforms = allPlatforms;
        if (heartPlatforms.Count == 0) heartPlatforms = allPlatforms;
        
        Vector3 pos1 = Vector3.zero;
        Vector3 pos2 = Vector3.zero;
        Vector3 posHeart = Vector3.zero;
        Vector3Int cell1 = Vector3Int.zero;
        Vector3Int cell2 = Vector3Int.zero;
        
        float golemWidth = GetColliderWidth(golemPrefab);
        float rangedWidth = GetColliderWidth(rangedPrefab);
        float minDistanceX = (golemWidth + rangedWidth) * 0.5f + 1.5f; // padding of 1.5 units
        LayerMask mask = LayerMask.GetMask("Ground", "Wall", "Enemy", "Player");
        
        bool found = false;
        
        // Step 1: Different platforms, full distance
        found = FindPositions(monsterPlatforms, golemWidth, rangedWidth, minDistanceX, true, mask, out pos1, out pos2, out cell1, out cell2);
        
        // Step 2: Same platform, full distance
        if (!found)
        {
            found = FindPositions(monsterPlatforms, golemWidth, rangedWidth, minDistanceX, false, mask, out pos1, out pos2, out cell1, out cell2);
        }
        
        // Step 3: Different platforms, relaxed distance
        if (!found)
        {
            float relaxedMinDist = (golemWidth + rangedWidth) * 0.5f + 0.2f;
            found = FindPositions(monsterPlatforms, golemWidth, rangedWidth, relaxedMinDist, true, mask, out pos1, out pos2, out cell1, out cell2);
        }
        
        // Step 4: Same platform, relaxed distance
        if (!found)
        {
            float relaxedMinDist = (golemWidth + rangedWidth) * 0.5f + 0.2f;
            found = FindPositions(monsterPlatforms, golemWidth, rangedWidth, relaxedMinDist, false, mask, out pos1, out pos2, out cell1, out cell2);
        }
        
        // Step 5: Fallback to defaults
        if (!found)
        {
            Debug.LogWarning("[BossSummoner] Could not find any valid spawn positions satisfying all constraints. Falling back to default positions.");
            pos1 = new Vector3(-5f, 1.5f, 0f);
            pos2 = new Vector3(5f, 1.5f, 0f);
            cell1 = Vector3Int.zero;
            cell2 = Vector3Int.zero;
        }

        // Select a random cell from all heart platforms for the heart
        List<Vector3Int> allHeartCells = new List<Vector3Int>();
        foreach (var plat in heartPlatforms)
        {
            allHeartCells.AddRange(plat.cells);
        }
        
        Vector3Int cellHeart = Vector3Int.zero;
        if (allHeartCells.Count > 0)
        {
            cellHeart = allHeartCells[Random.Range(0, allHeartCells.Count)];
            posHeart = platformTilemap.GetCellCenterWorld(cellHeart) + new Vector3(0f, 1.5f, 0f);
        }
        else
        {
            posHeart = new Vector3(0f, 1.5f, 0f);
        }

        Debug.Log("[BossSummoner] Spawning portal 1 (Golem) at: " + pos1 + " and portal 2 (Ranged) at: " + pos2);

        // 2. Spawn Portals
        SpawnPortal(pos1, golemPrefab, cell1, true); // true = isGolem
        SpawnPortal(pos2, rangedPrefab, cell2, false); // false = isGolem

        // 3. Spawn Health Collectible on random heart platform
        if (healthCollectiblePrefab != null)
        {
            Instantiate(healthCollectiblePrefab, posHeart, Quaternion.identity);
            Debug.Log("[BossSummoner] Spawned heart platform health collectible at: " + posHeart);
        }

        // Wait for the boss's animation to complete (approx 2 seconds)
        yield return new WaitForSeconds(2.0f);

        // 4. Resume Boss AI
        nBoss.isRunning = true;
    }

    private void SpawnPortal(Vector3 position, GameObject monsterPrefab, Vector3Int cellPos, bool isGolem)
    {
        if (monsterPrefab == null) return;

        // Create portal GameObject
        GameObject portal = new GameObject("SummonPortal");
        portal.transform.position = position;
        portal.transform.localScale = new Vector3(8f, 8f, 1f); // Set appropriate portal scale

        var sr = portal.AddComponent<SpriteRenderer>();
        sr.sortingLayerName = "Foreground";
        sr.sortingOrder = 5;

        var portalAnim = portal.AddComponent<Animator>();
        portalAnim.runtimeAnimatorController = bossAnimatorController != null ? bossAnimatorController : animator.runtimeAnimatorController;
        portalAnim.Play("Spell-NoEffect"); // Spell-NoEffect is the portal opening animation

        // Add helper script to manage spawning and cleanup
        var portalScript = portal.AddComponent<SummonPortalHelper>();
        portalScript.Setup(monsterPrefab, enemyPatrolPrefab, healthCollectiblePrefab, cellPos, isGolem, platformTilemap);
    }
}

public class SummonPortalHelper : MonoBehaviour
{
    private GameObject monsterPrefab;
    private GameObject patrolPrefab;
    private GameObject collectiblePrefab;
    private Vector3Int cellPos;
    private bool isGolem;
    private Tilemap platformTilemap;

    public void Setup(GameObject prefab, GameObject patrol, GameObject collectible, Vector3Int cell, bool golem, Tilemap tilemap)
    {
        monsterPrefab = prefab;
        patrolPrefab = patrol;
        collectiblePrefab = collectible;
        cellPos = cell;
        isGolem = golem;
        platformTilemap = tilemap;
    }

    private void Start()
    {
        StartCoroutine(SpawnSequence());
    }

    private IEnumerator SpawnSequence()
    {
        Debug.Log("[SummonPortal] Portal opened at: " + transform.position + ". Preparing to spawn: " + (monsterPrefab != null ? monsterPrefab.name : "null"));
        // Wait for portal to open in the animation (e.g. 1.0 second)
        yield return new WaitForSeconds(1.0f);

        // Spawn the monster
        if (monsterPrefab != null)
        {
            GameObject spawnedObject = null;

            if (isGolem && patrolPrefab != null)
            {
                // Find platform edges for patrol range
                float leftEdgeX = transform.position.x - 2f;
                float rightEdgeX = transform.position.x + 2f;

                if (platformTilemap != null)
                {
                    int leftX = cellPos.x;
                    while (platformTilemap.HasTile(new Vector3Int(leftX - 1, cellPos.y, 0)))
                    {
                        leftX--;
                    }
                    leftEdgeX = platformTilemap.GetCellCenterWorld(new Vector3Int(leftX, cellPos.y, 0)).x - 0.5f;

                    int rightX = cellPos.x;
                    while (platformTilemap.HasTile(new Vector3Int(rightX + 1, cellPos.y, 0)))
                    {
                        rightX++;
                    }
                    rightEdgeX = platformTilemap.GetCellCenterWorld(new Vector3Int(rightX, cellPos.y, 0)).x + 0.5f;
                }

                // Instantiate patrol container
                GameObject patrolObj = Instantiate(patrolPrefab, transform.position, Quaternion.identity);
                patrolObj.name = "EnemyPatrol(Summoned)";

                // Set edge positions
                Transform leftEdgeTrans = patrolObj.transform.Find("LeftEdge");
                Transform rightEdgeTrans = patrolObj.transform.Find("RightEdge");
                if (leftEdgeTrans != null) leftEdgeTrans.position = new Vector3(leftEdgeX, transform.position.y, 0f);
                if (rightEdgeTrans != null) rightEdgeTrans.position = new Vector3(rightEdgeX, transform.position.y, 0f);

                // Instantiate Golem as child of patrolObj
                GameObject golem = Instantiate(monsterPrefab, transform.position, Quaternion.identity, patrolObj.transform);
                golem.SetActive(true);
                spawnedObject = golem;

                // Setup EnemyPatrol component
                EnemyPatrol patrolScript = patrolObj.GetComponent<EnemyPatrol>();
                if (patrolScript != null)
                {
                    var type = typeof(EnemyPatrol);
                    type.GetField("enemy", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(patrolScript, golem.transform);
                    type.GetField("anim", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(patrolScript, golem.GetComponent<Animator>());
                    type.GetField("leftEdge", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(patrolScript, leftEdgeTrans);
                    type.GetField("rightEdge", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(patrolScript, rightEdgeTrans);
                    type.GetField("speed", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(patrolScript, 2.0f);
                    type.GetField("idleDuration", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(patrolScript, 1.0f);
                    
                    // Enable patrol
                    patrolScript.enabled = true;
                }
                
                Debug.Log("[SummonPortal] Spawned Golem inside Patrol at " + transform.position + " with patrol range: " + leftEdgeX + " to " + rightEdgeX);
            }
            else
            {
                // Instantiate stationary ranged enemy
                spawnedObject = Instantiate(monsterPrefab, transform.position, Quaternion.identity);
                spawnedObject.SetActive(true);

                // Adjust position so the child MoonPebbleGolem is exactly at the portal position
                Transform pebbleGolem = spawnedObject.transform.Find("MoonPebbleGolem");
                if (pebbleGolem != null)
                {
                    // First determine scale/flip
                    GameObject player = GameObject.FindGameObjectWithTag("Player");
                    Vector3 scale = spawnedObject.transform.localScale;
                    if (player != null)
                    {
                        if (spawnedObject.transform.position.x > player.transform.position.x)
                        {
                            scale.x = -Mathf.Abs(scale.x);
                        }
                        else
                        {
                            scale.x = Mathf.Abs(scale.x);
                        }
                        spawnedObject.transform.localScale = scale;
                    }

                    // Offset parent position so child is at transform.position
                    Vector3 golemLocalPos = pebbleGolem.localPosition;
                    Vector3 worldOffset = Vector3.Scale(golemLocalPos, scale);
                    spawnedObject.transform.position = transform.position - worldOffset;

                    // Prevent it from falling through trigger platforms
                    Rigidbody2D golemRb = pebbleGolem.GetComponent<Rigidbody2D>();
                    if (golemRb != null)
                    {
                        golemRb.gravityScale = 0f;
                        golemRb.linearVelocity = Vector2.zero;
                        golemRb.bodyType = RigidbodyType2D.Kinematic; // Make it Kinematic so it hovers
                    }
                }
                Debug.Log("[SummonPortal] Spawned RangedEnemyHolder at offset position: " + spawnedObject.transform.position);
            }

            // Adjust Golem scale to face the player (RangedEnemyHolder scale is handled above)
            if (spawnedObject != null && isGolem)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    Vector3 scale = spawnedObject.transform.localScale;
                    if (spawnedObject.transform.position.x > player.transform.position.x)
                    {
                        scale.x = -Mathf.Abs(scale.x);
                    }
                    else
                    {
                        scale.x = Mathf.Abs(scale.x);
                    }
                    spawnedObject.transform.localScale = scale;
                }
            }

            // Add EnemyDeathTrigger script to handle patrol stopping, remains cleanup (5s), and health collectible drops
            if (spawnedObject != null)
            {
                // For Golem, attach to spawnedObject (which is Golem)
                // For RangedEnemyHolder, attach to the child MoonPebbleGolem (which has the Health component!)
                GameObject targetForTrigger = isGolem ? spawnedObject : spawnedObject.transform.Find("MoonPebbleGolem").gameObject;
                var deathTrigger = targetForTrigger.AddComponent<EnemyDeathTrigger>();
                deathTrigger.Setup(collectiblePrefab, 0.45f);
            }
        }

        // Wait for portal to close/fade (e.g. another 1.0 second)
        yield return new WaitForSeconds(1.0f);

        // Self destroy portal
        Destroy(gameObject);
    }
}

public class EnemyDeathTrigger : MonoBehaviour
{
    private Health health;
    private bool hasSpawned = false;
    private GameObject collectiblePrefab;
    private float spawnChance = 0.45f;

    public void Setup(GameObject prefab, float chance)
    {
        collectiblePrefab = prefab;
        spawnChance = chance;
    }

    private void Start()
    {
        health = GetComponent<Health>();
        if (health == null)
        {
            health = GetComponentInChildren<Health>();
        }
    }

    private void Update()
    {
        if (health != null && !hasSpawned)
        {
            // Use reflection to read the private 'dead' field of the Health component.
            // This guarantees we only trigger when the enemy plays its death animation,
            // avoiding any initial static player health sharing synchronization bugs.
            bool isDead = (bool)typeof(Health).GetField("dead", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(health);

            if (isDead)
            {
                hasSpawned = true;
                
                // 1. Instantly disable EnemyPatrol on parent to stop Golem patrol movement immediately on death
                var patrol = GetComponentInParent<EnemyPatrol>();
                if (patrol != null)
                {
                    patrol.enabled = false;
                }

                // 2. Drop health collectible (60% chance)
                if (Random.value <= spawnChance && collectiblePrefab != null)
                {
                    // Spawn slightly offset from the enemy's center
                    Instantiate(collectiblePrefab, transform.position + new Vector3(0f, 0.2f, 0f), Quaternion.identity);
                    Debug.Log("[EnemyDeathTrigger] Spawned health collectible upon enemy death.");
                }

                // 3. Destroy remains (summoned patrol container or the enemy itself) after 5 seconds
                GameObject objectToDestroy = patrol != null ? patrol.gameObject : (transform.parent != null ? transform.parent.gameObject : gameObject);
                Destroy(objectToDestroy, 5f);
                Debug.Log("[EnemyDeathTrigger] Scheduled destruction of remains in 5 seconds.");
            }
        }
    }
}

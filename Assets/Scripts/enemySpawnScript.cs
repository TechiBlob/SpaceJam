using UnityEngine;
using Cinemachine;
using System.IO;
using System.Collections.Generic;
using NUnit.Framework;

public class EnemySpawner : MonoBehaviour
{
    public CinemachineSmoothPath path;

    public Transform player;
    public GameObject enemyPrefab;

    public float spawnInterval = 50f; // Now in world units along the path
    public float spawnAheadDistance = 50f;
    public int startDensity, endDensity;
    private int density = 5;

    private Vector2 offsetRangeX = new Vector2(-24f, 24f);
    private Vector2 offsetRangeY = new Vector2(-23f, 23f);
    private Vector2Int gridSize = new Vector2Int(6, 6);

    private float lastSpawnDistance;
    void Start()
    {
        Debug.Log("EnemySpawner started");
        // Initialize last spawn distance to player's starting position
        path.InvalidateDistanceCache();
        lastSpawnDistance = path.FromPathNativeUnits(path.FindClosestPoint(player.position, 0, -1, 10), CinemachinePathBase.PositionUnits.Distance);
    }
    void Update()
    {
        path.InvalidateDistanceCache();
        float currentDistance = path.FromPathNativeUnits(path.FindClosestPoint(player.position, 0, -1, 10), CinemachinePathBase.PositionUnits.Distance);

        if (currentDistance >= lastSpawnDistance + spawnInterval)
        {
            lastSpawnDistance = currentDistance;
            //recalculate density based on player progress
            float progress = currentDistance / path.PathLength;
            density = startDensity + Mathf.RoundToInt((endDensity - startDensity) * progress);
            Debug.Log(density);
            SpawnGroup();
        }
    }
    private HashSet<Vector2Int> genEnemyPositions()
    {
        // ensure no two positions are the same
        HashSet<Vector2Int> positions = new HashSet<Vector2Int>();
        while (positions.Count < density && positions.Count < gridSize.x * gridSize.y)
        {
            Vector2Int pos = new Vector2Int(
                Random.Range(0, gridSize.x),
                Random.Range(0, gridSize.y)
            );
            positions.Add(pos);
        }
        return positions;
    }
    void SpawnGroup()
    {
        if (path == null || player == null) return;
        Vector3 enemySpawnPos = MoveAlongPath(path, player.position, spawnAheadDistance);
        HashSet<Vector2Int> positions = genEnemyPositions();
        foreach (Vector2Int pos in positions)
        {
            Vector2 randomOffset = new Vector2(
                Mathf.Lerp(offsetRangeX.x, offsetRangeX.y, (float)pos.x / (gridSize.x - 1)),
                Mathf.Lerp(offsetRangeY.x, offsetRangeY.y, (float)pos.y / (gridSize.y - 1))
            );

            GameObject enemy = Instantiate(enemyPrefab, enemySpawnPos + (Vector3)randomOffset, Quaternion.identity);

            EnemyPathFollower follower = enemy.GetComponent<EnemyPathFollower>();
            follower.path = path;
            follower.offset = randomOffset;
        }
    }
    public static float ProgressAlongPath(CinemachineSmoothPath path, Vector3 worldPos)
    {
        // Ensure distance cache is valid
        path.InvalidateDistanceCache();

        // Convert world position -> path distance (world units)
        float currentDistance = path.FromPathNativeUnits(path.FindClosestPoint(worldPos, 0, -1, 10), CinemachinePathBase.PositionUnits.Distance);
        Debug.Log($"Current distance along path: {currentDistance / path.PathLength}");
        return currentDistance / path.PathLength;
    }
    public static Vector3 MoveAlongPath(CinemachineSmoothPath path, Vector3 worldPos, float distanceOffset)
    {
        // Ensure distance cache is valid
        path.InvalidateDistanceCache();

        // 1. Convert world position -> path distance (world units)
        float currentDistance = path.FromPathNativeUnits(path.FindClosestPoint(worldPos, 0, -1, 10), CinemachinePathBase.PositionUnits.Distance);

        // 2. Add offset in world units
        float targetDistance = currentDistance + distanceOffset;

        // Clamp or wrap if desired
        float max = path.PathLength;
        targetDistance = Mathf.Repeat(targetDistance, max);

        // 3. Convert path distance -> world position
        return path.EvaluatePositionAtUnit(
            targetDistance,
            CinemachinePathBase.PositionUnits.Distance
        );
    }
}
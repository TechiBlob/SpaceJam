using System.Collections;
using UnityEngine;

public class DemoPilot : MonoBehaviour
{
    [Header("Movement Bounds")]
    [SerializeField] private float minX = -4f;
    [SerializeField] private float maxX = 4f;

    [Header("Motion")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float decisionInterval = 0.20f;
    [SerializeField] private float randomWanderChance = 0.30f;

    [Header("Obstacle Avoidance")]
    [SerializeField] private string obstacleTag = "Obstacle";
    [SerializeField] private float lookAheadDistance = 18f;
    [SerializeField] private float dangerWidth = 2.2f;
    [SerializeField] private float dodgeAmount = 2.5f;

    private float targetX;

    private void OnEnable()
    {
        targetX = transform.position.x;
        StartCoroutine(ThinkLoop());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private void Update()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.MoveTowards(pos.x, targetX, moveSpeed * Time.deltaTime);
        transform.position = pos;
    }

    private IEnumerator ThinkLoop()
    {
        while (true)
        {
            ChooseTarget();
            yield return new WaitForSeconds(decisionInterval);
        }
    }

    private void ChooseTarget()
    {
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag(obstacleTag);

        GameObject closestThreat = null;
        float closestZ = float.PositiveInfinity;

        foreach (GameObject obstacle in obstacles)
        {
            if (obstacle == null) continue;

            Vector3 obstaclePos = obstacle.transform.position;
            float dz = obstaclePos.z - transform.position.z;
            float dx = Mathf.Abs(obstaclePos.x - transform.position.x);

            if (dz > 0f && dz < lookAheadDistance && dx < dangerWidth)
            {
                if (dz < closestZ)
                {
                    closestZ = dz;
                    closestThreat = obstacle;
                }
            }
        }

        if (closestThreat != null)
        {
            if (closestThreat.transform.position.x >= transform.position.x)
            {
                targetX = Mathf.Clamp(transform.position.x - dodgeAmount, minX, maxX);
            }
            else
            {
                targetX = Mathf.Clamp(transform.position.x + dodgeAmount, minX, maxX);
            }

            return;
        }

        if (Mathf.Abs(transform.position.x - targetX) < 0.15f && Random.value < randomWanderChance)
        {
            targetX = Random.Range(minX, maxX);
        }
    }
}
using UnityEngine;
using Cinemachine;

public class EnemyPathFollower : MonoBehaviour
{
    public CinemachineSmoothPath path;
    public CinemachineDollyCart dolly;

    public float speed = 5f;          // world units per second
    public float randSpeedMult = 0.95f;
    private float actualSpeed;
    public Vector2 offset;            // x = sideways, y = vertical

    private float distance;

    public void SetDistance(float d)
    {
        distance = d;
    }
    void Start()
    {
        distance = path.FromPathNativeUnits(path.FindClosestPoint(transform.position, 0, -1, 10), CinemachinePathBase.PositionUnits.Distance);
        actualSpeed = speed * Random.Range(randSpeedMult, 1f+randSpeedMult);
    }
    private void die(){ Destroy(gameObject); }
    void Update()
    {
        if (path == null) return;

        // move along path using distance units
        distance += actualSpeed * Time.deltaTime;
        distance = Mathf.Repeat(distance, path.PathLength);

        // get base transform from path
        Vector3 pos = path.EvaluatePositionAtUnit(distance, CinemachinePathBase.PositionUnits.Distance);
        Quaternion rot = path.EvaluateOrientationAtUnit(distance, CinemachinePathBase.PositionUnits.Distance);

        // convert 2D offset to world space
        Vector3 worldOffset =
            rot * new Vector3(offset.x, offset.y, 0f);

        transform.position = pos + worldOffset;

        // face path direction
        transform.rotation = rot;

        if (distance <= (distanceUIScript.currentPos - 7) && PlayerMovement.isBoosted == false)
        {
            die();
        }

        else if (distance <= (distanceUIScript.currentPos - 12) && PlayerMovement.isBoosted == true)
        {
            die();
        }
    }
}
using UnityEngine;
using Cinemachine;

public class PathSpawner : MonoBehaviour
{
    public CinemachineSmoothPath path;
    public GameObject prefab;
    public float spacing = 10f;

    void Start()
    {
        SpawnAlongPath();
    }

    void SpawnAlongPath()
    {
        float length = path.PathLength;

        for (float d = 0; d <= length; d += spacing)
        {
            Vector3 pos = path.EvaluatePositionAtUnit(
                d,
                CinemachinePathBase.PositionUnits.Distance
            );

            Vector3 tangent = path.EvaluateTangentAtUnit(
                d,
                CinemachinePathBase.PositionUnits.Distance
            ).normalized;

            // rotation where object is perpendicular to the path
            Quaternion rot = Quaternion.LookRotation(Vector3.Cross(Vector3.up, tangent), Vector3.up);
            //add 90 degree to y roatation
            rot *= Quaternion.Euler(0, 90, 0);
            Instantiate(prefab, pos, rot, transform);
        }
    }
}
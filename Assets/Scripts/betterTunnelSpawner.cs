using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class PathTunnelGenerator : MonoBehaviour
{
    public CinemachineSmoothPath path;

    [Header("Tunnel Shape")]
    public float radius = 80f;
    public int radialSegments = 16;

    [Header("Path Sampling")]
    public float ringSpacing = 2f;

    [Header("Texture Animation")]
    public Vector2 offsetVelocity;

    private Material mat;
    private Vector2 currentOffset;

    void Start()
    {
        GenerateTunnel();

        mat = GetComponent<MeshRenderer>().material;
    }

    void Update()
    {
        if (mat == null) return;

        currentOffset += offsetVelocity * Time.deltaTime;
        mat.mainTextureOffset = currentOffset;
    }

    void GenerateTunnel()
    {
        if (path == null) return;

        Mesh mesh = new Mesh();
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Vector2> uvs = new List<Vector2>();

        float length = path.PathLength;
        int ringCount = Mathf.CeilToInt(length / ringSpacing) + 1;

        Vector3 prevUp = Vector3.up;

        for (int r = 0; r < ringCount; r++)
        {
            float dist = Mathf.Min(r * ringSpacing, length);

            Vector3 center = path.EvaluatePositionAtUnit(dist, CinemachinePathBase.PositionUnits.Distance);
            Vector3 tangent = path.EvaluateTangentAtUnit(dist, CinemachinePathBase.PositionUnits.Distance).normalized;

            Vector3 forward = tangent;
            Vector3 right = Vector3.Cross(prevUp, forward).normalized;

            if (right.sqrMagnitude < 0.001f)
                right = Vector3.Cross(Vector3.up, forward).normalized;

            Vector3 up = Vector3.Cross(forward, right).normalized;
            prevUp = up;

            for (int i = 0; i <= radialSegments; i++)
            {
                float t = (float)i / radialSegments;
                float angle = t * Mathf.PI * 2f;

                Vector3 offset =
                    Mathf.Cos(angle) * right * radius +
                    Mathf.Sin(angle) * up * radius;

                vertices.Add(center + offset);
                uvs.Add(new Vector2(t, (float)r / ringCount));
            }
        }

        int vertsPerRing = radialSegments + 1;

        for (int r = 0; r < ringCount - 1; r++)
        {
            int ringStart = r * vertsPerRing;
            int nextRingStart = (r + 1) * vertsPerRing;

            for (int i = 0; i < radialSegments; i++)
            {
                int a = ringStart + i;
                int b = ringStart + i + 1;
                int c = nextRingStart + i;
                int d = nextRingStart + i + 1;

                triangles.Add(a);
                triangles.Add(c);
                triangles.Add(b);

                triangles.Add(b);
                triangles.Add(c);
                triangles.Add(d);
            }
        }

        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.SetUVs(0, uvs);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
    }
}
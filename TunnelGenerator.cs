using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(MeshFilter), typeof(MeshCollider))]
public class TunnelGenerator : MonoBehaviour
{
    [Header("Tunnel Settings")]
    public float internalRadius = 2f;  // قطر الفراغ بالوسط
    public float thickness = 0.5f;     // السماكة (الجدار)
    public float length = 10f;         // طول النفق
    
    [Range(8, 32)]
    public int smoothness = 16;       // مدى نعومة الدائرة

    private MeshFilter meshFilter;
    private MeshCollider meshCollider;

    void Update()
    {
        if (!Application.isPlaying)
        {
            GenerateTube();
        }
    }

    void GenerateTube()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshCollider = GetComponent<MeshCollider>();

        Mesh mesh = new Mesh();
        mesh.name = "TubeMesh";

        float outerRadius = internalRadius + thickness;
        int vertexCount = smoothness * 4;
        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[smoothness * 12];

        for (int i = 0; i < smoothness; i++)
        {
            float angle = (float)i / smoothness * Mathf.PI * 2f;
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);

            int baseIdx = i * 4;
            // نقاط الدائرة الداخلية
            vertices[baseIdx] = new Vector3(cos * internalRadius, sin * internalRadius, 0);
            vertices[baseIdx + 1] = new Vector3(cos * internalRadius, sin * internalRadius, length);
            // نقاط الدائرة الخارجية
            vertices[baseIdx + 2] = new Vector3(cos * outerRadius, sin * outerRadius, 0);
            vertices[baseIdx + 3] = new Vector3(cos * outerRadius, sin * outerRadius, length);

            int triIdx = i * 12;
            int next = ((i + 1) % smoothness) * 4;

            // رسم الجدار الداخلي (المفرغ)
            triangles[triIdx] = baseIdx;
            triangles[triIdx + 1] = next + 1;
            triangles[triIdx + 2] = next;
            triangles[triIdx + 3] = baseIdx;
            triangles[triIdx + 4] = baseIdx + 1;
            triangles[triIdx + 5] = next + 1;

            // رسم الجدار الخارجي
            triangles[triIdx + 6] = baseIdx + 2;
            triangles[triIdx + 7] = next + 2;
            triangles[triIdx + 8] = next + 3;
            triangles[triIdx + 9] = baseIdx + 2;
            triangles[triIdx + 10] = next + 3;
            triangles[triIdx + 11] = baseIdx + 3;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        meshFilter.sharedMesh = mesh;
        meshCollider.sharedMesh = mesh;
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MarchingCubesExample : MonoBehaviour
{
    private Mesh marchingCubesMesh;
    private float[] cubeValues;
    
    void Start()
    {
        DrawCubeWireFrame();
        InitMarchingCubes();
        DrawIndicateSphere();
    }

    // Update is called once per frame
    void Update()
    {
        CheckIndicateCubeCornerChange();
    }
    
    void DrawCubeWireFrame()
    {
        GameObject cubeWireFrame = new GameObject("CubeWireFrame");
        cubeWireFrame.transform.SetParent(transform);
        var meshFilter = cubeWireFrame.AddComponent<MeshFilter>();
        var meshRenderer = cubeWireFrame.AddComponent<MeshRenderer>();
        meshRenderer.material = new Material(Shader.Find("Unlit/Color"));
        Mesh mesh = new Mesh();
        meshFilter.mesh = mesh;

        List<Vector3> vertices = new List<Vector3>();
        List<int> indices = new List<int>();

        float cubeSize = 1f;
        float halfSize = cubeSize / 2f;
        Vector3[] cornerPoint = new[]
        {
            new Vector3(-halfSize, -halfSize, -halfSize),
            new Vector3(halfSize, -halfSize, -halfSize),
            new Vector3(halfSize, -halfSize, halfSize),
            new Vector3(-halfSize, -halfSize, halfSize),
            new Vector3(-halfSize, halfSize, -halfSize),
            new Vector3(halfSize, halfSize, -halfSize),
            new Vector3(halfSize, halfSize, halfSize),
            new Vector3(-halfSize, halfSize, halfSize),
        };
        
        List<List<Vector3>> lineList = new List<List<Vector3>>()
        {
            new List<Vector3>() { cornerPoint[0], cornerPoint[1] },
            new List<Vector3>() { cornerPoint[1], cornerPoint[2] },
            new List<Vector3>() { cornerPoint[2], cornerPoint[3] },
            new List<Vector3>() { cornerPoint[3], cornerPoint[0] },
            new List<Vector3>() { cornerPoint[4], cornerPoint[5] },
            new List<Vector3>() { cornerPoint[5], cornerPoint[6] },
            new List<Vector3>() { cornerPoint[6], cornerPoint[7] },
            new List<Vector3>() { cornerPoint[7], cornerPoint[4] },
            new List<Vector3>() { cornerPoint[0], cornerPoint[4] },
            new List<Vector3>() { cornerPoint[1], cornerPoint[5] },
            new List<Vector3>() { cornerPoint[2], cornerPoint[6] },
            new List<Vector3>() { cornerPoint[3], cornerPoint[7] },
        };
        
        foreach (var data in lineList)
        {
            vertices.Add(data[0]);
            vertices.Add(data[1]);
            indices.Add(indices.Count);
            indices.Add(indices.Count);
        }                                                                                                                 
                  
  
        mesh.SetVertices(vertices);
        mesh.SetIndices(indices, MeshTopology.Lines, 0);
        mesh.RecalculateBounds();
    }

    void InitMarchingCubes()
    {
        GameObject marchingCubes = new GameObject("MarchingCubes");
        marchingCubes.transform.SetParent(transform);
        var meshRenderer = marchingCubes.AddComponent<MeshRenderer>();
        meshRenderer.material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        meshRenderer.material.color = Color.red;
        var meshFilter = marchingCubes.AddComponent<MeshFilter>();
        Mesh mesh = new Mesh();
        mesh.name = "Marching Cubes Mesh";
        meshFilter.mesh = mesh;
        marchingCubesMesh = mesh;

        cubeValues = new float[8];
        cubeValues[0] = 1;
        cubeValues[1] = 1;
        cubeValues[2] = 1;
        cubeValues[3] = 1;
        
        cubeValues[4] = 1;
        cubeValues[5] = 1;
        cubeValues[6] = 1;
        cubeValues[7] = 1;
        
        DrawMachingCubes(cubeValues);
    }
    
    void DrawMachingCubes(float[] cubeValues)
    {
        marchingCubesMesh.Clear();
        
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        
        float isoValue = 0f;
        
        int configIndex = 0;
        for (int i = 0; i < 8; i++)
        {
            if (cubeValues[i] < isoValue) 
                configIndex |= (1 << i);
        }
        
        int edgeMask = MarchingCubesData.edgeTable[configIndex];
        if (edgeMask == 0) return;
        
        int[] edgeVertexIndices = new int[12];
        for (int edge = 0; edge < 12; edge++)
        {
            if ((edgeMask & (1 << edge)) == 0)
            {
                edgeVertexIndices[edge] = -1;
                continue;
            }
            
            Vector3 vertexPos = CalculateEdgeVertex(edge);
            vertices.Add(vertexPos);
            int newIndex = vertices.Count - 1;
            edgeVertexIndices[edge] = newIndex;
        }
        
        for (int i = 0; i < 16; i += 3)
        {
            if (i == 15) break;
            
            int edge0 = MarchingCubesData.triTable[configIndex, i];
            int edge1 = MarchingCubesData.triTable[configIndex, i + 1];
            int edge2 = MarchingCubesData.triTable[configIndex, i + 2];
                        
            if (edge0 == -1 || edge1 == -1 || edge2 == -1)
                break;
                        
            triangles.Add(edgeVertexIndices[edge0]);
            triangles.Add(edgeVertexIndices[edge1]);
            triangles.Add(edgeVertexIndices[edge2]);
        }
        
        marchingCubesMesh.vertices = vertices.ToArray();
        marchingCubesMesh.triangles = triangles.ToArray();
        marchingCubesMesh.RecalculateNormals();
        marchingCubesMesh.RecalculateBounds();
        marchingCubesMesh.RecalculateTangents();
    }

    Vector3 CalculateEdgeVertex(int edgeIndex)
    {
        int v0 = MarchingCubesData.edgeConnections[edgeIndex, 0];
        int v1 = MarchingCubesData.edgeConnections[edgeIndex, 1];

        Vector3 pos0 = GetPos(v0);
        Vector3 pos1 = GetPos(v1);

        return (pos0 + pos1) / 2;
    }
    
    Vector3 GetPos(int vertexIndex)
    {
        int x = (vertexIndex == 1 || vertexIndex == 2 || vertexIndex == 5 || vertexIndex == 6) ? 1 : 0;
        int y = vertexIndex > 3 ? 1 : 0;
        int z = (vertexIndex == 2 || vertexIndex == 3 || vertexIndex == 6 || vertexIndex == 7) ? 1 : 0;
        return new Vector3(x - 0.5f, y - 0.5f, z - 0.5f);
    }

    void DrawIndicateSphere()
    {
        GameObject indicate = new GameObject("Indicate");
        indicate.transform.SetParent(transform);
        for (int i = 0; i < 8; i++)
        {
            var corner = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            corner.transform.SetParent(indicate.transform);
            corner.transform.position = GetPos(i);
            corner.name = "IndicateCorner_" + i;
            float scale = 0.05f;
            corner.transform.localScale = new Vector3(scale, scale, scale);
            MeshRenderer mr = corner.GetComponent<MeshRenderer>();
            mr.material.color = Color.green;
        }
    }

    void CheckIndicateCubeCornerChange()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
            {
                if (hit.collider is SphereCollider sc)
                {
                    string name = sc.transform.name;
                    int index = int.Parse(name.Split('_')[1]);
                    cubeValues[index] = cubeValues[index] == 1 ? -1 : 1;
                    sc.transform.GetComponent<MeshRenderer>().material.color =
                        cubeValues[index] == 1 ? Color.green : Color.red;
                    DrawMachingCubes(cubeValues);
                }
            }
        }
    }
    
    
}

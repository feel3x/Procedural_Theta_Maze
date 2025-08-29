using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Generates a theta maze as a polar grid, builds a mesh with thick walls and endpoint caps.
/// Supports runtime toggling of walls for dynamic difficulty.
/// </summary>
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class ThetaMazeMesh : MonoBehaviour
{
    [System.Serializable]
    public class Cell
    {
        public bool wallInward = true;
        public bool wallOutward = true;
        public bool wallClockwise = true;
        public bool wallCounterClockwise = true;
    }

    [Header("Maze Parameters")]
    public int rings = 5;
    public int segments = 12;
    public float ringSpacing = 1f;

    [Header("Wall Visuals")]
    public float wallThickness = 0.1f;
    public float wallHeight = 2f;
    public float capRadius = 0.1f;

    public int amountWallsRemoved = 20;

    public bool drawGizmoVisualization = false;

    public Material progressIndicatorMaterial;

    public Dictionary<Vector2Int, Item> spawnedItems = new Dictionary<Vector2Int, Item>();

    public Cell[,] maze;
    private MeshFilter meshFilter;
    private MeshCollider meshCollider;

    public void StartGeneration()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshCollider = GetComponent<MeshCollider>();

        GenerateMaze();
        RemoveRandomWalls(amountWallsRemoved);
        BuildMazeMesh();
        BuildProgressIndicatorMesh();
    }

    #region Maze Generation
    void GenerateMaze()
    {
        Random.InitState(GameManager.instance.currentSeed);
        // Initialize maze
        maze = new Cell[rings, segments];
        for (int r = 0; r < rings; r++)
        {
            for (int s = 0; s < segments; s++)
                maze[r, s] = new Cell();
        }

        // --- Keep center open ---
        for (int s = 0; s < segments; s++)
        {
            maze[0, s].wallInward = false;           // No inward walls at center
            maze[0, s].wallOutward = false;          // Optional: remove outward wall too for full center
            maze[0, s].wallClockwise = false;        // Optional: no walls around center
            maze[0, s].wallCounterClockwise = false; // Optional
        }

        // Carve maze via DFS
        CarveMaze(0, 0, new bool[rings, segments]);
    }

    void CarveMaze(int r, int s, bool[,] visited)
    {
        visited[r, s] = true;

        var directions = new (int dr, int ds)[]
        {
            (-1, 0), // inward
            (1, 0),  // outward
            (0, 1),  // clockwise
            (0, -1)  // counterclockwise
        };
        Shuffle(directions);

        foreach (var (dr, ds) in directions)
        {
            int nr = r + dr;
            int ns = (s + ds + segments) % segments; // wrap around

            if (nr < 0 || nr >= rings) continue;
            if (!visited[nr, ns])
            {
                RemoveWall(r, s, nr, ns);
                CarveMaze(nr, ns, visited);
            }
        }
    }

    void RemoveWall(int r1, int s1, int r2, int s2)
    {
        if (r2 == r1 + 1) // outward
        {
            maze[r1, s1].wallOutward = false;
            maze[r2, s2].wallInward = false;
        }
        else if (r2 == r1 - 1) // inward
        {
            maze[r1, s1].wallInward = false;
            maze[r2, s2].wallOutward = false;
        }
        else if ((s2 + segments - s1) % segments == 1) // clockwise
        {
            maze[r1, s1].wallClockwise = false;
            maze[r2, s2].wallCounterClockwise = false;
        }
        else if ((s1 + segments - s2) % segments == 1) // counterclockwise
        {
            maze[r1, s1].wallCounterClockwise = false;
            maze[r2, s2].wallClockwise = false;
        }
    }


    public void RemoveRandomWalls(int wallsToRemove)
    {
        int removed = 0;
        System.Random rng = new System.Random(GameManager.instance.currentSeed);

        while (removed < wallsToRemove)
        {
            // Pick random cell
            int r = rng.Next(0, rings);
            int s = rng.Next(0, segments);

            // Pick random neighbor direction
            int dir = rng.Next(0, 4); // 0=inward, 1=outward, 2=clockwise, 3=counterclockwise
            int nr = r;
            int ns = s;

            switch (dir)
            {
                case 0: nr = r - 1; break; // inward
                case 1: nr = r + 1; break; // outward
                case 2: ns = (s + 1) % segments; break; // clockwise
                case 3: ns = (s - 1 + segments) % segments; break; // counterclockwise
            }

            // Skip invalid cells (outside rings)
            if (nr < 0 || nr >= rings) continue;

            // Remove wall between (r,s) and (nr,ns)
            if (RemoveWallPair(r, s, nr, ns))
                removed++;
        }
    }
    bool RemoveWallPair(int r1, int s1, int r2, int s2)
    {
        // Determine relative position
        if (r2 == r1 + 1) // outward
        {
            if (maze[r1, s1].wallOutward)
            {
                maze[r1, s1].wallOutward = false;
                maze[r2, s2].wallInward = false;
                return true;
            }
        }
        else if (r2 == r1 - 1) // inward
        {
            if (maze[r1, s1].wallInward)
            {
                maze[r1, s1].wallInward = false;
                maze[r2, s2].wallOutward = false;
                return true;
            }
        }
        else if ((s2 + segments - s1) % segments == 1) // clockwise
        {
            if (maze[r1, s1].wallClockwise)
            {
                maze[r1, s1].wallClockwise = false;
                maze[r2, s2].wallCounterClockwise = false;
                return true;
            }
        }
        else if ((s1 + segments - s2) % segments == 1) // counterclockwise
        {
            if (maze[r1, s1].wallCounterClockwise)
            {
                maze[r1, s1].wallCounterClockwise = false;
                maze[r2, s2].wallClockwise = false;
                return true;
            }
        }

        return false; // wall already removed
    }

    void Shuffle<T>(T[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            T temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }
    #endregion

    #region Mesh Building
    void BuildMazeMesh()
    {

        Vector3[,] nodePositions = new Vector3[rings + 1, segments + 1];

        for (int r = 0; r <= rings; r++)
        {
            float radius = r * ringSpacing;
            for (int s = 0; s <= segments; s++)
            {
                float angle = (s % segments) * Mathf.Deg2Rad * (360f / segments);
                nodePositions[r, s] = new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
            }
        }


        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();
        List<Vector2> uvs = new List<Vector2>();

        float angleStep = 360f / segments;

        for (int r = 0; r < rings; r++)
        {
            for (int s = 0; s < segments; s++)
            {
                float innerRadius = r * ringSpacing;
                float outerRadius = (r + 1) * ringSpacing;

                float angle0 = s * angleStep * Mathf.Deg2Rad;
                float angle1 = ((s + 1) % segments) * angleStep * Mathf.Deg2Rad;

                // Corner points
                //Vector3 pInner0 = new Vector3(Mathf.Cos(angle0) * innerRadius, 0, Mathf.Sin(angle0) * innerRadius);
                //Vector3 pInner1 = new Vector3(Mathf.Cos(angle1) * innerRadius, 0, Mathf.Sin(angle1) * innerRadius);
                //Vector3 pOuter0 = new Vector3(Mathf.Cos(angle0) * outerRadius, 0, Mathf.Sin(angle0) * outerRadius);
                //Vector3 pOuter1 = new Vector3(Mathf.Cos(angle1) * outerRadius, 0, Mathf.Sin(angle1) * outerRadius);

                Vector3 pInner0 = nodePositions[r, s];
                Vector3 pInner1 = nodePositions[r, (s + 1) % segments];
                Vector3 pOuter0 = nodePositions[r + 1, s];
                Vector3 pOuter1 = nodePositions[r + 1, (s + 1) % segments];

                // Inward wall
                if (maze[r, s].wallInward && r > 0)
                    AddWall(verts, tris, uvs, pInner0, pInner1);

                // Outward wall
                if (maze[r, s].wallOutward)
                    AddWall(verts, tris, uvs, pOuter0, pOuter1);

                // Clockwise wall
                if (maze[r, s].wallClockwise)
                    AddWall(verts, tris, uvs, pOuter1, pInner1);

                // CounterClockwise wall
                if (maze[r, s].wallCounterClockwise)
                    AddWall(verts, tris, uvs, pInner0, pOuter0);

                if (r == 0)
                {
                    maze[0, s].wallInward = false; // no inward walls at center
                }

                // Add caps if this wall is an endpoint
                if (IsEndPoint(r, s))
                {
                    // After adding walls
                    if (!maze[r, s].wallOutward) AddCapAligned(verts, tris, uvs, pOuter0, pOuter1);
                    if (!maze[r, s].wallInward && r > 0) AddCapAligned(verts, tris, uvs, pInner1, pInner0);
                    if (!maze[r, s].wallClockwise) AddCapAligned(verts, tris, uvs, pOuter1, pInner1);
                    if (!maze[r, s].wallCounterClockwise) AddCapAligned(verts, tris, uvs, pInner0, pOuter0);
                }
            }
        }
        // Flip Y in vertex positions
        for (int i = 0; i < verts.Count; i++)
        {
            verts[i] = new Vector3(verts[i].x, -verts[i].y, verts[i].z);
        }
        // Reverse winding order
        for (int i = 0; i < tris.Count; i += 3)
        {
            int temp = tris[i];
            tris[i] = tris[i + 2];
            tris[i + 2] = temp;
        }

        Mesh mesh = new Mesh();
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);

        // Ensure UVs match vertex count (fallback zeros if missing)
        while (uvs.Count < verts.Count) uvs.Add(Vector2.zero);
        mesh.SetUVs(0, uvs);

        mesh.RecalculateNormals();
        meshFilter.mesh = mesh;
        meshCollider.sharedMesh = mesh;
    }

    void BuildProgressIndicatorMesh()
    {

        Vector3[,] nodePositions = new Vector3[rings + 1, segments + 1];

        for (int r = 0; r <= rings; r++)
        {
            float radius = r * ringSpacing;
            for (int s = 0; s <= segments; s++)
            {
                float angle = (s % segments) * Mathf.Deg2Rad * (360f / segments);
                nodePositions[r, s] = new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
            }
        }


        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();
        List<Vector2> uvs = new List<Vector2>();

        float angleStep = 360f / segments;

        for (int r = rings-1; r < rings; r++)
        {
            for (int s = 0; s < segments; s++)
            {
                float innerRadius = r * ringSpacing;
                float outerRadius = (r + 1) * ringSpacing;

                float angle0 = s * angleStep * Mathf.Deg2Rad;
                float angle1 = ((s + 1) % segments) * angleStep * Mathf.Deg2Rad;

                // Corner points
                //Vector3 pInner0 = new Vector3(Mathf.Cos(angle0) * innerRadius, 0, Mathf.Sin(angle0) * innerRadius);
                //Vector3 pInner1 = new Vector3(Mathf.Cos(angle1) * innerRadius, 0, Mathf.Sin(angle1) * innerRadius);
                //Vector3 pOuter0 = new Vector3(Mathf.Cos(angle0) * outerRadius, 0, Mathf.Sin(angle0) * outerRadius);
                //Vector3 pOuter1 = new Vector3(Mathf.Cos(angle1) * outerRadius, 0, Mathf.Sin(angle1) * outerRadius);

                Vector3 pInner0 = nodePositions[r, s];
                Vector3 pInner1 = nodePositions[r, (s + 1) % segments];
                Vector3 pOuter0 = nodePositions[r + 1, s];
                Vector3 pOuter1 = nodePositions[r + 1, (s + 1) % segments];

                // Inward wall
                //if (maze[r, s].wallInward && r > 0)
                //    AddWall(verts, tris, uvs, pInner0, pInner1);

                // Outward wall
                if (maze[r, s].wallOutward)
                    AddWall(verts, tris, uvs, pOuter0, pOuter1);

                // Clockwise wall
                //if (maze[r, s].wallClockwise)
                //    AddWall(verts, tris, uvs, pOuter1, pInner1);

                // CounterClockwise wall
                //if (maze[r, s].wallCounterClockwise)
                //    AddWall(verts, tris, uvs, pInner0, pOuter0);

                if (r == 0)
                {
                    maze[0, s].wallInward = false; // no inward walls at center
                }

                // Add caps if this wall is an endpoint
                //if (IsEndPoint(r, s))
                //{
                //    // After adding walls
                //    if (!maze[r, s].wallOutward) AddCapAligned(verts, tris, uvs, pOuter0, pOuter1);
                //    if (!maze[r, s].wallInward && r > 0) AddCapAligned(verts, tris, uvs, pInner1, pInner0);
                //    if (!maze[r, s].wallClockwise) AddCapAligned(verts, tris, uvs, pOuter1, pInner1);
                //    if (!maze[r, s].wallCounterClockwise) AddCapAligned(verts, tris, uvs, pInner0, pOuter0);
                //}
            }
        }

        Mesh mesh = new Mesh();
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);

        // Ensure UVs match vertex count (fallback zeros if missing)
        while (uvs.Count < verts.Count) uvs.Add(Vector2.zero);
        mesh.SetUVs(0, uvs);

        mesh.RecalculateNormals();

        GameObject progressIndicator = new GameObject();
        progressIndicator.name = "progressIndicatorMesh";
        MeshFilter newMF = progressIndicator.AddComponent<MeshFilter>();
        newMF.mesh = mesh;
        MeshRenderer newMR = progressIndicator.AddComponent<MeshRenderer>();
        newMR.material = progressIndicatorMaterial;
    }

    void AddWall(List<Vector3> verts, List<int> tris, List<Vector2> uvs, Vector3 a, Vector3 b)
    {
        int index = verts.Count;

        // Direction along wall
        Vector3 dir = (b - a).normalized;
        Vector3 perp = Vector3.Cross(Vector3.up, dir) * (wallThickness * 0.5f);

        // Define vertices (bottom rectangle + top rectangle)
        Vector3 a1 = a - perp;
        Vector3 a2 = a + perp;
        Vector3 b1 = b - perp;
        Vector3 b2 = b + perp;

        // Bottom vertices
        verts.Add(a1);
        verts.Add(b1);
        verts.Add(a2);
        verts.Add(b2);

        // Top vertices
        verts.Add(a1 + Vector3.up * wallHeight);
        verts.Add(b1 + Vector3.up * wallHeight);
        verts.Add(a2 + Vector3.up * wallHeight);
        verts.Add(b2 + Vector3.up * wallHeight);

        // Triangles (6 faces of box)
        // Front
        tris.Add(index + 0); tris.Add(index + 4); tris.Add(index + 1);
        tris.Add(index + 4); tris.Add(index + 5); tris.Add(index + 1);
        // Back
        tris.Add(index + 2); tris.Add(index + 3); tris.Add(index + 6);
        tris.Add(index + 6); tris.Add(index + 3); tris.Add(index + 7);
        // Left
        tris.Add(index + 0); tris.Add(index + 2); tris.Add(index + 4);
        tris.Add(index + 4); tris.Add(index + 2); tris.Add(index + 6);
        // Right
        tris.Add(index + 1); tris.Add(index + 5); tris.Add(index + 3);
        tris.Add(index + 5); tris.Add(index + 7); tris.Add(index + 3);
        // Top
        tris.Add(index + 4); tris.Add(index + 6); tris.Add(index + 5);
        tris.Add(index + 5); tris.Add(index + 6); tris.Add(index + 7);

        // UV placeholders
        for (int i = 0; i < 8; i++)
            uvs.Add(Vector2.zero);
    }

    void AddCapAligned(List<Vector3> verts, List<int> tris, List<Vector2> uvs, Vector3 start, Vector3 end)
    {
        // Midpoint of wall segment
        Vector3 center = start;//(start + end) * 0.5f;

        // Align cap along wall direction
        Vector3 dir = (end - start).normalized;
        Vector3 perp = Vector3.Cross(Vector3.up, dir);

        // Offset slightly outward so it touches wall thickness correctly
        center += perp * (wallThickness * 0.5f);

        // Build small vertical circle
        int index = verts.Count;
        int segmentsCap = 12;
        float angleStep = 360f / segmentsCap;

        // Bottom & top center
        verts.Add(center);
        uvs.Add(Vector2.zero);
        verts.Add(center + Vector3.up * wallHeight);
        uvs.Add(Vector2.zero);

        for (int i = 0; i < segmentsCap; i++)
        {
            float angle = Mathf.Deg2Rad * (i * angleStep);
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * capRadius;

            verts.Add(center + offset);
            uvs.Add(Vector2.zero);
            verts.Add(center + offset + Vector3.up * wallHeight);
            uvs.Add(Vector2.zero);
        }

        for (int i = 0; i < segmentsCap; i++)
        {
            int next = (i + 1) % segmentsCap;

            // Bottom
            tris.Add(index);
            tris.Add(index + 2 + next * 2);
            tris.Add(index + 2 + i * 2);

            // Top
            tris.Add(index + 1);
            tris.Add(index + 3 + i * 2);
            tris.Add(index + 3 + next * 2);

            // Side
            tris.Add(index + 2 + i * 2);
            tris.Add(index + 3 + i * 2);
            tris.Add(index + 2 + next * 2);

            tris.Add(index + 3 + i * 2);
            tris.Add(index + 3 + next * 2);
            tris.Add(index + 2 + next * 2);
        }
    }

    void AddCap(List<Vector3> verts, List<int> tris, Vector3 center, float radius)
    {
        int index = verts.Count;
        int segmentsCap = 12;
        float angleStep = 360f / segmentsCap;

        // Center bottom and top
        verts.Add(center);
        verts.Add(center + Vector3.up * wallHeight);

        for (int i = 0; i < segmentsCap; i++)
        {
            float angle = Mathf.Deg2Rad * (i * angleStep);
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;

            verts.Add(center + offset);
            verts.Add(center + offset + Vector3.up * wallHeight);
        }

        for (int i = 0; i < segmentsCap; i++)
        {
            int next = (i + 1) % segmentsCap;

            // Bottom face
            tris.Add(index);
            tris.Add(index + 2 + next * 2);
            tris.Add(index + 2 + i * 2);

            // Top face
            tris.Add(index + 1);
            tris.Add(index + 3 + i * 2);
            tris.Add(index + 3 + next * 2);

            // Side faces
            tris.Add(index + 2 + i * 2);
            tris.Add(index + 3 + i * 2);
            tris.Add(index + 2 + next * 2);

            tris.Add(index + 3 + i * 2);
            tris.Add(index + 3 + next * 2);
            tris.Add(index + 2 + next * 2);
        }
    }
    #endregion

    #region Endpoint Logic
    bool IsEndPoint(int r, int s)
    {
        // Example logic: endpoint if outward wall exists but inward doesn't (or vice versa)
        bool inward = maze[r, s].wallInward;
        bool outward = maze[r, s].wallOutward;
        bool cw = maze[r, s].wallClockwise;
        bool ccw = maze[r, s].wallCounterClockwise;

        // Endpoint = exactly one wall present
        int count = 0;
        if (inward) count++;
        if (outward) count++;
        if (cw) count++;
        if (ccw) count++;

        return count == 1; // Only one wall = endpoint
    }
    #endregion

    #region Dynamic Updates
    public void SetWallState(int r, int s, string wall, bool isOpen)
    {
        if (maze == null) return;
        switch (wall.ToLower())
        {
            case "inward": maze[r, s].wallInward = !isOpen; break;
            case "outward": maze[r, s].wallOutward = !isOpen; break;
            case "clockwise": maze[r, s].wallClockwise = !isOpen; break;
            case "counterclockwise": maze[r, s].wallCounterClockwise = !isOpen; break;
        }
        BuildMazeMesh();
    }
    #endregion

    public Vector3 CellToWorld(Vector2Int cell)
    {
        if (cell.x == -1)
            return transform.position;

        float radius = (cell.x + 0.5f) * ringSpacing;
        float angle = (360f / segments) * (cell.y + 0.5f);
        float rad = angle * Mathf.Deg2Rad;
        return transform.position + new Vector3(Mathf.Cos(rad) * radius, 0, Mathf.Sin(rad) * radius);
    }

#if UNITY_EDITOR
    //void OnDrawGizmos()
    //{
    //    if (maze == null) return;
    //    if (!drawGizmoVisualization) return; 

    //    Gizmos.color = Color.green; // Logical walls
    //    float angleStep = 360f / segments;

    //    // Draw lines for every wall
    //    for (int r = 0; r < rings; r++)
    //    {
    //        for (int s = 0; s < segments; s++)
    //        {
    //            float innerRadius = r * ringSpacing;
    //            float outerRadius = (r + 1) * ringSpacing;

    //            float angle0 = s * angleStep * Mathf.Deg2Rad;
    //            float angle1 = ((s + 1) % segments) * angleStep * Mathf.Deg2Rad;

    //            Vector3 pInner0 = new Vector3(Mathf.Cos(angle0) * innerRadius, 0, Mathf.Sin(angle0) * innerRadius) + transform.position;
    //            Vector3 pInner1 = new Vector3(Mathf.Cos(angle1) * innerRadius, 0, Mathf.Sin(angle1) * innerRadius) + transform.position;
    //            Vector3 pOuter0 = new Vector3(Mathf.Cos(angle0) * outerRadius, 0, Mathf.Sin(angle0) * outerRadius) + transform.position;
    //            Vector3 pOuter1 = new Vector3(Mathf.Cos(angle1) * outerRadius, 0, Mathf.Sin(angle1) * outerRadius) + transform.position;

    //            // Inward wall
    //            if (maze[r, s].wallInward && r > 0)
    //                Gizmos.DrawLine(pInner0, pInner1);

    //            // Outward wall
    //            if (maze[r, s].wallOutward)
    //                Gizmos.DrawLine(pOuter0, pOuter1);

    //            // Clockwise wall
    //            if (maze[r, s].wallClockwise)
    //                Gizmos.DrawLine(pInner1, pOuter1);

    //            // CounterClockwise wall
    //            if (maze[r, s].wallCounterClockwise)
    //                Gizmos.DrawLine(pInner0, pOuter0);
    //        }
    //    }
    //}
#endif
}

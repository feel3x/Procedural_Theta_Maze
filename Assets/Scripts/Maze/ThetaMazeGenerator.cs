using UnityEngine;

public class ThetaMazeGenerator : MonoBehaviour
{
    [System.Serializable]
    public class Cell
    {
        public bool wallInward = true;
        public bool wallOutward = true;
        public bool wallClockwise = true;
        public bool wallCounterClockwise = true;
    }

    public int rings = 5;         // Number of concentric rings
    public int segments = 12;     // Number of radial segments (spokes)
    public float ringSpacing = 1f;
    public float segmentAngle;    // Computed automatically

    public Cell[,] maze;          // maze[ring, segment]

    void Start()
    {
        segmentAngle = 360f / segments;
        GenerateMaze();
    }

    public void GenerateMaze()
    {
        // Initialize maze grid
        maze = new Cell[rings, segments];
        for (int r = 0; r < rings; r++)
        {
            for (int s = 0; s < segments; s++)
            {
                maze[r, s] = new Cell();
            }
        }

        // Carve paths using DFS or Prim's Algorithm (example: DFS)
        CarveMaze(0, 0, new bool[rings, segments]);
    }

    void CarveMaze(int r, int s, bool[,] visited)
    {
        visited[r, s] = true;

        // Randomized directions: inward, outward, clockwise, counterclockwise
        var directions = new (int dr, int ds)[]
        {
            (-1, 0),  // inward
            (1, 0),   // outward
            (0, 1),   // clockwise
            (0, -1)   // counterclockwise
        };
        Shuffle(directions);

        foreach (var (dr, ds) in directions)
        {
            int nr = r + dr;
            int ns = (s + ds + segments) % segments; // wrap around

            if (nr < 0 || nr >= rings) continue;

            if (!visited[nr, ns])
            {
                // Remove walls between (r,s) and (nr,ns)
                RemoveWall(r, s, nr, ns);
                CarveMaze(nr, ns, visited);
            }
        }
    }
    public void RemoveRandomWalls(int wallsToRemove)
    {
        int removed = 0;
        System.Random rng = new System.Random();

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


    void RemoveWall(int r1, int s1, int r2, int s2)
    {
        // Determine which wall to remove based on relative position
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



    // Example helper: Check if two cells are connected (for pathfinding)
    public bool AreConnected(int r1, int s1, int r2, int s2)
    {
        // Implement based on walls
        // Example: if adjacent radially and no wall outward/inward, return true
        return true; // placeholder
    }
}

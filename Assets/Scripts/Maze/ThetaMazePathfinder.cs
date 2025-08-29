using System.Collections.Generic;
using UnityEngine;

public class ThetaMazePathfinder
{
    private ThetaMazeMesh.Cell[,] maze;
    private int rings;
    private int segments;

    public ThetaMazePathfinder(ThetaMazeMesh.Cell[,] maze, int rings, int segments)
    {
        this.maze = maze;
        this.rings = rings;
        this.segments = segments;
    }


    // Extra blocked cells (dynamic obstacles)
    public List<Vector2Int> blockedCells = new List<Vector2Int>();

    public void AddBlock(Vector2Int cell)
    {
        blockedCells.Add(cell);
    }

    public void RemoveBlock(Vector2Int cell)
    {
        blockedCells.Remove(cell);
    }

    public void ClearBlocks()
    {
        blockedCells.Clear();
    }

    // Main walkability check
    private bool IsWalkable(Vector2Int cell)
    {
        // Center is always walkable
        if (cell.x == -1) return true;

        // Outside bounds?
        if (cell.x < 0 || cell.x >= rings || cell.y < 0 || cell.y >= segments)
            return false;

        // Blocked manually?
        if (blockedCells.Contains(cell))
            return false;

        // Existing maze wall logic
        return true;
    }

    public List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal)
    {
        // BFS queue
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();

        queue.Enqueue(start);
        cameFrom[start] = start;

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            if (current == goal)
                return ReconstructPath(cameFrom, start, goal);

            foreach (Vector2Int neighbor in GetNeighbors(current))
            {
                if (!IsWalkable(neighbor) || cameFrom.ContainsKey(neighbor))
                    continue;

                cameFrom[neighbor] = current;
                queue.Enqueue(neighbor);
                
            }
        }

        return null; // No path found
    }

    private List<Vector2Int> ReconstructPath(Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int start, Vector2Int goal)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int current = goal;

        while (current != start)
        {
            path.Add(current);
            current = cameFrom[current];
        }

        path.Add(start);
        path.Reverse();
        return path;
    }

    private IEnumerable<Vector2Int> GetNeighbors(Vector2Int cell)
    {
        List<Vector2Int> neighbors = new List<Vector2Int>();
        int r = cell.x;
        int s = cell.y;

        // Radial inward
        if (r > 0 && !maze[r, s].wallInward && !maze[r - 1, s].wallOutward)
            neighbors.Add(new Vector2Int(r - 1, s));

        // Radial outward
        if (r < rings - 1 && !maze[r, s].wallOutward && !maze[r + 1, s].wallInward)
            neighbors.Add(new Vector2Int(r + 1, s));

        // Clockwise
        int sClockwise = (s + 1) % segments;
        if (!maze[r, s].wallClockwise && !maze[r, sClockwise].wallCounterClockwise)
            neighbors.Add(new Vector2Int(r, sClockwise));

        // Counterclockwise
        int sCounter = (s - 1 + segments) % segments;
        if (!maze[r, s].wallCounterClockwise && !maze[r, sCounter].wallClockwise)
            neighbors.Add(new Vector2Int(r, sCounter));

        return neighbors;
    }

    // Special function: Find path to center (assume center is reachable via inward walls of ring 0)
    public List<Vector2Int> FindPathToCenter(Vector2Int start)
    {

        // The center is treated as a virtual cell (-1,0) connected inwardly to ring 0
        Vector2Int center = new Vector2Int(-1, 0);
        if (start == center)
            return new List<Vector2Int>();


        // Modify BFS to check inward walls from ring 0 to center
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();

        queue.Enqueue(start);
        cameFrom[start] = start;

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            // If current is in first ring and inward wall is open, we reached center
            if (current.x == 0)
            {
                cameFrom[center] = current;
                return ReconstructPath(cameFrom, start, center);
            }

            foreach (Vector2Int neighbor in GetNeighbors(current))
            {
                 if (!IsWalkable(neighbor) || cameFrom.ContainsKey(neighbor))
                    continue;
                cameFrom[neighbor] = current;
                queue.Enqueue(neighbor);
                
            }
        }

        return new List<Vector2Int>();
    }
}

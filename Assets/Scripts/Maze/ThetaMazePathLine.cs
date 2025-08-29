using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;

[RequireComponent(typeof(LineRenderer))]
public class ThetaMazePathLine : MonoBehaviour
{
    public ThetaMazeMesh mazeMesh;       // Reference to maze
    public Vector2Int startCell = new Vector2Int(4, 0); // Starting cell

    public float lineWidth = 0.1f;       // Thickness of the line
    public Color lineColor = Color.yellow;

    public LineRenderer lineRenderer;
    private ThetaMazePathfinder pathfinder;

    public List<Vector2Int> pathToCenter = new List<Vector2Int>();

    public List<Vector2Int> blockedCells = new List<Vector2Int>();



    public void initMazePathLine()
    {
        blockedCells.Clear();
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.startWidth = lineWidth + 0.5f;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.positionCount = 0;
        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;
        GetComponent<Animation>().Play();

        // Create pathfinder (can be cached if maze doesn't rebuild often)
        pathfinder = new ThetaMazePathfinder(mazeMesh.maze, mazeMesh.rings, mazeMesh.segments);
    }

    void Update()
    {
        if (mazeMesh == null || mazeMesh.maze == null || pathToCenter == null || startCell == new Vector2Int(-1,0))
            return;


        pathfinder.blockedCells = blockedCells;


        // Find path to center
        if(pathToCenter != null)
            pathToCenter.Clear();
        pathToCenter = pathfinder.FindPathToCenter(startCell);
        if (pathToCenter == null || pathToCenter.Count == 0)
        {
            Debug.Log("No Possible Path Found!");
            lineRenderer.positionCount = 0;
            return;
        }

        // Convert path to world positions
        Vector3[] positions = new Vector3[pathToCenter.Count];
        for (int i = 0; i < pathToCenter.Count; i++)
        {
            positions[i] = CellToWorld(pathToCenter[i]);
        }

        positions = SmoothPath(positions.ToList<Vector3>(), 15).ToArray(); // 6 = number of subdivisions
        lineRenderer.positionCount = positions.Length;
        lineRenderer.SetPositions(positions);
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        if (cell.x == -1)
            return mazeMesh.transform.position;

        float ringSpacing = mazeMesh.ringSpacing;
        float radius = (cell.x + 0.5f) * ringSpacing;
        float angle = (360f / mazeMesh.segments) * (cell.y + 0.5f);
        float rad = angle * Mathf.Deg2Rad;

        return mazeMesh.transform.position + new Vector3(Mathf.Cos(rad) * radius, 0, Mathf.Sin(rad) * radius);
    }

    List<Vector3> SmoothPath(List<Vector3> points, int subdivisions = 8)
    {
        List<Vector3> smoothed = new List<Vector3>();

        if (points.Count < 2) return points;

        for (int i = 0; i < points.Count - 1; i++)
        {
            Vector3 p0 = (i == 0) ? points[i] : points[i - 1];
            Vector3 p1 = points[i];
            Vector3 p2 = points[i + 1];
            Vector3 p3 = (i + 2 < points.Count) ? points[i + 2] : points[i + 1];

            // Generate interpolated points
            for (int j = 0; j < subdivisions; j++)
            {
                float t = j / (float)subdivisions;
                Vector3 newPoint = CatmullRom(p0, p1, p2, p3, t);
                smoothed.Add(newPoint);
            }
        }

        // Add last point
        smoothed.Add(points[points.Count - 1]);

        return smoothed;
    }

    Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        // Catmull-Rom spline formula
        return 0.5f * (
            (2f * p1) +
            (-p0 + p2) * t +
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * t * t +
            (-p0 + 3f * p1 - 3f * p2 + p3) * t * t * t
        );
    }

}

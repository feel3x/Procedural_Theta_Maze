using UnityEngine;
using System.Collections.Generic;

//[ExecuteAlways]
public class ThetaMazePathVisualizer : MonoBehaviour
{
    //public ThetaMazeMesh mazeMesh;
    //public Vector2Int startCell = new Vector2Int(4, 0); // Example outer ring

    //private List<Vector2Int> pathToCenter;

    //void OnDrawGizmos()
    //{
    //    if (mazeMesh == null || mazeMesh.maze == null)
    //        return;

    //    // Recompute path every draw call (works in Play mode and Edit mode)
    //    ThetaMazePathfinder pathfinder = new ThetaMazePathfinder(
    //        mazeMesh.maze, mazeMesh.rings, mazeMesh.segments
    //    );

    //    pathToCenter = pathfinder.FindPathToCenter(startCell);
    //    if (pathToCenter == null)
    //        return;

    //    Gizmos.color = Color.yellow;

    //    for (int i = 0; i < pathToCenter.Count - 1; i++)
    //    {
    //        Vector3 from = CellToWorld(pathToCenter[i]);
    //        Vector3 to = CellToWorld(pathToCenter[i + 1]);

    //        Gizmos.DrawLine(from, to);
    //        Gizmos.DrawSphere(from, 0.05f); // Small markers at each node
    //    }

    //    // Mark center with red sphere
    //    Vector3 centerPos = CellToWorld(new Vector2Int(-1, 0));
    //    Gizmos.color = Color.red;
    //    Gizmos.DrawSphere(centerPos, 0.1f);
    //}

    //Vector3 CellToWorld(Vector2Int cell)
    //{
    //    // Special case: center
    //    if (cell.x == -1)
    //        return transform.position;

    //    float ringSpacing = mazeMesh.ringSpacing;

    //    // Use true center of the cell
    //    float radius = (cell.x + 0.5f) * ringSpacing;

    //    // Offset angle by half a segment to center path between clockwise walls
    //    float angle = (360f / mazeMesh.segments) * (cell.y + 0.5f);
    //    float rad = angle * Mathf.Deg2Rad;

    //    return transform.position + new Vector3(Mathf.Cos(rad) * radius, 0, Mathf.Sin(rad) * radius);
    //}
}

using System.Collections.Generic;
using UnityEngine;

public class PathMover : MonoBehaviour
{
    [SerializeField] private PathGrid grid;
    [SerializeField] private float repathInterval = 0.5f;
    [SerializeField] private float waypointReach = 0.15f;
    [SerializeField] private int fenceCost;

    private List<Vector2> path;
    private int index;
    private float repathTimer;
    private Vector2 currentGoal;

    private void Awake()
    {
        if (grid == null)
        {
            grid = FindFirstObjectByType<PathGrid>();
        }
    }

    public void SetGrid(PathGrid pathGrid)
    {
        grid = pathGrid;
    }

    public Vector2 DirectionTo(Vector2 goal)
    {
        Vector2 position = transform.position;

        if (grid == null)
        {
            return (goal - position).normalized;
        }

        repathTimer -= Time.fixedDeltaTime;

        if (path == null || repathTimer <= 0f || Vector2.Distance(goal, currentGoal) > 1f)
        {
            path = grid.FindPath(position, goal, fenceCost);
            index = 0;
            repathTimer = repathInterval;
            currentGoal = goal;
        }

        if (path == null)
        {
            return (goal - position).normalized;
        }

        while (index < path.Count && Vector2.Distance(position, path[index]) < waypointReach)
        {
            index++;
        }

        DrawPath(position);

        if (index >= path.Count)
        {
            return (goal - position).normalized;
        }

        return (path[index] - position).normalized;
    }

    private void DrawPath(Vector2 position)
    {
        Vector2 previous = position;

        for (int i = index; i < path.Count; i++)
        {
            Debug.DrawLine(previous, path[i], Color.yellow);
            previous = path[i];
        }
    }
}
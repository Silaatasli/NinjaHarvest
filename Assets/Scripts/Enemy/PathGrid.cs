using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PathGrid : MonoBehaviour
{
    [SerializeField] private Tilemap ground;
    [SerializeField] private Tilemap[] obstacleTilemaps;
    [SerializeField] private LayerMask obstacleLayers;
    [SerializeField] private float cellCheckSize = 0.9f;

    private static readonly Vector3Int[] Directions =
    {
        Vector3Int.up, Vector3Int.down, Vector3Int.left, Vector3Int.right
    };

    private BoundsInt bounds;
    private bool[,] walkable;

    private readonly HashSet<Vector3Int> fenceCells = new HashSet<Vector3Int>();

    private void Awake()
    {
        Build();
    }

    public void Build()
    {
        bounds = ground.cellBounds;
        walkable = new bool[bounds.size.x, bounds.size.y];

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int cell = new Vector3Int(x, y, 0);
                walkable[x - bounds.xMin, y - bounds.yMin] = !IsBlocked(cell);
            }
        }
    }

    private bool IsBlocked(Vector3Int cell)
    {
        foreach (Tilemap tilemap in obstacleTilemaps)
        {
            if (tilemap.HasTile(cell) && tilemap.GetColliderType(cell) != Tile.ColliderType.None)
            {
                return true;
            }
        }

        Vector2 center = ground.GetCellCenterWorld(cell);
        return Physics2D.OverlapBox(center, Vector2.one * cellCheckSize, 0f, obstacleLayers) != null;
    }

    public bool IsWalkable(Vector3Int cell)
    {
        int x = cell.x - bounds.xMin;
        int y = cell.y - bounds.yMin;

        if (x < 0 || y < 0 || x >= bounds.size.x || y >= bounds.size.y)
        {
            return false;
        }
        return walkable[x, y];
    }

    public BoundsInt Bounds => bounds;

    public HashSet<Vector3Int> ReachableFrom(Vector3Int start)
    {
        HashSet<Vector3Int> visited = new HashSet<Vector3Int> { start };
        Queue<Vector3Int> queue = new Queue<Vector3Int>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            Vector3Int cell = queue.Dequeue();

            foreach (Vector3Int direction in Directions)
            {
                Vector3Int next = cell + direction;
                if (visited.Contains(next) || !IsWalkable(next)) continue;

                visited.Add(next);
                queue.Enqueue(next);
            }
        }

        return visited;
    }

    public bool HasGround(Vector3Int cell)
    {
        return ground.HasTile(cell);
    }

    public Vector2 CellCenter(Vector3Int cell)
    {
        return ground.GetCellCenterWorld(cell);
    }

    public Vector3Int WorldToCell(Vector2 position)
    {
        return ground.WorldToCell(position);
    }

    public void SetFence(Vector3Int cell, bool hasFence)
    {
        if (hasFence)
        {
            fenceCells.Add(cell);
        }
        else
        {
            fenceCells.Remove(cell);
        }
    }
    public List<Vector2> FindPath(Vector2 start, Vector2 goal, int fenceCost)
    {
        Vector3Int startCell = ground.WorldToCell(start);
        Vector3Int goalCell = ground.WorldToCell(goal);

        List<Vector3Int> open = new List<Vector3Int> { startCell };
        Dictionary<Vector3Int, Vector3Int> cameFrom = new Dictionary<Vector3Int, Vector3Int>();
        Dictionary<Vector3Int, int> gScore = new Dictionary<Vector3Int, int> { [startCell] = 0 };

        while (open.Count > 0)
        {
            Vector3Int current = LowestF(open, gScore, goalCell);

            if (current == goalCell)
            {
                return BuildPath(cameFrom, current);
            }

            open.Remove(current);

            foreach (Vector3Int direction in Directions)
            {
                Vector3Int next = current + direction;

                if (!IsWalkable(next) && next != goalCell)
                {
                    continue;
                }

                bool isFence = fenceCells.Contains(next);

                if (isFence && fenceCost <= 0 && next != goalCell)
                {
                    continue;
                }

                int cost = gScore[current] + (isFence ? fenceCost : 1);

                if (!gScore.TryGetValue(next, out int oldCost) || cost < oldCost)
                {
                    gScore[next] = cost;
                    cameFrom[next] = current;

                    if (!open.Contains(next))
                    {
                        open.Add(next);
                    }
                }
            }
        }

        return null;
    }

    private static int Heuristic(Vector3Int a, Vector3Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    private static Vector3Int LowestF(List<Vector3Int> open, Dictionary<Vector3Int, int> gScore, Vector3Int goal)
    {
        Vector3Int best = open[0];
        int bestF = gScore[best] + Heuristic(best, goal);

        foreach (Vector3Int cell in open)
        {
            int f = gScore[cell] + Heuristic(cell, goal);
            if (f < bestF)
            {
                best = cell;
                bestF = f;
            }
        }
        return best;
    }

    private List<Vector2> BuildPath(Dictionary<Vector3Int, Vector3Int> cameFrom, Vector3Int current)
    {
        List<Vector2> path = new List<Vector2>();

        while (cameFrom.ContainsKey(current))
        {
            path.Add(ground.GetCellCenterWorld(current));
            current = cameFrom[current];
        }

        path.Reverse();
        return path;
    }
}
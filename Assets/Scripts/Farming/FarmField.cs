using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Tilemap))]
public class FarmField : MonoBehaviour
{
    [SerializeField] private Sunflower sunflower;

    private Tilemap tilemap;
    private readonly Dictionary<Vector3Int, CropPlant> crops = new Dictionary<Vector3Int, CropPlant>();
    private readonly HashSet<Vector3Int> reservedCells = new HashSet<Vector3Int>();

    public Sunflower Sunflower => sunflower;
    public IEnumerable<CropPlant> Crops => crops.Values;

    private void Awake()
    {
        tilemap = GetComponent<Tilemap>();
    }

    public Vector3Int WorldToCell(Vector3 position)
    {
        return tilemap.WorldToCell(position);
    }

    public Vector3 CellCenter(Vector3Int cell)
    {
        return tilemap.GetCellCenterWorld(cell);
    }

    public bool IsFarmland(Vector3Int cell)
    {
        return tilemap.HasTile(cell) && !reservedCells.Contains(cell);
    }

    public void Reserve(Vector3Int cell)
    {
        reservedCells.Add(cell);
    }

    public bool TryGetCrop(Vector3Int cell, out CropPlant crop)
    {
        return crops.TryGetValue(cell, out crop);
    }

    public void Add(Vector3Int cell, CropPlant crop)
    {
        crops[cell] = crop;
    }

    public void Remove(Vector3Int cell)
    {
        crops.Remove(cell);
    }

    public CropPlant FindMostValuableCrop()
    {
        CropPlant best = null;

        foreach (CropPlant crop in crops.Values)
        {
            if (best == null || crop.Value > best.Value)
            {
                best = crop;
            }
        }

        return best;
    }

    public CropPlant FindNearestCrop(Vector2 from)
    {
        CropPlant nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (CropPlant crop in crops.Values)
        {
            float distance = ((Vector2)crop.transform.position - from).sqrMagnitude;
            if (distance < nearestDistance)
            {
                nearest = crop;
                nearestDistance = distance;
            }
        }

        return nearest;
    }

    public void ReturnCrop(CropPlant crop)
    {
        if (crops.ContainsKey(crop.Cell))
        {
            Destroy(crop.gameObject);
            return;
        }

        crop.transform.SetParent(null);
        crop.transform.position = CellCenter(crop.Cell);
        Add(crop.Cell, crop);
    }
}
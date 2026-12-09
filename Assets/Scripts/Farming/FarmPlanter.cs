using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(Inventory))]
public class FarmPlanter : MonoBehaviour
{
    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private Tilemap farmland;
    [SerializeField] private CropPlant cropPrefab;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Vector2 feetOffset = new Vector2(0f, -0.3f);
    [SerializeField] private Transform cursor;
    [SerializeField] private float harvestDuration = 0.8f;

    public event Action<ItemData> Harvested;

    private PlayerMovement movement;
    private Inventory inventory;
    private readonly Dictionary<Vector3Int, CropPlant> crops = new Dictionary<Vector3Int, CropPlant>();

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        inventory = GetComponent<Inventory>();
    }

    private void OnEnable()
    {
        interactAction.action.Enable();
    }

    private void OnDisable()
    {
        interactAction.action.Disable();
    }

    private void Update()
    {
        Vector3Int cell = GetTargetCell();
        UpdateCursor(cell);

        if (interactAction.action.WasPressedThisFrame())
        {
            Interact(cell);
        }
    }

    private void Interact(Vector3Int cell)
    {
        if (movement.IsLocked)
        {
            return;
        }

        if (gameManager.State != GameManager.GameState.Day)
        {
            return;
        }

        if (crops.TryGetValue(cell, out CropPlant crop))
        {
            TryHarvest(cell, crop);
            return;
        }

        if (inventory.SelectedSlot.item is SeedItem seed)
        {
            TryPlant(cell, seed);
        }
    }

    private void TryHarvest(Vector3Int cell, CropPlant crop)
    {
        if (!crop.IsRipe)
        {
            return;
        }

        if (!inventory.Add(crop.Data.Produce, 1))
        {
            return;
        }

        crops.Remove(cell);
        Destroy(crop.gameObject);
        movement.LockMovement(harvestDuration);
        Harvested?.Invoke(crop.Data.Produce);
    }

    private void TryPlant(Vector3Int cell, SeedItem seed)
    {
        if (!farmland.HasTile(cell))
        {
            return;
        }

        Vector3 position = farmland.GetCellCenterWorld(cell);
        CropPlant crop = Instantiate(cropPrefab, position, Quaternion.identity);
        crop.Init(seed.Crop, gameManager);
        crops.Add(cell, crop);
        inventory.RemoveFromSelected(1);
    }

    private Vector3Int GetTargetCell()
    {
        Vector2 feet = (Vector2)transform.position + feetOffset;
        Vector3Int feetCell = farmland.WorldToCell(feet);
        return feetCell + ToGridDirection(movement.Facing);
    }

    private static Vector3Int ToGridDirection(Vector2 facing)
    {
        if (Mathf.Abs(facing.x) > Mathf.Abs(facing.y))
        {
            return new Vector3Int(facing.x > 0 ? 1 : -1, 0, 0);
        }
        return new Vector3Int(0, facing.y > 0 ? 1 : -1, 0);
    }

    private void UpdateCursor(Vector3Int cell)
    {
        bool show = gameManager.State == GameManager.GameState.Day && farmland.HasTile(cell);
        cursor.gameObject.SetActive(show);

        if (show)
        {
            cursor.position = farmland.GetCellCenterWorld(cell);
        }
    }
}
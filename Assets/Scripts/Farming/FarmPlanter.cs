using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(Inventory))]
public class FarmPlanter : MonoBehaviour
{
    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private FarmField field;
    [SerializeField] private CropPlant cropPrefab;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Vector2 feetOffset = new Vector2(0f, -0.3f);
    [SerializeField] private Transform cursor;
    [SerializeField] private float harvestDuration = 0.8f;

    public event Action<ItemData> Harvested;
    public event Action Planted;

    private PlayerMovement movement;
    private Inventory inventory;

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

        if (field.TryGetCrop(cell, out CropPlant crop))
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

        ProduceItem item = crop.HarvestItem;

        if (!inventory.Add(item, 1))
        {
            return;
        }

        field.Remove(cell);
        Destroy(crop.gameObject);
        movement.LockMovement(harvestDuration);
        Harvested?.Invoke(item);
    }

    private void TryPlant(Vector3Int cell, SeedItem seed)
    {
        if (!field.IsFarmland(cell))
        {
            return;
        }

        Vector3 position = field.CellCenter(cell);
        CropPlant crop = Instantiate(cropPrefab, position, Quaternion.identity);
        crop.Init(seed.Crop, gameManager, field, cell);
        field.Add(cell, crop);
        inventory.RemoveFromSelected(1);
        Planted?.Invoke();
    }

    private Vector3Int GetTargetCell()
    {
        Vector2 feet = (Vector2)transform.position + feetOffset;
        Vector3Int feetCell = field.WorldToCell(feet);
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
        bool show = gameManager.State == GameManager.GameState.Day && field.IsFarmland(cell);
        cursor.gameObject.SetActive(show);

        if (show)
        {
            cursor.position = field.CellCenter(cell);
        }
    }
}
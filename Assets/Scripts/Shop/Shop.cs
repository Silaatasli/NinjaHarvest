using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Shop : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Inventory inventory;
    [SerializeField] private Wallet wallet;
    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private SeedItem[] seeds;
    [SerializeField] private Fence fence;
    [SerializeField] private PotionItem[] potions;

    public event Action Opened;
    public event Action Closed;
    public event Action PurchaseFailed;

    public bool IsOpen { get; private set; }
    public int ClosedFrame { get; private set; } = -1;
    public Inventory Inventory => inventory;
    public Wallet Wallet => wallet;
    public SeedItem[] Seeds => seeds;
    public Fence Fence => fence;
    public PotionItem[] Potions => potions;

    private bool playerInRange;

    private void OnEnable()
    {
        interactAction.action.Enable();
    }

    private void Update()
    {
        if (!playerInRange || gameManager.IsPaused) return;

        if (IsOpen && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
        else if (interactAction.action.WasPressedThisFrame())
        {
            if (IsOpen) Close();
            else if (gameManager.State == GameManager.GameState.Day) Open();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null) playerInRange = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null) playerInRange = false;
    }

    private void Open()
    {
        IsOpen = true;
        Time.timeScale = 0f;
        Opened?.Invoke();
    }

    public void Close()
    {
        IsOpen = false;
        ClosedFrame = Time.frameCount;
        Time.timeScale = 1f;
        Closed?.Invoke();
    }

    public bool Sell(int slotIndex)
    {
        InventorySlot slot = inventory.GetSlot(slotIndex);
        if (slot.IsEmpty || slot.item is not ProduceItem) return false;

        wallet.Add(slot.item.Price);
        inventory.RemoveAt(slotIndex, 1);
        return true;
    }

    public bool CanCarryMore(ItemData item)
    {
        return inventory.CountOf(item) < item.MaxStack;
    }

    public bool Buy(ItemData item)
    {
        if (!CanCarryMore(item) || !wallet.TrySpend(item.Price))
        {
            PurchaseFailed?.Invoke();
            return false;
        }

        if (!inventory.Add(item, 1))
        {
            wallet.Add(item.Price);
            return false;
        }

        return true;
    }

    public bool UpgradeFence()
    {
        if (!fence.CanUpgrade) return false;
        if (!wallet.TrySpend(fence.NextTier.UpgradeCost))
        {
            PurchaseFailed?.Invoke();
            return false;
        }

        fence.Upgrade();
        return true;
    }
}
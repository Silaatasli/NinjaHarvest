using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    private enum Tab { Sell, Seeds, Weapons, Upgrades }

    [SerializeField] private Shop shop;
    [SerializeField] private GameObject panel;
    [SerializeField] private RectTransform window;
    [SerializeField] private float screenMargin = 40f;
    [SerializeField] private Button[] tabButtons;
    [SerializeField] private Color tabSelectedColor = new Color(0.98f, 0.94f, 0.84f);
    [SerializeField] private Color tabUnselectedColor = new Color(0.78f, 0.66f, 0.48f);
    [SerializeField] private Transform rowParent;
    [SerializeField] private ShopRowUI rowTemplate;
    [SerializeField] private TMP_Text emptyText;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private Button closeButton;

    private Tab currentTab = Tab.Sell;

    private void OnEnable()
    {
        shop.Opened += HandleOpened;
        shop.Closed += HandleClosed;
        shop.Inventory.Changed += Refresh;
        shop.Wallet.Changed += HandleGoldChanged;
        closeButton.onClick.AddListener(shop.Close);

        for (int i = 0; i < tabButtons.Length; i++)
        {
            Tab tab = (Tab)i;
            tabButtons[i].onClick.AddListener(() => SelectTab(tab));
        }
    }

    private void OnDisable()
    {
        shop.Opened -= HandleOpened;
        shop.Closed -= HandleClosed;
        shop.Inventory.Changed -= Refresh;
        shop.Wallet.Changed -= HandleGoldChanged;
        closeButton.onClick.RemoveListener(shop.Close);

        foreach (Button button in tabButtons)
        {
            button.onClick.RemoveAllListeners();
        }
    }

    private void Start()
    {
        rowTemplate.gameObject.SetActive(false);
        panel.SetActive(false);
    }

    private void HandleOpened()
    {
        panel.SetActive(true);
        FitToScreen();
        SelectTab(Tab.Sell);
    }

    private void FitToScreen()
    {
        Rect area = ((RectTransform)panel.transform).rect;
        float scaleX = (area.width - screenMargin) / window.rect.width;
        float scaleY = (area.height - screenMargin) / window.rect.height;
        float scale = Mathf.Min(1f, scaleX, scaleY);
        window.localScale = new Vector3(scale, scale, 1f);
    }

    private void HandleClosed()
    {
        panel.SetActive(false);
    }

    private void HandleGoldChanged(int gold)
    {
        Refresh();
    }

    private void SelectTab(Tab tab)
    {
        currentTab = tab;

        for (int i = 0; i < tabButtons.Length; i++)
        {
            tabButtons[i].image.color = i == (int)tab ? tabSelectedColor : tabUnselectedColor;
        }

        Refresh();
    }

    private void Refresh()
    {
        if (!panel.activeSelf) return;

        foreach (Transform child in rowParent)
        {
            if (child != rowTemplate.transform) Destroy(child.gameObject);
        }

        goldText.text = shop.Wallet.Gold.ToString();
        emptyText.text = "";

        switch (currentTab)
        {
            case Tab.Sell: ShowSell(); break;
            case Tab.Seeds: ShowSeeds(); break;
            case Tab.Weapons: ShowWeapons(); break;
            case Tab.Upgrades: ShowUpgrades(); break;
        }
    }

    private void ShowSell()
    {
        bool any = false;

        for (int i = 0; i < Inventory.SlotCount; i++)
        {
            InventorySlot slot = shop.Inventory.GetSlot(i);
            if (slot.IsEmpty || slot.item is not ProduceItem) continue;

            int index = i;
            string label = slot.count > 1 ? $"{slot.item.DisplayName} x{slot.count}" : slot.item.DisplayName;
            AddRow(slot.item.Icon, label, slot.item.Price, true, () => shop.Sell(index));
            any = true;
        }

        if (!any) emptyText.text = "Nothing to sell";
    }

    private void ShowSeeds()
    {
        foreach (SeedItem seed in shop.Seeds)
        {
            int days = seed.Crop.DaysToGrow;
            string label = $"{seed.DisplayName} ({days} {(days == 1 ? "day" : "days")})";
            AddRow(seed.Icon, label, seed.Price, shop.Wallet.Gold >= seed.Price, () => shop.Buy(seed));
        }
    }

    private void ShowWeapons()
    {
        foreach (WeaponData weapon in shop.Weapons)
        {
            if (weapon == shop.EquippedWeapon)
            {
                AddRow(weapon.Icon, weapon.DisplayName + " (equipped)", -1, true, null);
            }
            else if (shop.IsOwned(weapon))
            {
                continue;
            }
            else
            {
                string label = $"{weapon.DisplayName} ({weapon.Damage:0} dmg)";
                AddRow(weapon.Icon, label, weapon.Price, shop.Wallet.Gold >= weapon.Price, () => shop.BuyWeapon(weapon));
            }
        }

        ShurikenThrower shurikens = shop.Shurikens;
        string packLabel = $"Shuriken x{shop.ShurikenPackSize}  {shurikens.Ammo}/{shurikens.MaxAmmo}";
        bool canBuy = shop.Wallet.Gold >= shop.ShurikenPackPrice && shurikens.Ammo < shurikens.MaxAmmo;
        AddRow(shurikens.Icon, packLabel, shop.ShurikenPackPrice, canBuy, () => shop.BuyShurikens());
    }

    private void ShowUpgrades()
    {
        Fence fence = shop.Fence;

        if (fence.CanUpgrade)
        {
            FenceTier next = fence.NextTier;
            AddRow(next.Icon, next.DisplayName, next.UpgradeCost, shop.Wallet.Gold >= next.UpgradeCost, () => shop.UpgradeFence());
        }
        else
        {
            AddRow(fence.CurrentTier.Icon, fence.CurrentTier.DisplayName + " (max)", -1, true, null);
        }

        foreach (PotionItem potion in shop.Potions)
        {
            int owned = shop.Inventory.CountOf(potion);
            string label = $"{potion.DisplayName} ({potion.EffectText})  {owned}/{potion.MaxStack}";
            bool available = shop.Wallet.Gold >= potion.Price && shop.CanCarryMore(potion);
            AddRow(potion.Icon, label, potion.Price, available, () => shop.Buy(potion));
        }
    }

    private void AddRow(Sprite icon, string label, int cost, bool affordable, System.Action onClick)
    {
        ShopRowUI row = Instantiate(rowTemplate, rowParent);
        row.gameObject.SetActive(true);
        row.Setup(icon, label, cost, affordable, onClick);
    }
}
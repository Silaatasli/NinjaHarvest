using UnityEngine;

public enum FenceShape { Horizontal, Vertical, CornerTopLeft, CornerTopRight, CornerBottomLeft, CornerBottomRight }

[CreateAssetMenu(fileName = "NewFenceTier", menuName = "NinjaHarvest/Fence Tier")]
public class FenceTier : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private float maxHealth = 30f;
    [SerializeField] private int repairCost = 5;
    [SerializeField] private int upgradeCost = 50;
    [SerializeField] private Sprite[] sprites;

    public string DisplayName => displayName;
    public float MaxHealth => maxHealth;
    public int RepairCost => repairCost;
    public int UpgradeCost => upgradeCost;
    public Sprite Icon => GetSprite(FenceShape.Horizontal);

    public Sprite GetSprite(FenceShape shape)
    {
        return sprites[(int)shape];
    }
}
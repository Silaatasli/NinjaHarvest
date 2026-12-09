using UnityEngine;

[CreateAssetMenu(fileName = "NewCrop", menuName = "NinjaHarvest/Crop Data")]
public class CropData : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private Sprite seedIcon;
    [SerializeField] private Sprite harvestIcon;
    [SerializeField] private Sprite[] growthStages;
    [SerializeField] private int seedPrice = 5;
    [SerializeField] private int sellPrice = 10;

    public string DisplayName => displayName;
    public Sprite SeedIcon => seedIcon;
    public Sprite HarvestIcon => harvestIcon;
    public int SeedPrice => seedPrice;
    public int SellPrice => sellPrice;
    public int DaysToGrow => growthStages.Length - 1;

    public Sprite GetStageSprite(int stage)
    {
        int index = Mathf.Clamp(stage, 0, growthStages.Length - 1);
        return growthStages[index];
    }
}
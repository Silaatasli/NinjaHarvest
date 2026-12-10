using UnityEngine;

[CreateAssetMenu(fileName = "NewCrop", menuName = "NinjaHarvest/Crop Data")]
public class CropData : ScriptableObject
{
    [SerializeField] private Sprite[] growthStages;
    [SerializeField] private ProduceItem produce;
    [SerializeField] private ProduceItem damagedProduce;

    public ProduceItem Produce => produce;
    public ProduceItem DamagedProduce => damagedProduce;
    public int DaysToGrow => growthStages.Length - 1;

    public Sprite GetStageSprite(int stage)
    {
        int index = Mathf.Clamp(stage, 0, growthStages.Length - 1);
        return growthStages[index];
    }
}

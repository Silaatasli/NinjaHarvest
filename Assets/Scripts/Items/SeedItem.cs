using UnityEngine;

[CreateAssetMenu(fileName = "NewSeed", menuName = "NinjaHarvest/Items/Seed")]
public class SeedItem : ItemData
{
    [SerializeField] private CropData crop;

    public CropData Crop => crop;
}

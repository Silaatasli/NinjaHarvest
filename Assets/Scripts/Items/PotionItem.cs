using UnityEngine;

[CreateAssetMenu(fileName = "NewPotion", menuName = "NinjaHarvest/Items/Potion")]
public class PotionItem : ItemData
{
    [SerializeField] private float healAmount = 35f;
    [SerializeField] private bool fullHeal;
    [SerializeField] private string effectText = "+35 HP";

    public bool FullHeal => fullHeal;
    public string EffectText => effectText;

    public float HealAmountFor(Health health)
    {
        return fullHeal ? health.Max : healAmount;
    }
}
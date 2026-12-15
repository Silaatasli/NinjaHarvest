using UnityEngine;

[CreateAssetMenu(fileName = "NewWeapon", menuName = "NinjaHarvest/Weapon")]
public class WeaponData : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private Sprite icon;
    [SerializeField] private Sprite handSprite;
    [SerializeField] private int price;

    [Header("Attack")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float range = 0.6f;
    [SerializeField] private float radius = 0.5f;
    [SerializeField] private float cooldown = 0.35f;

    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public Sprite HandSprite => handSprite;
    public int Price => price;
    public float Damage => damage;
    public float Range => range;
    public float Radius => radius;
    public float Cooldown => cooldown;
}
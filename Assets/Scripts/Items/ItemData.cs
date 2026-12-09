using UnityEngine;

public abstract class ItemData : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private Sprite icon;
    [SerializeField] private int price = 5;
    [SerializeField] private int maxStack = 99;

    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public int Price => price;
    public int MaxStack => maxStack;
}

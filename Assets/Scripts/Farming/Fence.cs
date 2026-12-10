using System.Collections.Generic;
using UnityEngine;

public class Fence : MonoBehaviour
{
    [SerializeField] private FenceTier[] tiers;

    private readonly List<FenceSegment> segments = new List<FenceSegment>();
    private int tierIndex;

    public FenceTier CurrentTier => tiers[tierIndex];
    public bool CanUpgrade => tierIndex < tiers.Length - 1;

    private void Start()
    {
        GetComponentsInChildren(segments);
        ApplyCurrentTier();
    }

    [ContextMenu("Upgrade")]
    public void Upgrade()
    {
        if (!CanUpgrade)
        {
            return;
        }

        tierIndex++;
        ApplyCurrentTier();
    }

    private void ApplyCurrentTier()
    {
        foreach (FenceSegment segment in segments)
        {
            segment.ApplyTier(CurrentTier);
        }
    }
}
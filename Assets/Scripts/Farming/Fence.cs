using System;
using System.Collections.Generic;
using UnityEngine;

public class Fence : MonoBehaviour
{
    [SerializeField] private FenceTier[] tiers;
    [SerializeField] private PathGrid grid;

    private readonly List<FenceSegment> segments = new List<FenceSegment>();
    private int tierIndex;

    public event Action Upgraded;

    public FenceTier CurrentTier => tiers[tierIndex];
    public bool CanUpgrade => tierIndex < tiers.Length - 1;
    public FenceTier NextTier => CanUpgrade ? tiers[tierIndex + 1] : null;
    public IReadOnlyList<FenceSegment> Segments => segments;

    private void Start()
    {
        GetComponentsInChildren(segments);

        foreach (FenceSegment segment in segments)
        {
            segment.Broken += HandleBroken;
            segment.Repaired += HandleRepaired;
        }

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
        Upgraded?.Invoke();
    }

    private void ApplyCurrentTier()
    {
        foreach (FenceSegment segment in segments)
        {
            segment.ApplyTier(CurrentTier);
            grid.SetFence(CellOf(segment), true);
        }
    }

    private void HandleBroken(FenceSegment segment)
    {
        grid.SetFence(CellOf(segment), false);
    }

    private void HandleRepaired(FenceSegment segment)
    {
        grid.SetFence(CellOf(segment), true);
    }

    private Vector3Int CellOf(FenceSegment segment)
    {
        return grid.WorldToCell(segment.transform.position);
    }
}
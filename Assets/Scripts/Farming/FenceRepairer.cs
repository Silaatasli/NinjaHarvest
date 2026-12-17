using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Wallet))]
public class FenceRepairer : MonoBehaviour
{
    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private Fence fence;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private InteractHint hint;
    [SerializeField] private float reach = 1.3f;

    [Header("Key prompt")]
    [SerializeField] private SpriteRenderer keyPrompt;
    [SerializeField] private float promptHeight = 0.9f;
    [SerializeField] private float bobHeight = 0.1f;
    [SerializeField] private float bobSpeed = 5f;

    private Wallet wallet;
    private bool showingHint;

    public event Action Repaired;

    private void Awake()
    {
        wallet = GetComponent<Wallet>();
    }

    private void Update()
    {
        FenceSegment target = null;
        if (gameManager.State == GameManager.GameState.Day && Time.timeScale > 0f)
        {
            target = FindNearestDamaged();
        }

        keyPrompt.enabled = target != null;

        if (target == null)
        {
            if (showingHint)
            {
                hint.Hide();
                showingHint = false;
            }
            return;
        }

        int cost = fence.CurrentTier.RepairCost;
        bool canAfford = wallet.Gold >= cost;
        hint.Show(canAfford ? $"[E] Repair fence ({cost} gold)" : $"Need {cost} gold to repair", !canAfford);
        showingHint = true;

        // The [E] key floats over the damaged fence so the player links the key to that fence.
        float bob = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        keyPrompt.transform.position = target.transform.position + Vector3.up * (promptHeight + bob);
        keyPrompt.color = canAfford ? Color.white : new Color(1f, 1f, 1f, 0.45f);

        if (interactAction.action.WasPressedThisFrame() && wallet.TrySpend(cost))
        {
            target.Repair();
            Repaired?.Invoke();
        }
    }

    private FenceSegment FindNearestDamaged()
    {
        FenceSegment nearest = null;
        float bestDistance = reach;

        foreach (FenceSegment segment in fence.Segments)
        {
            if (!segment.NeedsRepair) continue;

            float distance = Vector2.Distance(transform.position, segment.transform.position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = segment;
            }
        }

        return nearest;
    }
}
using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(Health))]
public class FenceSegment : MonoBehaviour
{
    [SerializeField] private FenceShape shape;

    private SpriteRenderer spriteRenderer;
    private BoxCollider2D box;
    private Health health;

    public event Action<FenceSegment> Broken;
    public event Action<FenceSegment> Repaired;

    public bool IsBroken { get; private set; }
    public bool NeedsRepair => health.Current < health.Max;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        box = GetComponent<BoxCollider2D>();
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.Died += HandleDied;
    }

    private void OnDisable()
    {
        health.Died -= HandleDied;
    }

    public void ApplyTier(FenceTier tier)
    {
        spriteRenderer.sprite = tier.GetSprite(shape);
        health.Initialize(tier.MaxHealth);
        SetBroken(false);
    }

    public void Repair()
    {
        health.Initialize(health.Max);
        SetBroken(false);
        Repaired?.Invoke(this);
    }

    private void HandleDied()
    {
        SetBroken(true);
        Broken?.Invoke(this);
    }

    private void SetBroken(bool broken)
    {
        IsBroken = broken;
        box.enabled = !broken;
        spriteRenderer.enabled = !broken;
    }
}
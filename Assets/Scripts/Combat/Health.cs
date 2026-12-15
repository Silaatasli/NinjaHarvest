using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;

    public event Action<float, float> Changed;
    public event Action Died;

    public float Current { get; private set; }
    public float Max => maxHealth;
    public bool IsDead => Current <= 0f;
    public bool Invulnerable { get; set; }

    private void Awake()
    {
        Current = maxHealth;
    }

    public void Initialize(float max)
    {
        maxHealth = max;
        Current = max;
        Changed?.Invoke(Current, maxHealth);
    }

    public void Heal(float amount)
    {
        if (IsDead)
        {
            return;
        }

        Current = Mathf.Min(Current + amount, maxHealth);
        Changed?.Invoke(Current, maxHealth);
    }

    public void TakeDamage(float damage)
    {
        if (IsDead || Invulnerable)
        {
            return;
        }

        Current = Mathf.Max(Current - damage, 0f);
        Changed?.Invoke(Current, maxHealth);

        if (IsDead)
        {
            Died?.Invoke();
        }
    }
}
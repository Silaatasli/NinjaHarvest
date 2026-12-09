using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float range = 0.6f;
    [SerializeField] private float radius = 0.5f;
    [SerializeField] private float cooldown = 0.35f;
    [SerializeField] private LayerMask targetLayers;

    public event Action AttackStarted;

    private PlayerMovement movement;
    private float cooldownTimer;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
    }

    private void OnEnable()
    {
        attackAction.action.Enable();
    }

    private void OnDisable()
    {
        attackAction.action.Disable();
    }

    private void Update()
    {
        cooldownTimer -= Time.deltaTime;

        if (attackAction.action.WasPressedThisFrame() && cooldownTimer <= 0f && !movement.IsRolling && !movement.IsLocked && !IsPointerOverUI())
        {
            Attack();
        }
    }

    private void Attack()
    {
        cooldownTimer = cooldown;
        AttackStarted?.Invoke();

        Vector2 center = (Vector2)transform.position + movement.Facing * range;
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius, targetLayers);

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out IDamageable target))
            {
                target.TakeDamage(damage);
            }
        }
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 direction = movement != null ? movement.Facing : Vector2.down;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere((Vector2)transform.position + direction * range, radius);
    }
}
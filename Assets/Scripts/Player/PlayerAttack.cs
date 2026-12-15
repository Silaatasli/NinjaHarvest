using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private WeaponData weapon;
    [SerializeField] private LayerMask targetLayers;

    public event Action AttackStarted;
    public event Action<WeaponData> WeaponChanged;

    public WeaponData Weapon => weapon;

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

    public void Equip(WeaponData newWeapon)
    {
        weapon = newWeapon;
        WeaponChanged?.Invoke(weapon);
    }

    private void Attack()
    {
        cooldownTimer = weapon.Cooldown;
        AttackStarted?.Invoke();

        Vector2 center = (Vector2)transform.position + movement.Facing * weapon.Range;
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, weapon.Radius, targetLayers);

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out IDamageable target))
            {
                target.TakeDamage(weapon.Damage);
            }
        }
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    private void OnDrawGizmosSelected()
    {
        if (weapon == null) return;

        Vector2 direction = movement != null ? movement.Facing : Vector2.down;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere((Vector2)transform.position + direction * weapon.Range, weapon.Radius);
    }
}
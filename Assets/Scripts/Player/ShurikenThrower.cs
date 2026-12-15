using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement))]
public class ShurikenThrower : MonoBehaviour
{
    [SerializeField] private Projectile shurikenPrefab;
    [SerializeField] private Sprite icon;
    [SerializeField] private int ammo = 5;
    [SerializeField] private int maxAmmo = 20;
    [SerializeField] private float damage = 8f;
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime = 0.6f;
    [SerializeField] private float cooldown = 0.3f;

    public event Action<int> AmmoChanged;
    public event Action Thrown;

    public int Ammo => ammo;
    public int MaxAmmo => maxAmmo;
    public Sprite Icon => icon;

    private PlayerMovement movement;
    private float cooldownTimer;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
    }

    private void Start()
    {
        AmmoChanged?.Invoke(ammo);
    }

    private void Update()
    {
        cooldownTimer -= Time.deltaTime;

        if (!Mouse.current.rightButton.wasPressedThisFrame) return;
        if (Time.timeScale == 0f || cooldownTimer > 0f || ammo <= 0) return;
        if (movement.IsRolling || movement.IsLocked || IsPointerOverUI()) return;

        Throw();
    }

    public int AddAmmo(int amount)
    {
        int added = Mathf.Min(amount, maxAmmo - ammo);
        ammo += added;
        AmmoChanged?.Invoke(ammo);
        return added;
    }

    private void Throw()
    {
        cooldownTimer = cooldown;
        ammo--;
        AmmoChanged?.Invoke(ammo);

        Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 direction = mouseWorld - (Vector2)transform.position;
        if (direction.sqrMagnitude < 0.01f) direction = movement.Facing;

        Projectile shuriken = Instantiate(shurikenPrefab, transform.position, Quaternion.identity);
        shuriken.Launch(direction, speed, damage, lifetime);
        Thrown?.Invoke();
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference rollAction;
    [SerializeField] private InputActionReference sprintAction;
    [SerializeField] private float moveSpeed = 4f;

    [Header("Sprint")]
    [SerializeField] private float sprintMultiplier = 1.6f;
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrain = 30f;
    [SerializeField] private float staminaRegen = 20f;
    [SerializeField] private float regenDelay = 0.6f;
    [SerializeField] private float recoverThreshold = 30f;

    [Header("Roll")]
    [SerializeField] private float rollSpeed = 9f;
    [SerializeField] private float rollDuration = 0.25f;
    [SerializeField] private float rollCooldown = 0.4f;
    [SerializeField] private float rollBufferTime = 0.15f;
    [SerializeField] private float rollInvulnerableTime = 0.15f;
    [SerializeField] private float rollStaminaCost = 20f;

    public event Action RollStarted;
    public event Action<float, float> StaminaChanged;
    public float Stamina { get; private set; }
    public bool IsSprinting { get; private set; }
    public bool IsRolling => rollTimer > 0f;
    public bool IsLocked => lockTimer > 0f;
    public Vector2 Facing => facing;

    private Rigidbody2D body;
    private Vector2 moveInput;
    private Vector2 facing = Vector2.down;
    private Vector2 rollDirection;
    private float rollTimer;
    private float cooldownTimer;
    private float bufferTimer;
    private float lockTimer;
    private float regenTimer;
    private bool exhausted;
    private Health health;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        Stamina = maxStamina;
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        rollAction.action.Enable();
        sprintAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        rollAction.action.Disable();
        sprintAction.action.Disable();
    }

    public void LockMovement(float duration)
    {
        lockTimer = duration;
    }

    private void Update()
    {
        lockTimer -= Time.deltaTime;
        if (IsLocked)
        {
            moveInput = Vector2.zero;
            IsSprinting = false;
            return;
        }

        moveInput = moveAction.action.ReadValue<Vector2>();
        UpdateStamina();

        if (moveInput.sqrMagnitude > 0.01f)
        {
            facing = moveInput.normalized;
        }

        if (rollAction.action.WasPressedThisFrame())
        {
            bufferTimer = rollBufferTime;
        }

        rollTimer -= Time.deltaTime;
        cooldownTimer -= Time.deltaTime;
        if (health != null) health.Invulnerable = rollTimer > rollDuration - rollInvulnerableTime;
        bufferTimer -= Time.deltaTime;

        if (bufferTimer > 0f && !IsRolling && cooldownTimer <= 0f && Stamina >= rollStaminaCost)
        {
            StartRoll();
        }
    }

    private void UpdateStamina()
    {
        float before = Stamina;
        bool wantsSprint = sprintAction.action.IsPressed() && moveInput.sqrMagnitude > 0.01f;

        if (wantsSprint && !exhausted)
        {
            IsSprinting = true;
            Stamina = Mathf.Max(Stamina - staminaDrain * Time.deltaTime, 0f);
            regenTimer = regenDelay;

            if (Stamina <= 0f)
            {
                exhausted = true;
            }
        }
        else
        {
            IsSprinting = false;
            regenTimer -= Time.deltaTime;

            if (regenTimer <= 0f)
            {
                Stamina = Mathf.Min(Stamina + staminaRegen * Time.deltaTime, maxStamina);
            }

            if (exhausted && Stamina >= recoverThreshold)
            {
                exhausted = false;
            }
        }

        if (Stamina != before)
        {
            StaminaChanged?.Invoke(Stamina, maxStamina);
        }
    }

    private void StartRoll()
    {
        rollDirection = facing;
        rollTimer = rollDuration;
        cooldownTimer = rollDuration + rollCooldown;
        bufferTimer = 0f;

        Stamina -= rollStaminaCost;
        regenTimer = regenDelay;
        StaminaChanged?.Invoke(Stamina, maxStamina);

        RollStarted?.Invoke();
    }

    private void FixedUpdate()
    {
        float speed = IsSprinting ? moveSpeed * sprintMultiplier : moveSpeed;
        body.linearVelocity = IsRolling ? rollDirection * rollSpeed : moveInput * speed;
    }
}
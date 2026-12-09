using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference rollAction;
    [SerializeField] private float moveSpeed = 4f;

    [Header("Roll")]
    [SerializeField] private float rollSpeed = 9f;
    [SerializeField] private float rollDuration = 0.25f;
    [SerializeField] private float rollCooldown = 0.4f;
    [SerializeField] private float rollBufferTime = 0.15f;

    public event Action RollStarted;
    public bool IsRolling => rollTimer > 0f;
    public Vector2 Facing => facing;

    private Rigidbody2D body;
    private Vector2 moveInput;
    private Vector2 facing = Vector2.down;
    private Vector2 rollDirection;
    private float rollTimer;
    private float cooldownTimer;
    private float bufferTimer;
    private float lockTimer;

    public bool IsLocked => lockTimer > 0f;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        rollAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        rollAction.action.Disable();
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
            return;
        }

        moveInput = moveAction.action.ReadValue<Vector2>();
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
        bufferTimer -= Time.deltaTime;

        if (bufferTimer > 0f && !IsRolling && cooldownTimer <= 0f)
        {
            StartRoll();
        }
    }

    private void StartRoll()
    {
        rollDirection = facing;
        rollTimer = rollDuration;
        cooldownTimer = rollDuration + rollCooldown;
        bufferTimer = 0f;
        RollStarted?.Invoke();
    }

    private void FixedUpdate()
    {
        body.linearVelocity = IsRolling ? rollDirection * rollSpeed : moveInput * moveSpeed;
    }
}
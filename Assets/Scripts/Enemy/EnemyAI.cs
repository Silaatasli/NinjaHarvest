using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    private enum State { Idle, Chase, Attack }

    [SerializeField] private Transform target;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float detectRange = 5f;
    [SerializeField] private float attackRange = 1.1f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackCooldown = 1f;
    [Header("Attack Feedback")]
    [SerializeField] private GameObject attackEffect;
    [SerializeField] private float lungeSpeed = 6f;
    [SerializeField] private float lungeDuration = 0.08f;
    private Rigidbody2D body;
    private Health health;
    private IDamageable targetHealth;
    private State state = State.Idle;
    private float cooldownTimer;
    private float lungeTimer;
    private Vector2 lungeDirection;
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        targetHealth = target.GetComponent<IDamageable>();
    }

    private void OnEnable()
    {
        health.Died += HandleDied;
    }

    private void OnDisable()
    {
        health.Died -= HandleDied;
    }

    private void Update()
    {
        cooldownTimer -= Time.deltaTime;
        lungeTimer -= Time.deltaTime;
        float distance = Vector2.Distance(transform.position, target.position);

        switch (state)
        {
            case State.Idle:
                if (distance <= detectRange)
                {
                    state = State.Chase;
                }
                break;

            case State.Chase:
                if (distance > detectRange)
                {
                    state = State.Idle;
                }
                else if (distance <= attackRange)
                {
                    state = State.Attack;
                }
                break;

            case State.Attack:
                if (distance > attackRange)
                {
                    state = State.Chase;
                }
                else if (cooldownTimer <= 0f)
                {
                   Attack();
                }
                break;
        }
    }

    private void FixedUpdate()
    {
        if (lungeTimer > 0f)
        {
            body.linearVelocity = lungeDirection * lungeSpeed;
        }
        else if (state == State.Chase)
        {
            Vector2 direction = ((Vector2)target.position - body.position).normalized;
            body.linearVelocity = direction * moveSpeed;
        }
        else
        {
            body.linearVelocity = Vector2.zero;
        }
    }
        private void Attack()
    {
        targetHealth.TakeDamage(attackDamage);
        cooldownTimer = attackCooldown;

        lungeDirection = ((Vector2)target.position - body.position).normalized;
        lungeTimer = lungeDuration;

        if (attackEffect != null)
        {
            Instantiate(attackEffect, target.position, Quaternion.identity);
        }
    }
    private void HandleDied()
    {
        body.linearVelocity = Vector2.zero;
        enabled = false;
    }
}
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    private enum State { Idle, Chase, Attack }

    [SerializeField] private Transform target;
    [SerializeField] private MonsterData data;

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
        health.Initialize(data.MaxHealth);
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
                if (distance <= data.DetectRange)
                {
                    state = State.Chase;
                }
                break;

            case State.Chase:
                if (distance > data.DetectRange)
                {
                    state = State.Idle;
                }
                else if (distance <= data.AttackRange)
                {
                    state = State.Attack;
                }
                break;

            case State.Attack:
                if (distance > data.AttackRange)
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
            body.linearVelocity = lungeDirection * data.LungeSpeed;
        }
        else if (state == State.Chase)
        {
            Vector2 direction = ((Vector2)target.position - body.position).normalized;
            body.linearVelocity = direction * data.MoveSpeed;
        }
        else
        {
            body.linearVelocity = Vector2.zero;
        }
    }

    private void Attack()
    {
        targetHealth.TakeDamage(data.AttackDamage);
        cooldownTimer = data.AttackCooldown;

        lungeDirection = ((Vector2)target.position - body.position).normalized;
        lungeTimer = data.LungeDuration;

        if (data.AttackEffect != null)
        {
            Instantiate(data.AttackEffect, target.position, Quaternion.identity);
        }
    }

    private void HandleDied()
    {
        body.linearVelocity = Vector2.zero;
        enabled = false;
    }
}
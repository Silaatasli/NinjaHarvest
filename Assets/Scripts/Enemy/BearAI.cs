using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health), typeof(MonsterVision))]
[RequireComponent(typeof(PathMover))]
public class BearAI : MonoBehaviour
{
    private enum State { Wander, SeekFood, Eat, Chase, Attack, Leave }

    [SerializeField] private Transform target;
    [SerializeField] private FarmField field;
    [SerializeField] private MonsterData data;

    private Rigidbody2D body;
    private Health health;
    private MonsterVision vision;
    private PathMover mover;
    private IDamageable targetHealth;
    private State state = State.Wander;
    private GameManager gameManager;

    private Transform food;
    private Health foodHealth;
    private float eatTimer;
    private float rethinkTimer;

    private Vector2 homePosition;
    private Vector2 wanderPoint;
    private float wanderTimer;

    private Vector2 lastSeenPosition;
    private float lostSightTimer;
    private float cooldownTimer;
    private float lungeTimer;
    private Vector2 lungeDirection;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        vision = GetComponent<MonsterVision>();
        mover = GetComponent<PathMover>();
        health.Initialize(data.MaxHealth);
        homePosition = transform.position;
        PickWanderPoint();
    }

    private void OnEnable()
    {
        health.Died += HandleDied;
    }

    private void OnDisable()
    {
        health.Died -= HandleDied;
    }

    public void Init(Transform player, FarmField farmField, GameManager manager)
    {
        target = player;
        targetHealth = player.GetComponent<IDamageable>();
        field = farmField;
        gameManager = manager;
        gameManager.DayStarted += HandleDayStarted;
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.DayStarted -= HandleDayStarted;
        }
    }

    private void HandleDayStarted(int day)
    {
        state = State.Leave;
    }

    private void Update()
    {
        cooldownTimer -= Time.deltaTime;
        lungeTimer -= Time.deltaTime;
        float distance = Vector2.Distance(transform.position, target.position);
        bool canSee = vision.CanSee(target, data.DetectRange);

        if (canSee)
        {
            lastSeenPosition = target.position;
            lostSightTimer = 0f;
        }
        else
        {
            lostSightTimer += Time.deltaTime;
        }

        if (canSee && (state == State.Wander || state == State.SeekFood || state == State.Eat))
        {
            state = State.Chase;
        }

        switch (state)
        {
            case State.Wander:
                wanderTimer -= Time.deltaTime;
                if (FindFood())
                {
                    state = State.SeekFood;
                }
                else if (wanderTimer <= 0f)
                {
                    PickWanderPoint();
                }
                break;

            case State.SeekFood:
                rethinkTimer -= Time.deltaTime;
                if (rethinkTimer <= 0f)
                {
                    rethinkTimer = data.RethinkInterval;
                    FindFood();
                }

                if (food == null)
                {
                    state = State.Wander;
                }
                else if (Vector2.Distance(transform.position, food.position) <= data.EatRange)
                {
                    eatTimer = 0f;
                    state = State.Eat;
                }
                break;

            case State.Eat:
                if (food == null)
                {
                    state = State.Wander;
                }
                else
                {
                    eatTimer -= Time.deltaTime;
                    if (eatTimer <= 0f)
                    {
                        foodHealth.TakeDamage(data.EatDamage);
                        eatTimer = data.EatInterval;
                    }
                }
                break;

            case State.Chase:
                bool reachedLastSeen = Vector2.Distance(transform.position, lastSeenPosition) < 0.2f;

                if (!canSee && (reachedLastSeen || lostSightTimer > data.MemoryTime))
                {
                    state = State.Wander;
                }
                else if (canSee && distance <= data.AttackRange)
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

            case State.Leave:
                if (Vector2.Distance(transform.position, homePosition) < 0.3f)
                {
                    Destroy(gameObject);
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
        else if (state == State.Leave)
        {
            MoveTowards(homePosition, data.MoveSpeed);
        }
        else if (state == State.Chase)
        {
            MoveTowards(lastSeenPosition, data.MoveSpeed);
        }
        else if (state == State.SeekFood && food != null)
        {
            MoveTowards(food.position, data.MoveSpeed);
        }
        else if (state == State.Wander && Vector2.Distance(body.position, wanderPoint) > 0.3f)
        {
            MoveTowards(wanderPoint, data.MoveSpeed * 0.5f);
        }
        else
        {
            body.linearVelocity = Vector2.zero;
        }
    }

    private void MoveTowards(Vector2 point, float speed)
    {
        body.linearVelocity = mover.DirectionTo(point) * speed;
    }

    private bool FindFood()
    {
        food = null;
        foodHealth = null;
        float bestScore = 0f;

        foreach (CropPlant crop in field.Crops)
        {
            float score = Score(crop.Appeal, crop.transform.position);
            if (score > bestScore)
            {
                bestScore = score;
                food = crop.transform;
                foodHealth = crop.GetComponent<Health>();
            }
        }

        Sunflower sunflower = field.Sunflower;
        if (sunflower != null && !sunflower.IsDead)
        {
            float score = Score(data.SunflowerAppeal, sunflower.transform.position);
            if (score > bestScore)
            {
                food = sunflower.transform;
                foodHealth = sunflower.GetComponent<Health>();
            }
        }

        return food != null;
    }

    private float Score(float value, Vector2 position)
    {
        float distance = Vector2.Distance(transform.position, position);
        return value / (1f + distance);
    }

    private void PickWanderPoint()
    {
        wanderPoint = homePosition + Random.insideUnitCircle * data.WanderRadius;
        wanderTimer = data.WanderInterval;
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
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (state == State.Eat || state == State.Attack || cooldownTimer > 0f)
        {
            return;
        }

        if (collision.collider.TryGetComponent(out FenceSegment fence))
        {
            fence.GetComponent<Health>().TakeDamage(data.AttackDamage);
            cooldownTimer = data.AttackCooldown;
        }
    }

    private void HandleDied()
    {
        body.linearVelocity = Vector2.zero;
        enabled = false;
    }
}
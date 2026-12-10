using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health), typeof(MonsterVision))]
[RequireComponent(typeof(PathMover))]
public class SpiderAI : MonoBehaviour
{
    private enum State { Idle, Seek, Steal, Flee }

    [SerializeField] private Transform player;
    [SerializeField] private FarmField field;
    [SerializeField] private MonsterData data;
    [SerializeField] private float stealDuration = 0.6f;
    [SerializeField] private Vector3 carryOffset = new Vector3(0f, 0.6f, 0f);

    private Rigidbody2D body;
    private Health health;
    private MonsterVision vision;
    private PathMover mover;
    private State state = State.Idle;
    private CropPlant targetCrop;
    private CropPlant carriedCrop;
    private Vector2 escapePoint;
    private float stealTimer;
    private float lostSightTimer;
    private GameManager gameManager;
    private bool leaving;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        vision = GetComponent<MonsterVision>();
        mover = GetComponent<PathMover>();
        health.Initialize(data.MaxHealth);
        escapePoint = transform.position;
    }

    private void OnEnable()
    {
        health.Died += HandleDied;
        health.Changed += HandleDamaged;
    }

    private void OnDisable()
    {
        health.Died -= HandleDied;
        health.Changed -= HandleDamaged;
    }

    public void Init(Transform target, FarmField farmField, GameManager manager)
    {
        player = target;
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
        leaving = true;
        targetCrop = null;
        state = State.Flee;
    }

    private void Update()
    {
        bool seesPlayer = vision.CanSee(player, data.DetectRange);
        lostSightTimer = seesPlayer ? 0f : lostSightTimer + Time.deltaTime;

        switch (state)
        {
            case State.Idle:
                targetCrop = field.FindMostValuableCrop();
                if (targetCrop != null)
                {
                    state = State.Seek;
                }
                break;

            case State.Seek:
                if (targetCrop == null)
                {
                    state = State.Idle;
                }
                else if (Vector2.Distance(transform.position, targetCrop.transform.position) < 0.2f)
                {
                    stealTimer = stealDuration;
                    state = State.Steal;
                }
                break;

            case State.Steal:
                if (targetCrop == null)
                {
                    state = State.Idle;
                }
                else
                {
                    stealTimer -= Time.deltaTime;
                    if (stealTimer <= 0f)
                    {
                        GrabCrop();
                        state = State.Flee;
                    }
                }
                break;

            case State.Flee:
                if (!leaving && carriedCrop == null && lostSightTimer > data.MemoryTime)
                {
                    state = State.Idle;
                }
                else if (Vector2.Distance(transform.position, escapePoint) < 0.2f)
                {
                    Escape();
                }
                break;
        }
    }

    private void FixedUpdate()
    {
        if (state == State.Seek && targetCrop != null)
        {
            MoveTowards(targetCrop.transform.position);
        }
        else if (state == State.Flee)
        {
            MoveTowards(escapePoint);
        }
        else
        {
            body.linearVelocity = Vector2.zero;
        }
    }

    private void MoveTowards(Vector2 point)
    {
        Vector2 direction = mover.DirectionTo(point);
        body.linearVelocity = direction * data.MoveSpeed;
    }

    private void GrabCrop()
    {
        carriedCrop = targetCrop;
        targetCrop = null;
        field.Remove(carriedCrop.Cell);
        carriedCrop.transform.SetParent(transform);
        carriedCrop.transform.localPosition = carryOffset;
    }

    private void Escape()
    {
        if (carriedCrop != null)
        {
            Destroy(carriedCrop.gameObject);
        }

        Destroy(gameObject);
    }

    private void HandleDamaged(float current, float max)
    {
        targetCrop = null;
        state = State.Flee;
    }

    private void HandleDied()
    {
        if (carriedCrop != null)
        {
            field.ReturnCrop(carriedCrop);
            carriedCrop = null;
        }

        body.linearVelocity = Vector2.zero;
        enabled = false;
    }
}
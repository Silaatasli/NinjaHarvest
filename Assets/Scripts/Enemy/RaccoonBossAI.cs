using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health), typeof(Collider2D))]
public class RaccoonBossAI : MonoBehaviour
{
    private enum State { Intro, Telegraph, Jump, Land, Recover, Enraged, Dead }

    [SerializeField] private string displayName = "Giant Raccoon";
    [SerializeField] private float maxHealth = 300f;

    [Header("Jump")]
    [SerializeField] private float maxJumpDistance = 5f;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float jumpDuration = 0.6f;
    [SerializeField] private float telegraphTime = 0.9f;
    [SerializeField] private float recoverTime = 1.4f;

    [Header("Shockwave")]
    [SerializeField] private float shockwaveRadius = 1.6f;
    [SerializeField] private float playerDamage = 25f;
    [SerializeField] private float sunflowerDamage = 15f;
    [SerializeField] private float cropDamage = 20f;
    [SerializeField] private float fenceDamage = 999f;

    [Header("Targeting")]
    [SerializeField] private float aggroRange = 7f;

    [Header("Phase 2")]
    [SerializeField, Range(0f, 1f)] private float enrageAt = 0.5f;
    [SerializeField] private float enragedSpeedUp = 1.4f;
    [SerializeField] private float enrageRoarTime = 1.2f;
    [SerializeField] private RuntimeAnimatorController enragedAnimator;

    [Header("Parts")]
    [SerializeField] private Transform spriteRoot;
    [SerializeField] private Animator animator;
    [SerializeField] private GroundTelegraph telegraphPrefab;

    public event Action Jumped;
    public event Action Landed;
    public event Action Enraged;

    public string DisplayName => displayName;
    public Health Health => health;

    private Rigidbody2D body;
    private Health health;
    private Collider2D bodyCollider;
    private GroundTelegraph telegraph;
    private Transform player;
    private FarmField field;
    private PathGrid grid;

    private State state = State.Intro;
    private bool enraged;
    private bool roarPending;
    private Vector3 spriteRestPosition;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        bodyCollider = GetComponent<Collider2D>();
        health.Initialize(maxHealth);
        spriteRestPosition = spriteRoot.localPosition;
    }

    private void OnEnable()
    {
        health.Changed += HandleHealthChanged;
        health.Died += HandleDied;
    }

    private void OnDisable()
    {
        health.Changed -= HandleHealthChanged;
        health.Died -= HandleDied;
    }

    public void Init(Transform playerTransform, FarmField farmField, PathGrid pathGrid)
    {
        player = playerTransform;
        field = farmField;
        grid = pathGrid;
        telegraph = Instantiate(telegraphPrefab);
        telegraph.Hide();
        StartCoroutine(Run());
    }

    private void OnDestroy()
    {
        if (telegraph != null) Destroy(telegraph.gameObject);
    }

    // The whole fight is one loop: pick a landing spot, warn, jump, land, rest.
    private IEnumerator Run()
    {
        state = State.Intro;
        animator.Play("Idle");
        yield return new WaitForSeconds(1f);

        while (state != State.Dead)
        {
            if (roarPending)
            {
                roarPending = false;
                state = State.Enraged;
                animator.Play("Charge");
                yield return new WaitForSeconds(enrageRoarTime);
            }

            float speed = enraged ? enragedSpeedUp : 1f;

            state = State.Telegraph;
            Vector2 landing = ChooseLandingPoint();
            telegraph.Show(landing, shockwaveRadius, telegraphTime / speed);
            animator.Play("Charge");
            yield return new WaitForSeconds(telegraphTime / speed);
            if (state == State.Dead) break;

            state = State.Jump;
            yield return JumpTo(landing);
            telegraph.Hide();
            if (state == State.Dead) break;

            state = State.Land;
            animator.Play("Attack");
            Shockwave(landing);

            state = State.Recover;
            yield return new WaitForSeconds(recoverTime / speed);
            animator.Play("Idle");
        }
    }

    private Vector2 ChooseLandingPoint()
    {
        Vector2 from = body.position;
        Vector2 goal;

        float playerDistance = Vector2.Distance(from, player.position);
        Sunflower sunflower = field.Sunflower;

        if (playerDistance <= aggroRange || sunflower == null || sunflower.IsDead)
        {
            goal = player.position;
        }
        else
        {
            goal = sunflower.transform.position;
        }

        Vector2 direction = goal - from;
        float distance = Mathf.Min(direction.magnitude, maxJumpDistance * (enraged ? enragedSpeedUp : 1f));
        if (distance < 0.01f) return from;
        direction.Normalize();

        // Step back towards the boss until the landing cell is free (not a tree or a wall).
        for (float d = distance; d > 0f; d -= 0.5f)
        {
            Vector2 point = from + direction * d;
            if (grid.IsWalkable(grid.WorldToCell(point))) return point;
        }

        return from;
    }

    private IEnumerator JumpTo(Vector2 landing)
    {
        Vector2 start = body.position;
        bodyCollider.enabled = false;
        animator.Play("Jump");
        Jumped?.Invoke();

        for (float t = 0f; t < 1f; t += Time.deltaTime / jumpDuration)
        {
            if (state == State.Dead) yield break;

            body.MovePosition(Vector2.Lerp(start, landing, t));
            float height = Mathf.Sin(t * Mathf.PI) * jumpHeight;
            spriteRoot.localPosition = spriteRestPosition + Vector3.up * height;
            yield return null;
        }

        body.position = landing;
        spriteRoot.localPosition = spriteRestPosition;
        bodyCollider.enabled = true;
    }

    private void Shockwave(Vector2 center)
    {
        Landed?.Invoke();

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, shockwaveRadius))
        {
            if (hit.transform == transform) continue;

            if (hit.TryGetComponent(out FenceSegment fence) && !fence.IsBroken)
            {
                fence.GetComponent<Health>().TakeDamage(fenceDamage);
            }
            else if (hit.attachedRigidbody != null && hit.attachedRigidbody.transform == player)
            {
                player.GetComponent<Health>().TakeDamage(playerDamage);
            }
        }

        // Crops and the sunflower have no colliders, so they are checked by distance.
        List<CropPlant> crops = new List<CropPlant>(field.Crops);
        foreach (CropPlant crop in crops)
        {
            if (crop != null && Vector2.Distance(center, crop.transform.position) <= shockwaveRadius)
            {
                crop.GetComponent<Health>().TakeDamage(cropDamage);
            }
        }

        Sunflower sunflower = field.Sunflower;
        if (sunflower != null && !sunflower.IsDead && Vector2.Distance(center, sunflower.transform.position) <= shockwaveRadius)
        {
            sunflower.GetComponent<Health>().TakeDamage(sunflowerDamage);
        }
    }

    private void HandleHealthChanged(float current, float max)
    {
        if (enraged || current <= 0f || current > max * enrageAt) return;

        enraged = true;
        roarPending = true;
        if (enragedAnimator != null) animator.runtimeAnimatorController = enragedAnimator;
        Enraged?.Invoke();
    }

    private void HandleDied()
    {
        state = State.Dead;
        StopAllCoroutines();
        telegraph.Hide();
        bodyCollider.enabled = false;
        spriteRoot.localPosition = spriteRestPosition;
        animator.Play("Idle");
        animator.speed = 0f;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, aggroRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, shockwaveRadius);
    }
}
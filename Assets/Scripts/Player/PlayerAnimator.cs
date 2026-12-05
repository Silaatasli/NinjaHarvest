using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerMovement))]
public class PlayerAnimator : MonoBehaviour
{
    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveY = Animator.StringToHash("MoveY");
    private static readonly int Speed = Animator.StringToHash("Speed");
    private static readonly int Roll = Animator.StringToHash("Roll");

    private Animator animator;
    private Rigidbody2D body;
    private PlayerMovement movement;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        body = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
    }

    private void OnEnable()
    {
        movement.RollStarted += HandleRollStarted;
    }

    private void OnDisable()
    {
        movement.RollStarted -= HandleRollStarted;
    }

    private void HandleRollStarted()
    {
        animator.SetTrigger(Roll);
    }

    private void Update()
    {
        Vector2 velocity = body.linearVelocity;
        animator.SetFloat(Speed, velocity.magnitude);

        if (velocity.sqrMagnitude > 0.01f)
        {
            Vector2 direction = velocity.normalized;
            animator.SetFloat(MoveX, direction.x);
            animator.SetFloat(MoveY, direction.y);
        }
    }
}
using UnityEngine;

[RequireComponent(typeof(Health), typeof(SpriteRenderer))]
public class Sunflower : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private FarmField field;
    [SerializeField] private Sprite[] stages;
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float healPerDay = 30f;

    private Health health;
    private SpriteRenderer spriteRenderer;

    public bool IsDead => health.IsDead;

    private void Awake()
    {
        health = GetComponent<Health>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        health.Initialize(maxHealth);
    }

    private void OnEnable()
    {
        gameManager.DayStarted += HandleDayStarted;
        gameManager.GameWon += HandleGameWon;
        health.Died += HandleDied;
    }

    private void OnDisable()
    {
        gameManager.DayStarted -= HandleDayStarted;
        gameManager.GameWon -= HandleGameWon;
        health.Died -= HandleDied;
    }

    private void Start()
    {
        field.Reserve(field.WorldToCell(transform.position));
    }

    private void HandleDayStarted(int day)
    {
        spriteRenderer.sprite = stages[Mathf.Clamp(day - 1, 0, stages.Length - 2)];

        if (day > 1)
        {
            health.Heal(healPerDay);
        }
    }

    private void HandleGameWon()
    {
        spriteRenderer.sprite = stages[stages.Length - 1];
    }

    private void HandleDied()
    {
        spriteRenderer.color = new Color(0.45f, 0.4f, 0.35f);
        gameManager.Lose("The magic sunflower was destroyed");
    }
}
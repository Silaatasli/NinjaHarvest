using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Health), typeof(SpriteRenderer))]
public class Sunflower : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private FarmField field;
    [SerializeField] private Sprite[] stages;
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float healPerDay = 30f;

    [Header("Magic bloom")]
    [SerializeField] private Light2D magicLight;
    [SerializeField] private ParticleSystem sparkles;
    [SerializeField] private float flashIntensity = 3f;
    [SerializeField] private float glowIntensity = 1.4f;
    [SerializeField] private float pulseSpeed = 2f;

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

        health.Died += HandleDied;
    }

    private void OnDisable()
    {
        gameManager.DayStarted -= HandleDayStarted;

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

    public void Bloom()
    {
        spriteRenderer.sprite = stages[stages.Length - 1];
        StartCoroutine(Pop());
        StartCoroutine(Glow());
        sparkles.Play();
    }

    // A bright flash when the flower opens, then a soft pulsing glow.
    private IEnumerator Glow()
    {
        magicLight.enabled = true;

        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.6f)
        {
            magicLight.intensity = Mathf.Lerp(0f, flashIntensity, t);
            yield return null;
        }

        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 1f)
        {
            magicLight.intensity = Mathf.Lerp(flashIntensity, glowIntensity, t);
            yield return null;
        }

        while (true)
        {
            magicLight.intensity = glowIntensity + Mathf.Sin(Time.unscaledTime * pulseSpeed) * 0.3f;
            yield return null;
        }
    }

    private IEnumerator Pop()
    {
        Vector3 normal = transform.localScale;

        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.5f)
        {
            float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.3f;
            transform.localScale = normal * scale;
            yield return null;
        }

        transform.localScale = normal;
    }

    private void HandleDied()
    {
        spriteRenderer.color = new Color(0.45f, 0.4f, 0.35f);
        gameManager.Lose("The magic sunflower was destroyed");
    }
}
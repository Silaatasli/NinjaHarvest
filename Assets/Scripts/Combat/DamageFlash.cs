using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class DamageFlash : MonoBehaviour
{
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float flashDuration = 0.1f;

    private Health health;
    private SpriteRenderer spriteRenderer;
    private Color normalColor;

    private void Awake()
    {
        health = GetComponent<Health>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        normalColor = spriteRenderer.color;
    }

    private void OnEnable()
    {
        health.Changed += HandleChanged;
    }

    private void OnDisable()
    {
        health.Changed -= HandleChanged;
    }

    // Changes the colour the sprite returns to after a flash (e.g. a damaged crop turns pale).
    public void SetBaseColor(Color color)
    {
        bool flashing = spriteRenderer.color != normalColor;
        normalColor = color;
        if (!flashing)
        {
            spriteRenderer.color = color;
        }
    }

    private void HandleChanged(float current, float max)
    {
        Debug.Log($"{name} health: {current}/{max}");
        StopAllCoroutines();
        StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = normalColor;
    }
}
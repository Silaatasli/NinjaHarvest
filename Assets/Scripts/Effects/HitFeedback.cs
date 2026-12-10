using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class HitFeedback : MonoBehaviour
{
    [SerializeField] private ParticleSystem chipsPrefab;
    [SerializeField] private float shakeDuration = 0.25f;
    [SerializeField] private float shakeStrength = 0.15f;

    private Health health;
    private Vector3 restPosition;
    private float lastHealth;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.Changed += HandleChanged;
    }

    private void OnDisable()
    {
        health.Changed -= HandleChanged;
    }

    private void Start()
    {
        restPosition = transform.position;
        lastHealth = health.Current;
    }

    private void HandleChanged(float current, float max)
    {
        bool damaged = current < lastHealth && current < max;
        lastHealth = current;

        if (!damaged)
        {
            return;
        }

        if (chipsPrefab != null)
        {
            Instantiate(chipsPrefab, transform.position, Quaternion.identity);
        }

        StopAllCoroutines();
        StartCoroutine(Shake());
    }

    private IEnumerator Shake()
    {
        float timer = shakeDuration;

        while (timer > 0f)
        {
            transform.position = restPosition + (Vector3)(Random.insideUnitCircle * shakeStrength);
            timer -= Time.deltaTime;
            yield return null;
        }

        transform.position = restPosition;
    }
}
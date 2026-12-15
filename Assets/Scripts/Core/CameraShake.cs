using Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CinemachineVirtualCamera))]
public class CameraShake : MonoBehaviour
{
    [SerializeField] private MonsterSpawner spawner;
    [SerializeField] private Health playerHealth;

    [Header("Boss landing")]
    [SerializeField] private float landingStrength = 0.3f;
    [SerializeField] private float landingDuration = 0.3f;
    [SerializeField] private float fullStrengthDistance = 2f;
    [SerializeField] private float noShakeDistance = 12f;

    [Header("Player hurt")]
    [SerializeField] private float hurtStrength = 0.08f;
    [SerializeField] private float hurtDuration = 0.15f;

    private CinemachineBasicMultiChannelPerlin noise;
    private float strength;
    private float duration;
    private float timeLeft;
    private float lastPlayerHealth = -1f;

    private void Awake()
    {
        noise = GetComponent<CinemachineVirtualCamera>().GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        noise.m_AmplitudeGain = 0f;
    }

    private void OnEnable()
    {
        spawner.BossSpawned += HandleBossSpawned;
        playerHealth.Changed += HandlePlayerHealthChanged;
    }

    private void OnDisable()
    {
        spawner.BossSpawned -= HandleBossSpawned;
        playerHealth.Changed -= HandlePlayerHealthChanged;
    }

    public void Shake(float newStrength, float newDuration)
    {
        // A weaker shake never cuts a stronger one short.
        if (newStrength < strength * (timeLeft / Mathf.Max(duration, 0.01f))) return;

        strength = newStrength;
        duration = newDuration;
        timeLeft = newDuration;
    }

    private void Update()
    {
        if (timeLeft <= 0f)
        {
            noise.m_AmplitudeGain = 0f;
            return;
        }

        timeLeft -= Time.deltaTime;
        noise.m_AmplitudeGain = strength * Mathf.Clamp01(timeLeft / duration);
    }

    private void HandleBossSpawned(RaccoonBossAI boss)
    {
        boss.Landed += () => HandleBossLanded(boss.transform.position);
    }

    // The closer the boss lands to the player, the stronger the shake.
    private void HandleBossLanded(Vector2 position)
    {
        float distance = Vector2.Distance(position, playerHealth.transform.position);
        float t = Mathf.InverseLerp(noShakeDistance, fullStrengthDistance, distance);
        if (t > 0f) Shake(landingStrength * t, landingDuration);
    }

    private void HandlePlayerHealthChanged(float current, float max)
    {
        if (lastPlayerHealth >= 0f && current < lastPlayerHealth) Shake(hurtStrength, hurtDuration);
        lastPlayerHealth = current;
    }
}
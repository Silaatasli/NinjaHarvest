using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    [SerializeField] private MonsterSpawner spawner;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text nameLabel;
    [SerializeField] private Image fill;

    private Health bossHealth;

    private void Awake()
    {
        panel.SetActive(false);
    }

    private void OnEnable()
    {
        spawner.BossSpawned += HandleBossSpawned;
    }

    private void OnDisable()
    {
        spawner.BossSpawned -= HandleBossSpawned;
        if (bossHealth != null)
        {
            bossHealth.Changed -= HandleChanged;
            bossHealth.Died -= HandleDied;
        }
    }

    private void HandleBossSpawned(RaccoonBossAI boss)
    {
        bossHealth = boss.Health;
        bossHealth.Changed += HandleChanged;
        bossHealth.Died += HandleDied;
        nameLabel.text = boss.DisplayName;
        HandleChanged(bossHealth.Current, bossHealth.Max);
        panel.SetActive(true);
    }

    private void HandleChanged(float current, float max)
    {
        fill.fillAmount = current / max;
    }

    private void HandleDied()
    {
        panel.SetActive(false);
    }
}
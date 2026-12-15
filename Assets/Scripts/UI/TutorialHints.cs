using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TutorialHints : MonoBehaviour
{
    private class Step
    {
        public string text;
        public bool urgent;
        public float timeout;
        public float arrowHeight;
        public Func<bool> isReady;
        public Func<bool> isDone;
        public Func<Transform> target;
        public bool completed;
        public float shownTime;
    }

    [Header("Game")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private FarmField field;
    [SerializeField] private FarmPlanter planter;
    [SerializeField] private Shop shop;
    [SerializeField] private Fence fence;
    [SerializeField] private FenceRepairer repairer;
    [SerializeField] private PotionDrinker potionDrinker;
    [SerializeField] private Inventory inventory;
    [SerializeField] private Health playerHealth;
    [SerializeField] private MonsterSpawner spawner;
    [SerializeField] private Transform farmlandPoint;

    [Header("View")]
    [SerializeField] private CanvasGroup panel;
    [SerializeField] private TMP_Text label;
    [SerializeField] private SpriteRenderer arrow;
    [SerializeField] private float fadeSpeed = 4f;
    [SerializeField] private float bobHeight = 0.2f;
    [SerializeField] private float bobSpeed = 4f;

    private readonly List<Step> steps = new List<Step>();
    private Step current;
    private Transform boss;
    private bool planted, shopOpened, repaired, drank;

    private void Awake()
    {
        steps.Add(new Step
        {
            text = "Pick seeds with 1-8, then press E on the farmland to plant",
            arrowHeight = 1f,
            isReady = () => IsDay && !planted,
            isDone = () => planted,
            target = () => farmlandPoint
        });
        steps.Add(new Step
        {
            text = "Night is coming! Stay close to the magic sunflower",
            urgent = true,
            timeout = 8f,
            arrowHeight = 2.2f,
            isReady = () => IsDay && gameManager.TimeLeft < 10f,
            isDone = () => false,
            target = () => field.Sunflower.transform
        });
        steps.Add(new Step
        {
            text = "Crops grow every morning. Visit the shop for more",
            arrowHeight = 3.6f,
            isReady = () => IsDay && planted && !shopOpened,
            isDone = () => shopOpened,
            target = () => shop.transform.parent
        });
        steps.Add(new Step
        {
            text = "Night! Monsters want your crops. Left click to attack, Space to roll",
            urgent = true,
            timeout = 8f,
            arrowHeight = 2.2f,
            isReady = () => gameManager.State == GameManager.GameState.Night,
            isDone = () => false,
            target = () => field.Sunflower.transform
        });
        steps.Add(new Step
        {
            text = "A fence is damaged. Stand next to it and press E to repair",
            arrowHeight = 1.3f,
            isReady = () => IsDay && FindDamagedFence() != null,
            isDone = () => repaired,
            target = FindDamagedFence
        });
        steps.Add(new Step
        {
            text = "Low health! Press Q to drink a potion",
            urgent = true,
            timeout = 8f,
            isReady = () => playerHealth.Current < playerHealth.Max * 0.5f && HasPotion(),
            isDone = () => drank,
            target = () => null
        });
        steps.Add(new Step
        {
            text = "The Giant Raccoon is here! Get out of the red circles",
            urgent = true,
            timeout = 6f,
            arrowHeight = 4.5f,
            isReady = () => boss != null,
            isDone = () => false,
            target = () => boss
        });

        panel.alpha = 0f;
        arrow.enabled = false;
    }

    private void OnEnable()
    {
        planter.Planted += HandlePlanted;
        shop.Opened += HandleShopOpened;
        repairer.Repaired += HandleRepaired;
        potionDrinker.Drank += HandleDrank;
        spawner.BossSpawned += HandleBossSpawned;
    }

    private void OnDisable()
    {
        planter.Planted -= HandlePlanted;
        shop.Opened -= HandleShopOpened;
        repairer.Repaired -= HandleRepaired;
        potionDrinker.Drank -= HandleDrank;
        spawner.BossSpawned -= HandleBossSpawned;
    }

    private bool IsDay => gameManager.State == GameManager.GameState.Day;

    private void Update()
    {
        if (gameManager.IsPlaying)
        {
            UpdateCurrentStep();
        }
        else
        {
            current = null;
        }

        bool visible = current != null && Time.timeScale > 0f;
        panel.alpha = Mathf.MoveTowards(panel.alpha, visible ? 1f : 0f, fadeSpeed * Time.unscaledDeltaTime);
        UpdateArrow(visible);
    }

    // Finish the shown hint when its goal is reached, let urgent hints jump the queue,
    // otherwise show the first unfinished hint whose moment has come.
    private void UpdateCurrentStep()
    {
        if (current != null)
        {
            bool timedOut = current.timeout > 0f && Time.time - current.shownTime > current.timeout;
            if (current.isDone() || timedOut)
            {
                current.completed = true;
                current = null;
            }
            else if (!current.isReady() && !current.urgent)
            {
                current = null;
            }
        }

        foreach (Step step in steps)
        {
            if (step.completed || step == current || !step.isReady()) continue;
            if (current != null && (current.urgent || !step.urgent)) continue;

            current = step;
            current.shownTime = Time.time;
            label.text = step.text;
            break;
        }
    }

    private void UpdateArrow(bool visible)
    {
        Transform target = visible ? current.target() : null;
        arrow.enabled = target != null;
        if (target == null) return;

        float bob = Mathf.Sin(Time.unscaledTime * bobSpeed) * bobHeight;
        arrow.transform.position = target.position + Vector3.up * (current.arrowHeight + bob);
    }

    private Transform FindDamagedFence()
    {
        foreach (FenceSegment segment in fence.Segments)
        {
            if (segment.NeedsRepair) return segment.transform;
        }
        return null;
    }

    private bool HasPotion()
    {
        for (int i = 0; i < Inventory.SlotCount; i++)
        {
            if (inventory.GetSlot(i).item is PotionItem) return true;
        }
        return false;
    }

    private void HandlePlanted() => planted = true;
    private void HandleShopOpened() => shopOpened = true;
    private void HandleRepaired() => repaired = true;
    private void HandleDrank() => drank = true;
    private void HandleBossSpawned(RaccoonBossAI raccoon) => boss = raccoon.transform;
}
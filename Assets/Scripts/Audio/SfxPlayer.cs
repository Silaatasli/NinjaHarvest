using System;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SfxPlayer : MonoBehaviour
{
    [SerializeField] private GameSounds sounds;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Health playerHealth;
    [SerializeField] private FarmPlanter planter;
    [SerializeField] private Wallet wallet;
    [SerializeField] private Shop shop;
    [SerializeField] private Fence fence;
    [SerializeField] private Sunflower sunflower;
    [SerializeField] private MonsterSpawner spawner;
    [SerializeField] private PotionDrinker potionDrinker;
    [SerializeField] private ShurikenThrower shurikenThrower;

    private AudioSource source;
    private int lastGold = -1;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.volume = AudioPrefs.Sfx;
    }

    public void SetVolume(float value)
    {
        source.volume = value;
    }

    private void OnEnable()
    {
        gameManager.DayStarted += HandleDayStarted;
        gameManager.NightStarted += HandleNightStarted;
        playerAttack.AttackStarted += HandleAttack;
        playerMovement.RollStarted += HandleRoll;
        planter.Harvested += HandleHarvested;
        planter.Planted += HandlePlanted;
        wallet.Changed += HandleGoldChanged;
        shop.PurchaseFailed += HandlePurchaseFailed;
        fence.Upgraded += HandleUpgraded;
        spawner.MonsterSpawned += HandleMonsterSpawned;
        ButtonSound.Clicked += HandleButtonClicked;
        potionDrinker.Drank += HandleDrank;
        potionDrinker.Refused += HandlePurchaseFailed;
        shurikenThrower.Thrown += HandleThrown;
        spawner.BossSpawned += HandleBossSpawned;
        playerAttack.WeaponChanged += HandleWeaponChanged;
    }

    private void OnDisable()
    {
        gameManager.DayStarted -= HandleDayStarted;
        gameManager.NightStarted -= HandleNightStarted;
        playerAttack.AttackStarted -= HandleAttack;
        playerMovement.RollStarted -= HandleRoll;
        planter.Harvested -= HandleHarvested;
        planter.Planted -= HandlePlanted;
        wallet.Changed -= HandleGoldChanged;
        shop.PurchaseFailed -= HandlePurchaseFailed;
        fence.Upgraded -= HandleUpgraded;
        spawner.MonsterSpawned -= HandleMonsterSpawned;
        ButtonSound.Clicked -= HandleButtonClicked;
        potionDrinker.Drank -= HandleDrank;
        potionDrinker.Refused -= HandlePurchaseFailed;
        shurikenThrower.Thrown -= HandleThrown;
        spawner.BossSpawned -= HandleBossSpawned;
        playerAttack.WeaponChanged -= HandleWeaponChanged;
    }

    private void Start()
    {
        WatchDamage(playerHealth, sounds.playerHurt);
        WatchDamage(sunflower.GetComponent<Health>(), sounds.sunflowerHurt);

        foreach (FenceSegment segment in fence.GetComponentsInChildren<FenceSegment>(true))
        {
            WatchDamage(segment.GetComponent<Health>(), sounds.fenceHit);
            segment.Broken += _ => Play(sounds.fenceBreak);
            segment.Repaired += _ => Play(sounds.fenceRepair);
        }
    }

    public void Play(AudioClip clip, float volume = 1f)
    {
        if (clip != null) source.PlayOneShot(clip, volume);
    }

    private void WatchDamage(Health health, AudioClip clip, Action onDeath = null)
    {
        float last = health.Current;
        health.Changed += (current, max) =>
        {
            if (current < last && current < max && current > 0f) Play(clip);
            last = current;
        };

        if (onDeath != null) health.Died += onDeath;
    }

    private void HandleDayStarted(int day)
    {
        if (day > 1) Play(sounds.morning);
    }

    private void HandleNightStarted(int night) => Play(sounds.nightAlert);

    private void HandleAttack()
    {
        if (Time.timeScale > 0f) Play(sounds.slash, 0.7f);
    }

    private void HandleRoll() => Play(sounds.roll, 0.6f);

    private void HandleHarvested(ItemData item) => Play(sounds.harvest);

    private void HandlePlanted() => Play(sounds.plant);

    private void HandlePurchaseFailed() => Play(sounds.denied);

    private void HandleUpgraded() => Play(sounds.upgrade);

    private void HandleDrank() => Play(sounds.drink);

    private void HandleThrown() => Play(sounds.throwShuriken, 0.7f);

    private void HandleBossSpawned(RaccoonBossAI boss)
    {
        Play(sounds.bossRoar);
        boss.Jumped += () => Play(sounds.bossJump, 0.8f);
        boss.Landed += () => Play(sounds.bossLand);
        boss.Enraged += () => Play(sounds.bossRoar);
    }

    private void HandleWeaponChanged(WeaponData weapon) => Play(sounds.upgrade);

    private void HandleButtonClicked() => Play(sounds.uiClick, 0.6f);

    private void HandleMonsterSpawned(Health monster)
    {
        WatchDamage(monster, sounds.monsterHit, () => Play(sounds.monsterDeath));
    }

    private void HandleGoldChanged(int gold)
    {
        if (lastGold >= 0 && gold > lastGold) Play(sounds.coinGain, 0.7f);
        else if (lastGold >= 0 && gold < lastGold) Play(sounds.coinSpend, 0.7f);
        lastGold = gold;
    }
}
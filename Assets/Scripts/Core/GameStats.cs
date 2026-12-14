using UnityEngine;

public class GameStats : MonoBehaviour
{
    [SerializeField] private Wallet wallet;
    [SerializeField] private FarmPlanter planter;
    [SerializeField] private MonsterSpawner spawner;
    [SerializeField] private FenceRepairer repairer;

    public int GoldEarned => wallet.TotalEarned;
    public int CropsHarvested { get; private set; }
    public int MonstersDefeated { get; private set; }
    public int FenceRepairs { get; private set; }

    private void OnEnable()
    {
        planter.Harvested += HandleHarvested;
        spawner.MonsterSpawned += HandleMonsterSpawned;
        repairer.Repaired += HandleRepaired;
    }

    private void OnDisable()
    {
        planter.Harvested -= HandleHarvested;
        spawner.MonsterSpawned -= HandleMonsterSpawned;
        repairer.Repaired -= HandleRepaired;
    }

    private void HandleHarvested(ItemData item)
    {
        CropsHarvested++;
    }

    private void HandleMonsterSpawned(Health monster)
    {
        monster.Died += HandleMonsterDied;
    }

    private void HandleMonsterDied()
    {
        MonstersDefeated++;
    }

    private void HandleRepaired()
    {
        FenceRepairs++;
    }
}
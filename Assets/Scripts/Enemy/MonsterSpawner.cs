using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [Serializable]
    private class Wave
    {
        [Range(0f, 1f)] public float startsAt;
        public int bears;
        public int spiders;
    }

    [Serializable]
    private class Night
    {
        public Wave[] waves;
    }

    [SerializeField] private GameManager gameManager;
    [SerializeField] private Transform player;
    [SerializeField] private FarmField field;
    [SerializeField] private BearAI bearPrefab;
    [SerializeField] private SpiderAI spiderPrefab;
    [SerializeField] private PathGrid grid;
    [SerializeField] private int edgeDepth = 3;
    [SerializeField] private float minDistanceFromSunflower = 10f;
    [SerializeField] private float minDistanceFromRecent = 5f;
    [SerializeField] private int recentMemory = 4;

    [SerializeField] private Transform[] fallbackSpawnPoints;
    [SerializeField] private Night[] nights;
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private int burstSize = 2;
    [SerializeField, Range(0f, 1f)] private float lastWaveEndsAt = 0.95f;

    [Header("Boss")]
    [SerializeField] private RaccoonBossAI bossPrefab;
    [SerializeField, Range(0f, 1f)] private float bossStartsAt = 0.3f;

    public event Action<Health> MonsterSpawned;
    public event Action<RaccoonBossAI> BossSpawned;

    private readonly List<Vector2>[] edgeCells = { new List<Vector2>(), new List<Vector2>(), new List<Vector2>(), new List<Vector2>() };
    private readonly List<int> usableSides = new List<int>();
    private readonly Queue<Vector2> recentSpawns = new Queue<Vector2>();

    private void Start()
    {
        FindEdgeCells();
    }

    private void OnEnable()
    {
        gameManager.NightStarted += HandleNightStarted;
        gameManager.DayStarted += HandleDayStarted;
    }

    private void OnDisable()
    {
        gameManager.NightStarted -= HandleNightStarted;
        gameManager.DayStarted -= HandleDayStarted;
    }

    private void HandleNightStarted(int night)
    {
        int index = Mathf.Clamp(night - 1, 0, nights.Length - 1);

        Wave[] waves = nights[index].waves;
        for (int i = 0; i < waves.Length; i++)
        {
            float endsAt = i + 1 < waves.Length ? waves[i + 1].startsAt : lastWaveEndsAt;
            StartCoroutine(SpawnWave(waves[i], endsAt));
        }

        if (night == gameManager.TotalNights && bossPrefab != null)
        {
            StartCoroutine(SpawnBoss());
        }
    }

    private IEnumerator SpawnBoss()
    {
        yield return new WaitForSeconds(bossStartsAt * gameManager.NightDuration);

        RaccoonBossAI boss = Instantiate(bossPrefab, RandomSpawnPoint(), Quaternion.identity);
        boss.Init(player, field, grid);
        gameManager.RegisterBoss(boss.Health);
        MonsterSpawned?.Invoke(boss.Health);
        BossSpawned?.Invoke(boss);
    }

    private void HandleDayStarted(int day)
    {
        StopAllCoroutines();
    }

    // A wave opens with a small burst, then the rest of its monsters arrive evenly
    // until the next wave starts, so the night never goes quiet.
    private IEnumerator SpawnWave(Wave wave, float endsAt)
    {
        yield return new WaitForSeconds(wave.startsAt * gameManager.NightDuration);

        int bears = wave.bears;
        int spiders = wave.spiders;
        int total = bears + spiders;
        int burst = Mathf.Min(burstSize, total);
        float window = (endsAt - wave.startsAt) * gameManager.NightDuration;
        float spreadInterval = total > burst ? Mathf.Max(spawnInterval, (window - burst * spawnInterval) / (total - burst)) : spawnInterval;
        bool bearNext = true;

        for (int spawned = 0; spawned < total; spawned++)
        {
            if ((bearNext && bears > 0) || spiders == 0)
            {
                SpawnBear();
                bears--;
            }
            else
            {
                SpawnSpider();
                spiders--;
            }

            bearNext = !bearNext;
            yield return new WaitForSeconds(spawned + 1 < burst ? spawnInterval : spreadInterval);
        }
    }

    private void SpawnBear()
    {
        BearAI bear = Instantiate(bearPrefab, RandomSpawnPoint(), Quaternion.identity);
        bear.Init(player, field, gameManager);
        MonsterSpawned?.Invoke(bear.GetComponent<Health>());
    }

    private void SpawnSpider()
    {
        SpiderAI spider = Instantiate(spiderPrefab, RandomSpawnPoint(), Quaternion.identity);
        spider.Init(player, field, gameManager);
        MonsterSpawned?.Invoke(spider.GetComponent<Health>());
    }

    private void FindEdgeCells()
    {
        Vector2 sunflower = field.Sunflower.transform.position;
        HashSet<Vector3Int> reachable = grid.ReachableFrom(grid.WorldToCell(sunflower));
        reachable.RemoveWhere(cell => !grid.HasGround(cell));

        int minX = int.MaxValue, maxX = int.MinValue, minY = int.MaxValue, maxY = int.MinValue;
        foreach (Vector3Int cell in reachable)
        {
            minX = Mathf.Min(minX, cell.x);
            maxX = Mathf.Max(maxX, cell.x);
            minY = Mathf.Min(minY, cell.y);
            maxY = Mathf.Max(maxY, cell.y);
        }

        foreach (Vector3Int cell in reachable)
        {
            Vector2 point = grid.CellCenter(cell);
            if (Vector2.Distance(point, sunflower) < minDistanceFromSunflower) continue;

            if (cell.y > maxY - edgeDepth) edgeCells[0].Add(point);
            if (cell.y < minY + edgeDepth) edgeCells[1].Add(point);
            if (cell.x < minX + edgeDepth) edgeCells[2].Add(point);
            if (cell.x > maxX - edgeDepth) edgeCells[3].Add(point);
        }

        for (int side = 0; side < edgeCells.Length; side++)
        {
            if (edgeCells[side].Count > 0) usableSides.Add(side);
        }

        Debug.Log($"Spawn cells  north {edgeCells[0].Count}  south {edgeCells[1].Count}  west {edgeCells[2].Count}  east {edgeCells[3].Count}");
    }

    private Vector3 RandomSpawnPoint()
    {
        if (usableSides.Count == 0)
        {
            return fallbackSpawnPoints[UnityEngine.Random.Range(0, fallbackSpawnPoints.Length)].position;
        }

        Vector2 point = Vector2.zero;

        for (int attempt = 0; attempt < 20; attempt++)
        {
            int side = usableSides[UnityEngine.Random.Range(0, usableSides.Count)];
            List<Vector2> cells = edgeCells[side];
            point = cells[UnityEngine.Random.Range(0, cells.Count)];

            if (IsFarFromRecent(point)) break;
        }

        recentSpawns.Enqueue(point);
        if (recentSpawns.Count > recentMemory) recentSpawns.Dequeue();
        return point;
    }

    private bool IsFarFromRecent(Vector2 point)
    {
        foreach (Vector2 recent in recentSpawns)
        {
            if (Vector2.Distance(point, recent) < minDistanceFromRecent) return false;
        }

        return true;
    }
}
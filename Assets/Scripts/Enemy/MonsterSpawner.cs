using System;
using System.Collections;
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
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Night[] nights;
    [SerializeField] private float spawnInterval = 1.5f;

    public event Action<Health> MonsterSpawned;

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

        foreach (Wave wave in nights[index].waves)
        {
            StartCoroutine(SpawnWave(wave));
        }
    }

    private void HandleDayStarted(int day)
    {
        StopAllCoroutines();
    }

    private IEnumerator SpawnWave(Wave wave)
    {
        yield return new WaitForSeconds(wave.startsAt * gameManager.NightDuration);

        int bears = wave.bears;
        int spiders = wave.spiders;

        while (bears > 0 || spiders > 0)
        {
            if (bears > 0)
            {
                SpawnBear();
                bears--;
                yield return new WaitForSeconds(spawnInterval);
            }

            if (spiders > 0)
            {
                SpawnSpider();
                spiders--;
                yield return new WaitForSeconds(spawnInterval);
            }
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

    private Vector3 RandomSpawnPoint()
    {
        return spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)].position;
    }
}
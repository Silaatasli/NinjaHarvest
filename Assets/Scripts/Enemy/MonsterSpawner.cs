using System;
using System.Collections;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [System.Serializable]
    private class Wave
    {
        public int bears;
        public int spiders;
    }

    [SerializeField] private GameManager gameManager;
    [SerializeField] private Transform player;
    [SerializeField] private FarmField field;
    [SerializeField] private BearAI bearPrefab;
    [SerializeField] private SpiderAI spiderPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Wave[] waves;
    [SerializeField] private float spawnInterval = 3f;

    public event Action<Health> MonsterSpawned;

    private void OnEnable()
    {
        gameManager.NightStarted += HandleNightStarted;
    }

    private void OnDisable()
    {
        gameManager.NightStarted -= HandleNightStarted;
    }

    private void HandleNightStarted(int night)
    {
        int index = Mathf.Clamp(night - 1, 0, waves.Length - 1);
        StartCoroutine(SpawnWave(waves[index]));
    }

    private IEnumerator SpawnWave(Wave wave)
    {
        for (int i = 0; i < wave.bears; i++)
        {
            BearAI bear = Instantiate(bearPrefab, RandomSpawnPoint(), Quaternion.identity);
            bear.Init(player, field, gameManager);
            MonsterSpawned?.Invoke(bear.GetComponent<Health>());
            yield return new WaitForSeconds(spawnInterval);
        }

        for (int i = 0; i < wave.spiders; i++)
        {
            SpiderAI spider = Instantiate(spiderPrefab, RandomSpawnPoint(), Quaternion.identity);
            spider.Init(player, field, gameManager);
            MonsterSpawned?.Invoke(spider.GetComponent<Health>());
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private Vector3 RandomSpawnPoint()
    {
        return spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)].position;
    }
}
using System;
using System.Collections;
using Cinemachine;
using UnityEngine;

public class VictoryCinematic : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private CinemachineVirtualCamera virtualCamera;
    [SerializeField] private Sunflower sunflower;
    [SerializeField] private PlayerMovement player;
    [SerializeField] private GameObject hud;

    [SerializeField] private float zoomedSize = 3.5f;
    [SerializeField] private float moveTime = 2.5f;
    [SerializeField] private float holdTime = 2f;

    public event Action Finished;

    private void OnEnable()
    {
        gameManager.GameWon += HandleGameWon;
    }

    private void OnDisable()
    {
        gameManager.GameWon -= HandleGameWon;
    }

    private void HandleGameWon()
    {
        StartCoroutine(Play());
    }

    private IEnumerator Play()
    {
        hud.SetActive(false);
        player.LockMovement(float.MaxValue);
        RemoveMonsters();

        virtualCamera.Follow = null;
        Vector3 startPosition = virtualCamera.transform.position;
        Vector3 targetPosition = new Vector3(sunflower.transform.position.x, sunflower.transform.position.y + 0.5f, startPosition.z);
        float startSize = virtualCamera.m_Lens.OrthographicSize;

        for (float t = 0f; t < 1f; t += Time.deltaTime / moveTime)
        {
            float eased = Mathf.SmoothStep(0f, 1f, t);
            virtualCamera.transform.position = Vector3.Lerp(startPosition, targetPosition, eased);
            virtualCamera.m_Lens.OrthographicSize = Mathf.Lerp(startSize, zoomedSize, eased);
            yield return null;
        }

        sunflower.Bloom();
        yield return new WaitForSeconds(holdTime);
        Finished?.Invoke();
    }

    private static void RemoveMonsters()
    {
        foreach (BearAI bear in FindObjectsByType<BearAI>(FindObjectsSortMode.None)) Destroy(bear.gameObject);
        foreach (SpiderAI spider in FindObjectsByType<SpiderAI>(FindObjectsSortMode.None)) Destroy(spider.gameObject);
    }
}
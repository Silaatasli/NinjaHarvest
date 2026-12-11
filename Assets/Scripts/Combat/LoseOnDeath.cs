using UnityEngine;

[RequireComponent(typeof(Health))]
public class LoseOnDeath : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private string reason = "You died";

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.Died += HandleDied;
    }

    private void OnDisable()
    {
        health.Died -= HandleDied;
    }

    private void HandleDied()
    {
        gameManager.Lose(reason);
    }
}
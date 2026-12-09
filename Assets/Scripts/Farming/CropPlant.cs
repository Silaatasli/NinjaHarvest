using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CropPlant : MonoBehaviour
{
    private CropData data;
    private GameManager gameManager;
    private SpriteRenderer spriteRenderer;
    private int stage;

    public CropData Data => data;
    public bool IsRipe => stage >= data.DaysToGrow;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Init(CropData cropData, GameManager manager)
    {
        data = cropData;
        gameManager = manager;
        stage = 0;
        gameManager.DayStarted += HandleDayStarted;
        UpdateSprite();
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.DayStarted -= HandleDayStarted;
        }
    }

    private void HandleDayStarted(int day)
    {
        if (IsRipe)
        {
            return;
        }

        stage++;
        UpdateSprite();
    }

    private void UpdateSprite()
    {
        spriteRenderer.sprite = data.GetStageSprite(stage);
    }
}